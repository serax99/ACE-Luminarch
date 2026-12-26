using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Factories;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <param name="Place">vault, character or market</param>
    /// <param name="Owner">The character that has it, or sells it</param>
    public record SuitItem(uint Guid, ItemInfo Info, string Place, string Owner, bool Worn, bool Attuned, MarketListing Listing)
    {
        /// <summary>
        /// Why the character can't wear it, or null
        /// </summary>
        public string Problem { get; init; }

        public string Where => Place switch
        {
            "vault" => Listing != null ? "in your vault, but for sale" : "in your vault",
            "market" => $"on the market for {Listing.Price:N0} pyreals",
            _ => $"{(Worn ? "worn by" : "with")} {Owner}",
        };
    }

    /// <param name="SkillsKnown">Only while the character is online</param>
    /// <param name="Missing">Characters whose items couldn't be read</param>
    public record SuitPool(IPlayer Character, bool SkillsKnown, List<IPlayer> Characters, List<SuitItem> Items, List<string> Missing);

    /// <summary>
    /// Luminarch: suit builder. See Luminarch/SUIT-BUILDER.md<para />
    /// Collects what a player could wear. It never changes anything. The search itself runs in the browser of the player, so that it costs the server nothing.
    /// </summary>
    public static class Suits
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(Suits));

        private const int MaxFromMarket = 2000;

        private static readonly TimeSpan keepTime = TimeSpan.FromMinutes(10);

        // the items of a character don't change while it is offline
        private static readonly Dictionary<uint, (double Logoff, DateTime Loaded, Task<List<SuitItem>> Items)> offline = new();

        private static readonly Dictionary<uint, List<(uint Guid, string Name, string Where, string Note)>> plans = new();

        public static bool IsEnabled => PropertyManager.GetBool("suit_builder_enabled").Item;

        public static List<IPlayer> GetCharacters(uint accountId)
        {
            return PlayerManager.GetAllOnline().Cast<IPlayer>().Concat(PlayerManager.GetAllOffline())
                .Where(p => p.Account?.AccountId == accountId && !p.IsDeleted && !p.IsPendingDeletion).DistinctBy(p => p.Guid).OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <param name="wearer">A character of the account, or null if it has none with that guid</param>
        public static async Task<SuitPool> GetPool(uint accountId, uint wearer, bool market)
        {
            var characters = GetCharacters(accountId);
            var character = characters.FirstOrDefault(c => c.Guid.Full == wearer);

            if (character == null)
                return null;

            var items = new List<SuitItem>();
            var missing = new List<string>();

            foreach (var owner in characters)
            {
                try
                {
                    items.AddRange(owner is Player player ? await RunFor(player, () => player.GetAllPossessions().Select(i => Describe(i, "character", player.Name, i.WielderId != null)).Where(i => i != null).ToList()).ConfigureAwait(false)
                        : await GetOffline(owner).ConfigureAwait(false));
                }
                catch (Exception ex)
                {
                    // it may just be logging in or out
                    log.LogWarning(ex, "[SUIT] Couldn't read the items of {Name}", owner.Name);
                    missing.Add(owner.Name);
                }
            }

            var vault = await Vaults.Get(accountId).ConfigureAwait(false);

            lock (vault)
                items.AddRange(vault.Items.Values.Select(i => Describe(i, "vault", null, false)).Where(i => i != null).Select(i => i with { Listing = Market.GetByItem(i.Guid) }));

            if (market && Market.IsOpen)
                items.AddRange(Market.Find("").Where(l => l.SellerAccountId != accountId && l.Item.Gear != null).Take(MaxFromMarket).Select(l => new SuitItem(l.ItemGuid, l.Item, "market", l.Seller, false, false, l)));

            // attuned items can't be given to another character. An item that moves right now could be there twice.
            items = items.Where(i => !i.Attuned || i.Place != "character" || i.Owner == character.Name).DistinctBy(i => i.Guid).ToList();

            var skillsKnown = false;

            if (character is Player wearing)
            {
                try
                {
                    items = await RunFor(wearing, () => items.Select(i => i with { Problem = GetProblem(i.Info.Gear, wearing) }).ToList()).ConfigureAwait(false);
                    skillsKnown = true;
                }
                catch (TimeoutException)
                {
                }
            }

            if (!skillsKnown)
                items = items.Select(i => i with { Problem = GetProblem(i.Info.Gear, character) }).ToList();

            return new SuitPool(character, skillsKnown, characters, items, missing);
        }

        private static SuitItem Describe(WorldObject item, string place, string owner, bool worn)
        {
            // most items are something else, so this comes first
            if (((item.ValidLocations ?? 0) & (EquipMask.Clothing | EquipMask.Armor | EquipMask.Jewelry)) == 0 || Gear.From(item) == null)
                return null;

            return new SuitItem(item.Guid.Full, ItemInfo.From(item), place, owner, worn, item.IsAttunedOrContainsAttuned, null);
        }

        /// <summary>
        /// Runs the function when it is the turn of the player in the world, as nothing else may look at its items
        /// </summary>
        private static Task<T> RunFor<T>(Player player, Func<T> function)
        {
            var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

            player.EnqueueAction(new ActionEventDelegate(() =>
            {
                try
                {
                    result.TrySetResult(function());
                }
                catch (Exception ex)
                {
                    result.TrySetException(ex);
                }
            }));

            return result.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }

        private static Task<List<SuitItem>> GetOffline(IPlayer owner)
        {
            var (id, name) = (owner.Guid.Full, owner.Name);
            var logoff = owner.GetProperty(PropertyFloat.LogoffTimestamp) ?? 0;

            lock (offline)
            {
                foreach (var old in offline.Where(o => DateTime.UtcNow - o.Value.Loaded > keepTime || o.Value.Items.IsFaulted).ToList())
                    offline.Remove(old.Key);

                if (offline.TryGetValue(id, out var known) && known.Logoff == logoff)
                    return known.Items;

                var result = new TaskCompletionSource<List<SuitItem>>(TaskCreationOptions.RunContinuationsAsynchronously);

                // on ACE's thread for the shard, after everything that waits to be saved, and so that nothing changes the biotas meanwhile
                DatabaseManager.Shard.GetPossessedBiotasInParallel(id, biotas =>
                {
                    try
                    {
                        result.TrySetResult(biotas.Inventory.Select(b => (Biota: b, Worn: false)).Concat(biotas.WieldedItems.Select(b => (Biota: b, Worn: true)))
                            .Where(b => b.Biota.BiotaPropertiesInt.Any(p => p.Type == (ushort)PropertyInt.ValidLocations && ((EquipMask)p.Value & (EquipMask.Clothing | EquipMask.Armor | EquipMask.Jewelry)) != 0))
                            .Select(b => Describe(WorldObjectFactory.CreateWorldObject(b.Biota), "character", name, b.Worn)).Where(i => i != null).ToList());
                    }
                    catch (Exception ex)
                    {
                        result.TrySetException(ex);
                    }
                });

                var items = result.Task.WaitAsync(TimeSpan.FromSeconds(30));

                // right after a logout, its last changes may not be on their way to the database yet
                if (Common.Time.GetUnixTime() - logoff > 60)
                    offline[id] = (logoff, DateTime.UtcNow, items);

                return items;
            }
        }

        /// <summary>
        /// The same rules as Player.CheckWieldRequirements. Of a character that isn't online, only the level and the heritage are known
        /// </summary>
        public static string GetProblem(Gear gear, IPlayer character)
        {
            if (gear.Wielder != null && gear.Wielder != character.Guid.Full)
                return "It belongs to another character.";

            if (!PropertyManager.GetBool("use_wield_requirements").Item)
                return null;

            var heritage = character.Heritage ?? 0;
            var isJewelry = gear.Parts >= 1 << 17;

            if (gear.Heritage != null && gear.Heritage != heritage || gear.Heritage == null && !isJewelry && (HeritageGroup)heritage == HeritageGroup.Gearknight)
                return "It isn't for this heritage.";

            if (character is Player player)
                return player.MeetsRequirements(gear) ? null : "The skills or the level are too low.";

            foreach (var r in gear.Requires)
            {
                if ((WieldRequirement)r[0] == WieldRequirement.Level && (character.Level ?? 1) < r[2])
                    return $"It needs level {r[2]:N0}.";
                if ((WieldRequirement)r[0] == WieldRequirement.HeritageType && heritage != r[2])
                    return "It isn't for this heritage.";
            }

            return null;
        }

        /// <summary>
        /// What each number of pieces gives, only where it changes
        /// </summary>
        public static List<(int Pieces, List<string> Spells)> GetSetBonus(int set)
        {
            var bonus = new List<(int, List<string>)>();

            if (!DatLoader.DatManager.PortalDat.SpellTable.SpellSet.TryGetValue((uint)set, out var spellSet))
                return bonus;

            foreach (var (pieces, tier) in spellSet.SpellSetTiers.Where(t => t.Key > 0))
                bonus.Add(((int)pieces, tier.Spells.Select(s => DatLoader.DatManager.PortalDat.SpellTable.Spells.TryGetValue(s, out var spell) ? spell.Name : $"Spell {s}").ToList()));

            return bonus;
        }

        /// <summary>
        /// Remembers a suit for the command /suit, until the server restarts
        /// </summary>
        /// <param name="wanted">The guids, and a note for each</param>
        public static async Task<(bool Ok, string Text)> SetPlan(uint accountId, uint wearer, IReadOnlyList<(uint Guid, string Note)> wanted)
        {
            var pool = await GetPool(accountId, wearer, true).ConfigureAwait(false);

            if (pool == null)
                return (false, "That character isn't yours.");

            var items = wanted.Select(w => (Item: pool.Items.FirstOrDefault(i => i.Guid == w.Guid), w.Note)).ToList();

            if (items.Count == 0 || items.Any(i => i.Item == null))
                return (false, "Some of these items aren't there any more. Load your items again.");

            lock (plans)
                plans[accountId] = items.Select(i => (i.Item.Guid, Market.Describe(i.Item.Info), i.Item.Where, i.Note)).ToList();

            return (true, "Type /suit list in the game to see where each piece is, and /suit pull to take them out of your vault.");
        }

        public static List<(uint Guid, string Name, string Where, string Note)> GetPlan(uint accountId)
        {
            lock (plans)
                return plans.GetValueOrDefault(accountId);
        }
    }
}
