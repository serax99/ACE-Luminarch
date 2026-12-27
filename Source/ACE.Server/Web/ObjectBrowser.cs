using System;
using System.Collections.Generic;
using System.Linq;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Everything in the world database by the name that players see, for admins. See Luminarch/WEBSITE.md
    /// </summary>
    public class ObjectBrowser
    {
        /// <param name="Info">What matters most about it, such as its level</param>
        /// <param name="Placed">If it stands somewhere, rather than being carried around</param>
        public record Row(uint Id, string Name, string Kind, string Info, bool Placed, IconPainter.Icon Icon);

        /// <param name="Uses">How many have the same icon. Only counted if each icon is shown once</param>
        public record Hit(Row Row, int Uses);

        public IReadOnlyList<string> Kinds { get; }

        private readonly List<Row> rows;

        public ObjectBrowser(IEnumerable<Row> all)
        {
            rows = all.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.Id).ToList();
            Kinds = rows.Select(r => r.Kind).Distinct().Order(StringComparer.Ordinal).ToList();
        }

        /// <param name="search">Words of the name, or a weenie class id</param>
        /// <param name="kind">Empty for all</param>
        /// <param name="icon">Only those with this icon. 0 for all</param>
        /// <param name="once">Each icon only once</param>
        public (int Total, List<Hit> Hits) Find(string search, string kind, uint icon, bool once, int skip, int take)
        {
            search = (search ?? "").Trim();
            var words = search.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var id = uint.TryParse(search, out var number) ? number : 0;

            var found = rows.Where(r => (string.IsNullOrEmpty(kind) || r.Kind == kind) && (icon == 0 || r.Icon.Id == icon)
                && (id != 0 && r.Id == id || words.All(w => r.Name.Contains(w, StringComparison.OrdinalIgnoreCase))));

            if (search != "")
                found = found.OrderBy(r => r.Id == id ? 0 : r.Name.Equals(search, StringComparison.OrdinalIgnoreCase) ? 1 : r.Name.StartsWith(search, StringComparison.OrdinalIgnoreCase) ? 2 : 3);

            var hits = (once ? found.Where(r => r.Icon.Id != 0).GroupBy(r => r.Icon.Id).Select(g => new Hit(g.First(), g.Count())) : found.Select(r => new Hit(r, 1))).ToList();

            return (hits.Count, hits.Skip(Math.Max(0, skip)).Take(take).ToList());
        }
    }
}
