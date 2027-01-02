using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

using Level = ACE.Server.Managers.WeeklyDungeonList.Level;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. What the page about the dungeons of the week shows. See Luminarch/WEEKLY-DUNGEONS.md
    /// </summary>
    public static class WeeklyPage
    {
        /// <returns>null if there are none at the moment</returns>
        public static object Get(uint accountId, DateTime now)
        {
            if (!WeeklyDungeons.IsEnabled)
                return null;

            var week = WeeklyDungeons.List.GetWeek(now);
            var pages = DatabaseManager.World.GetCachedWeenie(week.Letter)?.PropertiesBookPageData?.Select(p => p.PageText).ToList() ?? [];

            return new
            {
                ok = true,
                ends = WeeklyDungeonList.GetMonday(now).AddDays(7).ToString("yyyy-MM-ddTHH:mm:ssZ"),
                won = WeeklyDungeons.HasWon(accountId),
                intro = pages.FirstOrDefault() ?? "",
                end = pages.Count > 1 ? pages[^1] : "",
                dungeons = week.Dungeons.Select((d, i) => new
                {
                    level = d.Level.ToString().ToLowerInvariant(),
                    name = d.Name,
                    place = GetPlace(pages.ElementAtOrDefault(i + 1)),
                    text = GetStory(pages.ElementAtOrDefault(i + 1)),
                    boss = GetBossName(d),
                    creatures = d.Monsters.Count,
                    needed = WeeklyDungeonList.GetNeeded(d.Monsters.Count),
                    from = WeeklyDungeonList.GetLowestLevel(d.Level, 1),
                    coins = d.Level == Level.High ? 0 : GetCoins(WeeklyDungeonList.GetTrophy(d.Level, 0)),
                }),
                tiers = Enumerable.Range(1, WeeklyDungeonList.Tiers).Select(t =>
                {
                    var (enlightenments, augments) = WeeklyDungeons.GetRequirements(t);
                    var (experience, luminance, radiance) = WeeklyDungeonList.GetReward(t);

                    return new { tier = t, level = WeeklyDungeonList.GetLowestLevel(Level.High, t), enlightenments, augments, experience, luminance, radiance, coins = GetCoins(WeeklyDungeonList.GetTrophy(Level.High, t)) };
                }),
            };
        }

        /// <summary>
        /// A page of Maelis's letter without its heading, which is the name and the place
        /// </summary>
        public static string GetStory(string page)
        {
            page = page?.Replace("\r", "") ?? "";

            var gap = page.IndexOf("\n\n", StringComparison.Ordinal);

            return gap < 0 ? page : page[(gap + 2)..];
        }

        /// <summary>
        /// The coordinates from the heading, so that the website says the same as the letter
        /// </summary>
        public static string GetPlace(string page) => page?.Split('\n').ElementAtOrDefault(1)?.Trim().Replace(" ", ", ") ?? "";

        /// <summary>
        /// In a high dungeon, the tiers have different names for the same boss: "Tavik, Glimmering Shadow"
        /// </summary>
        private static string GetBossName(WeeklyDungeonList.Dungeon dungeon)
        {
            var name = DatabaseManager.World.GetCachedWeenie(dungeon.Bosses.Values.First())?.GetProperty(PropertyString.Name) ?? "";

            return dungeon.Level == Level.High ? name.Split(',')[0] : name;
        }

        /// <summary>
        /// What Maelis pays for a trophy
        /// </summary>
        private static int GetCoins(uint trophy) => DatabaseManager.World.GetCachedWeenie(WeeklyDungeonList.MaelisClassId)?.PropertiesEmote?
            .Where(e => e.Category == EmoteCategory.Give && e.WeenieClassId == trophy)
            .SelectMany(e => e.PropertiesEmoteAction).FirstOrDefault(a => a.WeenieClassId == Creature.CoinClassId)?.StackSize ?? 0;
    }
}
