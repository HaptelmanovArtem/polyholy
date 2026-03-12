using Dapper;
using Npgsql;
using PolyHoly.Polymarket;

namespace PolyHoly.DataLayer;

public class EventRepository
{
    private readonly string _connectionString;

    private const string UpsertEventSql = @"
            INSERT INTO events (
                id, ticker, slug, title, subtitle, description,
                start_date, end_date, image,
                active, closed, archived,
                volume, enable_order_book,
                updated_at
            )
            VALUES (
                @Id, @Ticker, @Slug, @Title, @Subtitle, @Description,
                @StartDate, @EndDate, @Image,
                @Active, @Closed, @Archived,
                @Volume, @EnableOrderBook,
                NOW()
            )
            ON CONFLICT (id) DO UPDATE SET
                ticker            = EXCLUDED.ticker,
                slug              = EXCLUDED.slug,
                title             = EXCLUDED.title,
                subtitle          = EXCLUDED.subtitle,
                description       = EXCLUDED.description,
                start_date        = EXCLUDED.start_date,
                end_date          = EXCLUDED.end_date,
                image             = EXCLUDED.image,
                active            = EXCLUDED.active,
                closed            = EXCLUDED.closed,
                archived          = EXCLUDED.archived,
                volume            = EXCLUDED.volume,
                enable_order_book = EXCLUDED.enable_order_book,
                updated_at        = NOW();";

    private const string UpsertMarketSql = @"
            INSERT INTO markets (
                id, event_id, question, condition_id, slug,
                start_date, end_date, description,
                outcomes, outcome_prices, volume,
                active, closed, question_id, uma_resolution_status,
                accepting_orders, spread, best_bid, best_ask, clobTokenIds,
                updated_at
            )
            VALUES (
                @Id, @EventId, @Question, @ConditionId, @Slug,
                @StartDate, @EndDate, @Description,
                @Outcomes, @OutcomePrices, @Volume,
                @Active, @Closed, @QuestionID, @UmaResolutionStatus,
                @AcceptingOrders, @Spread, @BestBid, @BestAsk, @clobTokenIds,
                NOW()
            )
            ON CONFLICT (id) DO UPDATE SET
                event_id              = EXCLUDED.event_id,
                question              = EXCLUDED.question,
                condition_id          = EXCLUDED.condition_id,
                slug                  = EXCLUDED.slug,
                start_date            = EXCLUDED.start_date,
                end_date              = EXCLUDED.end_date,
                description           = EXCLUDED.description,
                outcomes              = EXCLUDED.outcomes,
                outcome_prices        = EXCLUDED.outcome_prices,
                volume                = EXCLUDED.volume,
                active                = EXCLUDED.active,
                closed                = EXCLUDED.closed,
                question_id           = EXCLUDED.question_id,
                uma_resolution_status = EXCLUDED.uma_resolution_status,
                accepting_orders      = EXCLUDED.accepting_orders,
                spread                = EXCLUDED.spread,
                best_bid              = EXCLUDED.best_bid,
                best_ask              = EXCLUDED.best_ask,
                clobTokenIds              = EXCLUDED.clobTokenIds,
                updated_at            = NOW();";

    public EventRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DataBase");
    }

    public async Task UpsertManyAsync(IEnumerable<Event> events)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            var eventList = events.ToList();
            var marketRows = eventList
                .SelectMany(e => e.Markets.Select(m => new
                {
                    m.Id,
                    EventId = e.Id,
                    m.Question,
                    m.ConditionId,
                    m.Slug,
                    m.StartDate,
                    m.EndDate,
                    m.Description,
                    m.Outcomes,
                    m.OutcomePrices,
                    m.Volume,
                    m.Active,
                    m.Closed,
                    m.QuestionID,
                    m.UmaResolutionStatus,
                    m.AcceptingOrders,
                    m.Spread,
                    m.BestBid,
                    m.BestAsk,
                    m.ClobTokenIds
                }))
                .ToList();

            await connection.ExecuteAsync(UpsertEventSql, eventList, transaction);

            if (marketRows.Count > 0)
                await connection.ExecuteAsync(UpsertMarketSql, marketRows, transaction);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IReadOnlyCollection<EventDto>> Get(int limit, int offset)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
                WITH paged_events AS (
                    SELECT id FROM events
                    ORDER BY created_at DESC
                    LIMIT @Limit OFFSET @Offset
                )
                SELECT
                    e.id, e.title, e.description,
                    m.id, m.question, m.slug,
                    m.outcomes, m.outcome_prices,
                    m.accepting_orders,
                    m.best_bid, m.best_ask, m.spread, m.clobTokenIds
                FROM events e
                INNER JOIN paged_events pe ON pe.id = e.id
                LEFT  JOIN markets m       ON m.event_id = e.id
                WHERE m.active = true and m.closed = false
                ORDER BY e.created_at DESC";

        var eventDict = new Dictionary<string, EventDto>();

        await connection.QueryAsync<EventDto, MarketDto, EventDto>(
            sql,
            (ev, market) =>
            {
                if (!eventDict.TryGetValue(ev.Id, out var existing))
                {
                    existing = ev;
                    eventDict[ev.Id] = existing;
                }

                if (market?.Id != null)
                    existing.Markets.Add(market);

                return existing;
            },
            new { Limit = limit, Offset = offset },
            splitOn: "id"
        );

        return eventDict.Values.ToList();
    }
    
    public async Task<IReadOnlyCollection<EventDto>> Get(string slug, int limit, int offset)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
                WITH paged_events AS (
                    SELECT id FROM events
                    ORDER BY created_at DESC
                )
                SELECT
                    e.id, e.title, e.description,
                    m.id, m.question, m.slug,
                    m.outcomes, m.outcome_prices,
                    m.accepting_orders,
                    m.best_bid, m.best_ask, m.spread, m.clobTokenIds
                FROM events e
                INNER JOIN paged_events pe ON pe.id = e.id
                LEFT  JOIN markets m       ON m.event_id = e.id
                WHERE m.active = true and m.closed = false and e.slug ILIKE @Slug
                ORDER BY e.created_at DESC";

        var eventDict = new Dictionary<string, EventDto>();

        await connection.QueryAsync<EventDto, MarketDto, EventDto>(
            sql,
            (ev, market) =>
            {
                if (!eventDict.TryGetValue(ev.Id, out var existing))
                {
                    existing = ev;
                    eventDict[ev.Id] = existing;
                }

                if (market?.Id != null)
                    existing.Markets.Add(market);

                return existing;
            },
            new { Limit = limit, Offset = offset, Slug = slug },
            splitOn: "id"
        );

        return eventDict.Values.ToList();
    }
}