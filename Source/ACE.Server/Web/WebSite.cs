using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. A small web server inside the game server that gives the website its data. The pages are a project of their own,
    /// luminarch-site. See Luminarch/WEBSITE.md<para />
    /// It has no rules of its own: whatever changes something calls the same methods as the commands in the game.
    /// </summary>
    public static class WebSite
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(WebSite));

        /// <summary>
        /// Turns the website on and says where it listens, in place of the settings. For containers.
        /// </summary>
        public const string AddressVariable = "LUMINARCH_WEB_ADDRESS";

        /// <summary>
        /// Where the website is if web_public_address doesn't say it
        /// </summary>
        private const string DefaultPublicAddress = "http://localhost:3000";

        private const string CookieName = "luminarch";
        private const string RequestHeader = "X-Luminarch";
        private const int PageSize = 50;

        public static readonly WebLogins Logins = new(() => DateTime.UtcNow);

        private static WebApplication app;

        public static bool IsRunning => app != null;

        /// <summary>
        /// What players type into their browser, without a slash at the end
        /// </summary>
        public static string PublicAddress { get; private set; }

        private record SignInRequest(string Code);
        private record SellRequest(uint Item, long Price);
        private record BuyRequest(uint Id, long Price);
        private record CancelRequest(uint Id);
        private record SuitPiece(uint Id, int? Tool);
        private record SuitRequest(uint Character, SuitPiece[] Items);

        private static readonly string[] reductionTools = ["Armor Main Reduction Tool", "Armor Lower Reduction Tool", "Armor Middle Reduction Tool"];

        /// <summary>
        /// By default ASP.NET handles Ctrl+C and the end of the process itself. That is up to ACE here.
        /// </summary>
        private class NoLifetime : IHostLifetime
        {
            public Task WaitForStartAsync(CancellationToken cancellationToken) => Task.CompletedTask;
            public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        }

        public static void Start()
        {
            var address = Environment.GetEnvironmentVariable(AddressVariable);

            if (string.IsNullOrWhiteSpace(address))
            {
                if (!PropertyManager.GetBool("web_enabled").Item)
                    return;

                address = PropertyManager.GetString("web_address").Item;
            }

            try
            {
                var builder = WebApplication.CreateSlimBuilder();

                builder.Logging.ClearProviders();
                builder.WebHost.UseUrls(address);
                builder.WebHost.ConfigureKestrel(options =>
                {
                    options.AddServerHeader = false;
                    options.Limits.MaxRequestBodySize = 4096;
                    options.Limits.MaxConcurrentConnections = 500;
                    options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(10);
                });
                builder.Services.AddSingleton<IHostLifetime, NoLifetime>();
                builder.Services.AddRateLimiter(options =>
                {
                    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                    options.GlobalLimiter = PartitionedRateLimiter.CreateChained(
                        PartitionedRateLimiter.Create<HttpContext, IPAddress>(context => RateLimitPartition.GetFixedWindowLimiter(GetClient(context), _ => new FixedWindowRateLimiterOptions { PermitLimit = 100, Window = TimeSpan.FromSeconds(10) })),
                        PartitionedRateLimiter.Create<HttpContext, int>(_ => RateLimitPartition.GetConcurrencyLimiter(0, _ => new ConcurrencyLimiterOptions { PermitLimit = 32, QueueLimit = 200 })));
                });

                var site = builder.Build();

                Map(site);
                site.Start();
                app = site;

                var shown = PropertyManager.GetString("web_public_address").Item;
                PublicAddress = string.IsNullOrWhiteSpace(shown) ? DefaultPublicAddress : shown.Trim().TrimEnd('/');

                log.LogInformation("[WEB] The website listens on {Address}", address);

                _ = WorldPlacesLoader.Start();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The website couldn't start on {Address}. The game runs without it", address);
            }
        }

        public static void Stop()
        {
            var site = Interlocked.Exchange(ref app, null);

            try
            {
                site?.StopAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The website didn't stop as it should");
            }
        }

        private static IPAddress GetClient(HttpContext context)
        {
            // the last address is the one that our own proxy has added. The others can be made up
            if (PropertyManager.GetBool("web_behind_proxy").Item && IPAddress.TryParse(context.Request.Headers["X-Forwarded-For"].LastOrDefault()?.Split(',').Last().Trim(), out var client))
                return client;

            return context.Connection.RemoteIpAddress ?? IPAddress.None;
        }

        private static void Map(WebApplication site)
        {
            site.Use(async (context, next) =>
            {
                var headers = context.Response.Headers;

                headers["Content-Security-Policy"] = "default-src 'none'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'";
                headers["X-Content-Type-Options"] = "nosniff";
                headers["Referrer-Policy"] = "no-referrer";
                headers["Cache-Control"] = "no-store";

                if ((context.Request.Path.StartsWithSegments($"{PointsApi.Path}save") || context.Request.Path.StartsWithSegments($"{AchievementsApi.Path}save")) && context.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } size)
                    size.MaxRequestBodySize = PointsApi.MaxSize;

                try
                {
                    // another website can't send this header along with the cookie of a player
                    if (!HttpMethods.IsGet(context.Request.Method) && !context.Request.Headers.ContainsKey(RequestHeader))
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    else
                        await next(context);
                }
                catch (Exception ex) when (ex is not BadHttpRequestException and not OperationCanceledException && !context.Response.HasStarted)
                {
                    log.LogError(ex, "[WEB] {Method} {Path} failed", context.Request.Method, context.Request.Path);
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                }
            });
            site.UseRateLimiter();

            PointsApi.Map(site, ForAdmin);
            AchievementsApi.Map(site, ForAdmin);
            ObjectBrowserApi.Map(site, ForAdmin);

            site.MapGet("/", () => Results.Text($"The website is at {PublicAddress}. Here it only gets its data."));

            site.MapPost("/api/signin", (HttpContext context, SignInRequest request) =>
            {
                if (Logins.SignIn(request.Code) is not var (key, user))
                    return Results.Json(new { ok = false, text = "That code is wrong or too old. Type /weblogin in the game for a new one." });

                context.Response.Cookies.Append(CookieName, key, new CookieOptions
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Strict,
                    Secure = context.Request.IsHttps || PublicAddress.StartsWith("https:", StringComparison.OrdinalIgnoreCase),
                    MaxAge = WebLogins.SessionLifetime,
                    Path = "/",
                });

                return Results.Json(new { ok = true, text = $"Welcome, {user.Character}." });
            });

            site.MapPost("/api/signout", (HttpContext context) =>
            {
                Logins.SignOut(context.Request.Cookies[CookieName]);
                context.Response.Cookies.Delete(CookieName);

                return Results.Json(new { ok = true, text = "You are signed out." });
            });

            // what is for sale can be seen by everybody
            site.MapGet("/api/market", (string q, string category, string order, long? max, int? page) =>
            {
                var found = Market.IsOpen ? Market.Find(q, category, order, max ?? long.MaxValue) : [];
                var number = Math.Clamp(page ?? 1, 1, Math.Max(1, (found.Count + PageSize - 1) / PageSize));

                return Results.Json(new { open = Market.IsOpen, categories = ItemInfo.Categories, total = found.Count, page = number, pageSize = PageSize, listings = found.Skip((number - 1) * PageSize).Take(PageSize).Select(Show) });
            });

            site.MapGet("/api/me", (Delegate)((HttpContext context) => ForUser(context, async user =>
            {
                var vault = await Vaults.Get(user.AccountId);

                lock (vault)
                    return Results.Json(new { character = user.Character, pyreals = Bank.GetBalance(user.AccountId, Bank.Pyreals) ?? 0, items = vault.Items.Count, slots = vault.Slots, fee = PropertyManager.GetDouble("market_fee").Item, admin = IsAdmin(user) });
            })));

            site.MapGet("/api/vault", (HttpContext context, string q) => ForUser(context, async user =>
            {
                var vault = await Vaults.Get(user.AccountId);

                lock (vault)
                {
                    var items = vault.Find(q).Select(i => (Item: i, Info: ItemInfo.From(i), Listing: Market.GetByItem(i.Guid.Full)))
                        .Select(i => new { guid = i.Item.Guid.Full, item = Show(i.Info), price = i.Listing?.Price, listing = i.Listing?.Id, sellable = !i.Item.IsAttunedOrContainsAttuned }).ToList();

                    return Results.Json(new { items });
                }
            }));

            site.MapGet("/api/mine", (Delegate)((HttpContext context) => ForUser(context, user => Task.FromResult(Results.Json(new
            {
                active = Market.GetBySeller(user.AccountId).Select(Show),
                history = MarketDatabase.GetHistory(user.AccountId, 50).Select(r => new
                {
                    id = r.Id,
                    // the buyer and the seller only learn the names of each other's characters
                    kind = r.Status != "sold" ? r.Status : r.SellerAccountId == user.AccountId ? "sold" : "bought",
                    name = Market.Describe(System.Text.Json.JsonSerializer.Deserialize<ItemInfo>(r.Item)),
                    other = r.SellerAccountId == user.AccountId ? r.Buyer : r.Seller,
                    price = r.Price,
                    fee = r.SellerAccountId == user.AccountId ? r.Fee : 0,
                    time = DateTime.SpecifyKind(r.Closed ?? r.Created, DateTimeKind.Utc),
                }),
            })))));

            site.MapPost("/api/sell", (HttpContext context, SellRequest request) => ForUser(context, async user => Answer(await Market.Sell(user.AccountId, user.Character, request.Item, request.Price)), true));
            site.MapPost("/api/buy", (HttpContext context, BuyRequest request) => ForUser(context, async user => Answer(await Market.Buy(user.AccountId, user.Character, request.Id, request.Price)), true));
            site.MapPost("/api/cancel", (HttpContext context, CancelRequest request) => ForUser(context, async user => Answer(await Market.Cancel(user.AccountId, request.Id)), true));

            site.MapGet("/api/journal", (Delegate)((HttpContext context) => ForUser(context, user =>
            {
                if (QuestBonus.List is not { } list || QuestBonus.GetRecorded(user.AccountId) is not { } done)
                    return Task.FromResult(Results.Json(new { ok = false, text = "The quest journal isn't available at the moment." }));

                var excluded = QuestBonus.GetExcluded();
                var journal = QuestJournal.From(list, done.Contains, id => QuestBonus.IsExcluded(id, excluded), WorldPlacesLoader.GetLevels());
                var modifier = PropertyManager.GetBool("quest_bonus_enabled").Item
                    ? QuestBonus.GetModifier(journal.Points, PropertyManager.GetDouble("quest_bonus_per_point").Item, PropertyManager.GetDouble("quest_bonus_max").Item)
                    : 1;

                return Task.FromResult(Results.Json(new { ok = true, character = user.Character, points = journal.Points, total = journal.Total, bonus = QuestBonus.Percent(modifier), characters = Suits.GetCharacters(user.AccountId).Select(c => new { name = c.Name, level = c.Level ?? 1 }), quests = journal.Quests }));
            })));

            // Luminarch: codex
            site.MapGet("/api/codex", (Delegate)((HttpContext context) => ForUser(context, async user =>
            {
                HashSet<string> known = null;

                try
                {
                    known = (await WorldPlacesLoader.Start()).Creatures?.Rows.Select(r => r.Kind).ToHashSet();
                }
                catch (Exception)
                {
                    // it is in the log already. Then those that are nowhere are shown too
                }

                return Results.Json(new
                {
                    ok = true,
                    ranks = Codex.Ranks.Select(r => new { name = r.Name, kills = r.Kills, bonus = Codex.GetBonus(r) }),
                    species = Codex.GetAll(user.AccountId).Where(e => e.Kills > 0 || known?.Contains(e.Name) != false).Select(e => new { name = e.Name, kills = e.Kills })
                });
            })));

            site.MapGet("/api/weekly", (Delegate)((HttpContext context) => ForUser(context, user =>
                Task.FromResult(Results.Json(WeeklyPage.Get(user.AccountId, DateTime.UtcNow) ?? new { ok = false, text = "Nothing stirs this week. There are no dungeons of the week at the moment." })))));

            site.MapGet("/api/achievements", (Delegate)((HttpContext context) => ForUser(context, user =>
            {
                if (!Achievements.IsEnabled)
                    return Task.FromResult(Results.Json(new { ok = false, text = "There are no achievements on this server." }));
                if (Achievements.List is not { } list || Achievements.GetProgress(user.AccountId) is not var (points, all) || Achievements.GetMilestones(user.AccountId) is not { } milestones || Achievements.GetWaiting(user.AccountId) is not { } waiting)
                    return Task.FromResult(Results.Json(new { ok = false, text = "Your achievements can't be read at the moment." }));

                return Task.FromResult(Results.Json(new
                {
                    ok = true,
                    points,
                    total = list.Total,
                    waiting = new { count = waiting.Count, rewards = Achievements.Describe(waiting.Select(c => c.Reward)) },
                    achievements = all.Select(p => new
                    {
                        id = p.Achievement.Id,
                        name = p.Achievement.Name,
                        amount = p.Amount,
                        rank = p.Rank,
                        points = p.Points,
                        ranks = list.Ranks.Select((name, i) => new { name, level = p.Achievement.Levels[i], points = p.Achievement.GetPoints(i + 1), rewards = Achievements.Describe([p.Achievement.GetReward(i + 1)]), waiting = waiting.Any(c => c.Id == p.Achievement.Id && c.Rank == i + 1) }),
                    }),
                    milestones = milestones.Select(m => new { number = m.Milestone.Number, points = m.Milestone.Points, rewards = Achievements.DescribeRewards(m.Milestone), reached = m.Reached, waiting = m.Waiting }),
                }));
            })));

            site.MapPost("/api/claim", (Delegate)((HttpContext context) => ForUser(context, async user => Answer(await Achievements.ClaimAll(user.AccountId, user.Character)), true)));

            // where the steps of a quest are. The same for everybody
            site.MapGet("/api/places", async (string quest) =>
            {
                try
                {
                    return await WorldPlacesLoader.Get(quest) is { } steps ? Results.Json(new { ok = true, steps, npcs = Known((await WorldPlacesLoader.Start()).Npcs, steps.Values.SelectMany(p => p).Select(p => p.Who)) }) : Results.Json(new { ok = false, text = "There is no such quest." });
                }
                catch (Exception)
                {
                    // it is in the log already
                    return Results.Json(new { ok = false, text = "The places aren't available at the moment." });
                }
            });

            // the map of the world. The same for everybody
            site.MapGet("/api/map", async () =>
            {
                try
                {
                    var (map, steps) = await WorldPlacesLoader.GetMap();

                    return Results.Json(new { ok = true, towns = map.Towns, lifestones = map.Lifestones, portals = map.Portals, steps });
                }
                catch (Exception)
                {
                    // it is in the log already
                    return Results.Json(new { ok = false, text = "The map isn't available at the moment." });
                }
            });

            // all creatures, and one of them. The same for everybody
            site.MapGet("/api/creatures", () => ForPlaces(all => all.Creatures == null ? null : Results.Json(new { ok = true, creatures = all.Creatures.Rows.Select(r => CreatureStudies.Get(r.Name).Revealed ? r : r with { Weapon = null, Spell = null }) }), "creatures"));
            site.MapGet("/api/creature", (string name) => ForPlaces(all => all.Creatures == null ? null : all.Creatures.Creatures.TryGetValue(name ?? "", out var creature)
                ? Show(creature, all.Items)
                : Results.Json(new { ok = false, text = "There is no such creature." }), "creatures"));

            // all items that players can get, and one of them. The same for everybody
            site.MapGet("/api/items", () => ForPlaces(all => all.Items == null ? null : Results.Json(new { ok = true, items = all.Items.Rows }), "items"));
            site.MapGet("/api/item", (string name) => ForPlaces(all => all.Items == null ? null : all.Items.Get(name) is { } item
                ? Results.Json(new { ok = true, item = ItemCatalog.WithoutSecrets(item, c => CreatureStudies.Get(c).Revealed), npcs = Known(all.Npcs, item.Offers.Select(o => o.Who).Concat(item.Places.Select(p => p.Who))) })
                : Results.Json(new { ok = false, text = "There is no such item, or nobody knows how to get it." }), "items"));

            // everybody to talk to or trade with, and one of them. The same for everybody
            site.MapGet("/api/npcs", () => ForPlaces(all => all.Npcs == null ? null : Results.Json(new { ok = true, npcs = all.Npcs.Rows }), "NPCs"));
            site.MapGet("/api/npc", (string name) => ForPlaces(all => all.Npcs == null ? null : all.Npcs.Npcs.TryGetValue(name ?? "", out var npc)
                ? Results.Json(new { ok = true, npc, items = npc.Variants.SelectMany(v => v.Role.Trades.SelectMany(t => new[] { t.Takes, t.Gives }).Concat(v.Role.Shop?.Sells.Select(s => s.Item) ?? [])).Where(i => i != null && all.Items.Has(i)).Distinct() })
                : Results.Json(new { ok = false, text = "There is no such NPC." }), "NPCs"));

            site.MapGet("/api/suit", (HttpContext context, uint? character, bool? market) => ForUser(context, async user =>
            {
                if (!Suits.IsEnabled)
                    return Results.Json(new { ok = false, text = "The suit builder is closed at the moment." });

                // the name of an admin only starts with + while online
                var wearer = character ?? Suits.GetCharacters(user.AccountId).OrderByDescending(c => c.Name.TrimStart('+') == user.Character.TrimStart('+')).FirstOrDefault()?.Guid.Full ?? 0;
                var pool = await Suits.GetPool(user.AccountId, wearer, market == true);

                if (pool == null)
                    return Results.Json(new { ok = false, text = "That character isn't yours." });

                return Results.Json(new
                {
                    ok = true,
                    character = pool.Character.Guid.Full,
                    skillsKnown = pool.SkillsKnown,
                    characters = pool.Characters.Select(c => new { id = c.Guid.Full, name = c.Name, level = c.Level }),
                    missing = pool.Missing,
                    cantrips = Gear.CantripNames.OrderBy(c => c.Value).Select(c => new { id = c.Key, name = c.Value }),
                    ratings = Gear.RatingNames,
                    tools = reductionTools,
                    sets = pool.Items.Select(i => i.Info.Gear.Set).Where(s => s != 0).Distinct().Select(s => new { id = s, name = ItemInfo.Spaced((ACE.Entity.Enum.EquipmentSet)s), bonus = Suits.GetSetBonus(s).Select(b => new { pieces = b.Pieces, spells = b.Spells }) }).OrderBy(s => s.name),
                    items = pool.Items.Select(i => new
                    {
                        id = i.Guid,
                        item = Show(i.Info),
                        place = i.Place,
                        where = i.Where,
                        worn = i.Worn && i.Owner == pool.Character.Name,
                        price = i.Place == "market" ? i.Listing.Price : (long?)null,
                        listing = i.Place == "market" ? i.Listing.Id : (uint?)null,
                        problem = i.Problem,
                        parts = i.Info.Gear.Parts,
                        cuts = i.Info.Gear.Cuts,
                        armor = i.Info.Gear.Armor,
                        set = i.Info.Gear.Set,
                        cantrips = i.Info.Gear.Cantrips,
                        ratings = i.Info.Gear.Ratings,
                    }),
                });
            }));

            site.MapPost("/api/suit", (HttpContext context, SuitRequest request) => ForUser(context, async user =>
            {
                if (!Suits.IsEnabled || request.Items is not { Length: > 0 and <= 30 } || request.Items.Contains(null))
                    return Answer((false, "That isn't a suit."));

                return Answer(await Suits.SetPlan(user.AccountId, request.Character, request.Items.Select(i => (i.Id, i.Tool is >= 0 and <= 2 ? $"Use the {reductionTools[i.Tool.Value]} on it" : "")).ToList()));
            }));
        }

        /// <param name="changes">Whether it changes something, which a banned account may not</param>
        private static async Task<IResult> ForUser(HttpContext context, Func<WebUser, Task<IResult>> action, bool changes = false)
        {
            var user = Logins.Get(context.Request.Cookies[CookieName]);

            if (user != null && changes && DatabaseManager.Authentication.GetAccountById(user.AccountId)?.BanExpireTime > DateTime.UtcNow)
            {
                Logins.SignOutAccount(user.AccountId);
                user = null;
            }

            return user == null ? Results.StatusCode(StatusCodes.Status401Unauthorized) : await action(user);
        }

        /// <summary>
        /// Asked each time, so that it ends when somebody isn't an admin any more
        /// </summary>
        private static bool IsAdmin(WebUser user) => DatabaseManager.Authentication.GetAccountById(user.AccountId)?.AccessLevel >= (uint)AccessLevel.Admin;

        private static Task<IResult> ForAdmin(HttpContext context, Func<WebUser, Task<IResult>> action)
        {
            return ForUser(context, user => IsAdmin(user) ? action(user) : Task.FromResult(Results.Json(new { ok = false, text = "This is only for admins." }, statusCode: StatusCodes.Status403Forbidden)), true);
        }

        /// <summary>
        /// Those that have a page
        /// </summary>
        private static IEnumerable<string> Known(NpcDirectory npcs, IEnumerable<string> names) => npcs == null ? [] : names.Where(n => n != null && npcs.Npcs.ContainsKey(n)).Distinct();

        private static IResult Show(Bestiary.Creature creature, ItemCatalog items)
        {
            var study = CreatureStudies.Get(creature.Name);

            // nobody should find it by looking at what the website gets
            if (!study.Revealed)
                creature = Bestiary.WithoutSecrets(creature);

            return Results.Json(new { ok = true, creature, study, items = creature.Variants.SelectMany(v => v.Stats.Drops).Select(d => d.Name).Distinct().Where(n => items?.Has(n) == true) });
        }

        /// <param name="action">Null if it couldn't be read</param>
        private static async Task<IResult> ForPlaces(Func<WorldPlacesLoader.Places, IResult> action, string what)
        {
            try
            {
                if (action(await WorldPlacesLoader.Start()) is { } result)
                    return result;
            }
            catch (Exception)
            {
                // it is in the log already
            }

            return Results.Json(new { ok = false, text = $"The {what} aren't available at the moment." });
        }

        private static IResult Answer((bool Ok, string Text) result) => Results.Json(new { ok = result.Ok, text = result.Text });

        private static object Show(MarketListing listing) => new { id = listing.Id, seller = listing.Seller, price = listing.Price, created = listing.Created, item = Show(listing.Item) };

        private static object Show(ItemInfo item) => new { name = Market.Describe(item), category = item.Category, details = item.Details, spells = item.Spells, text = item.Text };
    }
}
