CREATE TABLE events
(
    id                TEXT PRIMARY KEY,
    ticker            TEXT,
    slug              TEXT,
    title             TEXT,
    subtitle          TEXT,
    description       TEXT,
    start_date        TIMESTAMPTZ,
    end_date          TIMESTAMPTZ,
    image             TEXT,
    active            BOOLEAN     NOT NULL DEFAULT FALSE,
    closed            BOOLEAN     NOT NULL DEFAULT FALSE,
    archived          BOOLEAN     NOT NULL DEFAULT FALSE,
    volume            NUMERIC(20, 6),
    enable_order_book BOOLEAN     NOT NULL DEFAULT FALSE,
    created_at        TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at        TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE markets
(
    id                    TEXT PRIMARY KEY,
    event_id              TEXT        NOT NULL REFERENCES events (id) ON DELETE CASCADE,
    question              TEXT,
    condition_id          TEXT,
    slug                  TEXT,
    start_date            TIMESTAMPTZ,
    end_date              TIMESTAMPTZ,
    description           TEXT,
    outcomes              TEXT,
    outcome_prices        TEXT,
    volume                TEXT,
    active                BOOLEAN     NOT NULL DEFAULT FALSE,
    closed                BOOLEAN     NOT NULL DEFAULT FALSE,
    question_id           TEXT,
    uma_resolution_status TEXT,
    clobTokenIds          TEXT,
    accepting_orders      BOOLEAN     NOT NULL DEFAULT FALSE,
    spread                NUMERIC(20, 6),
    best_bid              NUMERIC(20, 6),
    best_ask              NUMERIC(20, 6),
    created_at            TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at            TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_markets_event_id ON markets (event_id);
CREATE INDEX idx_events_slug ON events (slug);
CREATE INDEX idx_markets_slug ON markets (slug);