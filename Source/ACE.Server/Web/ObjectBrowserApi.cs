using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database.Models.World;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Reads everything from the world database for <see cref="ObjectBrowser"/>, and answers its searches. Only for admins. See Luminarch/WEBSITE.md
    /// </summary>
    public static class ObjectBrowserApi
    {
        private const int PageSize = 60;

        private static readonly TimeSpan maxAge = TimeSpan.FromMinutes(1);
        private static readonly ILogger log = LogManager.GetLogger(typeof(ObjectBrowserApi));

        private static readonly object sync = new();
        private static Task<ObjectBrowser> current, next;
        private static DateTime read;

        /// <param name="forAdmin">Runs it for an admin, and turns everybody else away</param>
        public static void Map(WebApplication site, Func<HttpContext, Func<WebUser, Task<IResult>>, Task<IResult>> forAdmin)
        {
            site.MapGet("/api/objects", (HttpContext context, string q, string kind, uint? icon, bool? once, int? skip) => forAdmin(context, async _ =>
            {
                var all = await Get();
                var (total, hits) = all.Find(q, kind, icon ?? 0, once ?? false, skip ?? 0, PageSize);

                return Results.Json(new
                {
                    ok = true,
                    total,
                    kinds = all.Kinds,
                    objects = hits.Select(h => new
                    {
                        id = h.Row.Id,
                        name = h.Row.Name,
                        kind = h.Row.Kind,
                        info = h.Row.Info,
                        placed = h.Row.Placed,
                        icon = h.Row.Icon.Id,
                        uses = h.Uses,
                        picture = IconPainter.Draw(h.Row.Icon) is { } png ? $"data:image/png;base64,{Convert.ToBase64String(png)}" : null,
                    }),
                });
            }));
        }

        /// <summary>
        /// Reading takes a moment, so if it was read before, that is used while a newer one is on its way
        /// </summary>
        private static Task<ObjectBrowser> Get()
        {
            lock (sync)
            {
                if (next is { IsCompleted: true })
                {
                    if (next.IsCompletedSuccessfully || current == null)
                        current = next;
                    if (next.IsFaulted)
                        log.LogError(next.Exception, "[WEB] The objects of the world database couldn't be read");

                    next = null;
                }

                if (next == null && (current is not { IsCompletedSuccessfully: true } || DateTime.UtcNow - read > maxAge))
                {
                    read = DateTime.UtcNow;
                    next = Task.Run(Load);
                }

                return current is { IsCompletedSuccessfully: true } ? current : next;
            }
        }

        public static ObjectBrowser Load()
        {
            using var context = new WorldDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            var intTypes = new[] { PropertyInt.ItemType, PropertyInt.MaxStackSize, PropertyInt.UiEffects, PropertyInt.Value, PropertyInt.Level, PropertyInt.ArmorLevel, PropertyInt.Damage, PropertyInt.Bonded, PropertyInt.Attuned }.Select(t => (ushort)t).ToArray();
            var ints = context.WeeniePropertiesInt.Where(i => intTypes.Contains(i.Type)).Select(i => new { i.ObjectId, i.Type, i.Value }).ToDictionary(i => (i.ObjectId, (PropertyInt)i.Type), i => i.Value);

            var iconTypes = new[] { PropertyDataId.Icon, PropertyDataId.IconUnderlay, PropertyDataId.IconOverlay, PropertyDataId.IconOverlaySecondary }.Select(t => (ushort)t).ToArray();
            var icons = context.WeeniePropertiesDID.Where(d => iconTypes.Contains(d.Type)).Select(d => new { d.ObjectId, d.Type, d.Value }).ToDictionary(d => (d.ObjectId, (PropertyDataId)d.Type), d => d.Value);

            var boolTypes = new[] { (ushort)PropertyBool.Stuck, (ushort)PropertyBool.Attackable };
            var bools = context.WeeniePropertiesBool.Where(b => boolTypes.Contains(b.Type)).Select(b => new { b.ObjectId, b.Type, b.Value }).ToDictionary(b => (b.ObjectId, (PropertyBool)b.Type), b => b.Value);

            var scaleType = (ushort)PropertyFloat.DefaultScale;
            var scales = context.WeeniePropertiesFloat.Where(f => f.Type == scaleType).Select(f => new { f.ObjectId, f.Value }).ToDictionary(f => f.ObjectId, f => f.Value);

            var nameType = (ushort)PropertyString.Name;
            var names = context.WeeniePropertiesString.Where(s => s.Type == nameType).Select(s => new { s.ObjectId, s.Value }).ToDictionary(s => s.ObjectId, s => s.Value.Trim());

            return new ObjectBrowser(context.Weenie.Select(w => new { w.ClassId, w.ClassName, w.Type }).AsEnumerable().Select(w =>
            {
                int Int(PropertyInt type) => ints.GetValueOrDefault((w.ClassId, type));
                uint Icon(PropertyDataId type) => icons.GetValueOrDefault((w.ClassId, type));

                var itemType = (ItemType)(uint)Int(PropertyInt.ItemType);
                var (kind, placed) = GetKind((WeenieType)w.Type, itemType, bools.GetValueOrDefault((w.ClassId, PropertyBool.Stuck)), bools.GetValueOrDefault((w.ClassId, PropertyBool.Attackable), true));

                var info = new List<string>();
                void Add(string text, int value) { if (value > 0) info.Add($"{text} {value:N0}"); }

                Add("Level", Int(PropertyInt.Level));

                if (!placed)
                {
                    Add("Damage", Int(PropertyInt.Damage));
                    Add("Armor", Int(PropertyInt.ArmorLevel));
                    Add("Value", Int(PropertyInt.Value));
                    if (Int(PropertyInt.MaxStackSize) > 1) Add("Stacks to", Int(PropertyInt.MaxStackSize));
                    if (Int(PropertyInt.Attuned) > 0) info.Add("Attuned");
                    if (Int(PropertyInt.Bonded) > 0) info.Add("Bonded");
                }

                if (scales.TryGetValue(w.ClassId, out var scale) && Math.Abs(scale - 1) > 0.001)
                    info.Add($"Size {scale:0.##}");

                return new ObjectBrowser.Row(w.ClassId, names.GetValueOrDefault(w.ClassId) is { Length: > 0 } name ? name : $"No name ({w.ClassName})", kind, string.Join(" · ", info), placed,
                    new(Icon(PropertyDataId.Icon), Icon(PropertyDataId.IconUnderlay), Icon(PropertyDataId.IconOverlay), Icon(PropertyDataId.IconOverlaySecondary), (uint)itemType, (uint)Int(PropertyInt.UiEffects)));
            }));
        }

        public static (string Kind, bool Placed) GetKind(WeenieType type, ItemType itemType, bool stuck, bool attackable)
        {
            return type switch
            {
                WeenieType.Creature or WeenieType.Cow => (attackable ? "Creatures" : "NPCs", true),
                WeenieType.Vendor => ("Vendors", true),
                WeenieType.Pet or WeenieType.CombatPet => ("Pets", true),
                WeenieType.Portal or WeenieType.HousePortal => ("Portals", true),
                WeenieType.Chest or WeenieType.Door or WeenieType.Switch or WeenieType.PressurePlate => ("Doors, chests and switches", true),
                WeenieType.House or WeenieType.SlumLord or WeenieType.Storage or WeenieType.Hook or WeenieType.Hooker => ("Housing", true),
                _ when stuck => ("Decorations and other fixed things", true),
                _ => (ItemLoader.GetCategory(type, itemType), false),
            };
        }
    }
}
