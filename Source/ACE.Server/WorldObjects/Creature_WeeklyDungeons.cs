using ACE.Common;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: dungeons of the week. See Luminarch/WEEKLY-DUNGEONS.md
    partial class Creature
    {
        private const double WeeklyCoreChance = 0.05;

        /// <summary>
        /// Is this a monster in a challenge or a dungeon of the week? Then it gives no experience, loot or progress
        /// </summary>
        private bool GivesNothing => this is not Player && Location != null && VariationRuns.Get(Location.VariationOrNormal) is { GivesNothing: true };

        /// <summary>
        /// Set when the boss falls: how many times its treasure is rolled. 0 for no corpse
        /// </summary>
        public int WeeklyLootRolls { get; set; }

        /// <summary>
        /// How many times there is a chance of a slayer core
        /// </summary>
        public int WeeklyCoreChances { get; set; }

        private void AddWeeklyLoot(Corpse corpse)
        {
            if (WeeklyLootRolls == 0 || corpse == null || DeathTreasure == null)
                return;

            // ACE has rolled once already
            for (var i = 1; i < WeeklyLootRolls; i++)
            {
                foreach (var item in LootGenerationFactory.CreateRandomLootObjects(DeathTreasure))
                {
                    if (!corpse.TryAddToInventory(item))
                        item.Destroy();
                }
            }

            var tier = VariationRuns.Get(Location.VariationOrNormal)?.Weekly?.Tier ?? 0;

            for (var i = 0; i < WeeklyCoreChances && tier > 0; i++)
            {
                if (ThreadSafeRandom.Next(0.0f, 1.0f) < WeeklyCoreChance && WorldObjectFactory.CreateNewWorldObject(SlayerStones.GetCore(tier)) is { } core)
                    corpse.TryAddToInventory(core);
            }
        }
    }

    partial class Player
    {
        public void EarnWeeklyRadiance(long amount) => AddRadiance(amount);
    }

    partial class Portal
    {
        /// <summary>
        /// The dungeon of the week that this portal leads to. null for all others
        /// </summary>
        public WeeklyDungeonList.Dungeon WeeklyDungeon { get; set; }
    }

    partial class WorldObject
    {
        /// <summary>
        /// The server places it again when it is needed, so it must not come back from the database
        /// </summary>
        public bool IsNeverSaved { get; set; }
    }
}
