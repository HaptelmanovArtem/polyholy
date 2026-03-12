import { useEffect, useState, useCallback, useRef } from 'react'
import type { Event, Market } from './types'
import { fetchEvents, fetchEventsBySlug } from './api'
import EventCard from './components/EventCard'
import MarketPanel from './components/MarketPanel'
import styles from './App.module.css'

const PAGE_SIZE = 10
const POLL_INTERVAL = 30_000

export default function App() {
  const [events, setEvents] = useState<Event[]>([])
  const [offset, setOffset] = useState(0)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [hasMore, setHasMore] = useState(true)
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null)
  const [search, setSearch] = useState('')
  const [searchResults, setSearchResults] = useState<Event[] | null>(null)
  const [searching, setSearching] = useState(false)
  const [selectedMarket, setSelectedMarket] = useState<Market | null>(null)
  const offsetRef = useRef(offset)
  offsetRef.current = offset

  const load = useCallback(async (newOffset: number, replace: boolean) => {
    setLoading(true)
    setError(null)
    try {
      const data = await fetchEvents(PAGE_SIZE, newOffset)
      setEvents(prev => replace ? data : [...prev, ...data])
      setHasMore(data.length === PAGE_SIZE)
      setOffset(newOffset)
      setLastUpdated(new Date())
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }, [])

  const poll = useCallback(async () => {
    try {
      const limit = Math.max(offsetRef.current, PAGE_SIZE)
      const data = await fetchEvents(limit, 0)
      setEvents(data)
      setLastUpdated(new Date())
    } catch {
      // silent poll failure
    }
  }, [])

  useEffect(() => { load(0, true) }, [load])

  useEffect(() => {
    const id = setInterval(poll, POLL_INTERVAL)
    return () => clearInterval(id)
  }, [poll])

  useEffect(() => {
    const slug = search.trim()
    if (!slug) { setSearchResults(null); return }
    const id = setTimeout(async () => {
      setSearching(true)
      try {
        const data = await fetchEventsBySlug(slug)
        setSearchResults(data)
      } catch {
        setSearchResults([])
      } finally {
        setSearching(false)
      }
    }, 400)
    return () => clearTimeout(id)
  }, [search])

  function handleSelectMarket(market: Market) {
    setSelectedMarket(prev => prev?.id === market.id ? null : market)
  }

  const displayedEvents = searchResults ?? events

  return (
    <div className={styles.app}>
      <header className={styles.header}>
        <h1 className={styles.logo}>PolyHoly</h1>
        <p className={styles.subtitle}>
          Polymarket Events & Markets
          {lastUpdated && (
            <span className={styles.updated}> · Updated {lastUpdated.toLocaleTimeString()}</span>
          )}
        </p>
      </header>

      <div className={`${styles.body} ${selectedMarket ? styles.withPanel : ''}`}>
        <main className={styles.main}>
          <input
            className={styles.search}
            type="text"
            placeholder="Search by slug…"
            value={search}
            onChange={e => setSearch(e.target.value)}
          />

          {error && (
            <div className={styles.error}>
              <span>Error: {error}</span>
              <button onClick={() => load(offset, false)}>Retry</button>
            </div>
          )}

          <div className={styles.list}>
            {displayedEvents.map(event => (
              <EventCard
                key={event.id}
                event={event}
                selectedMarketId={selectedMarket?.id ?? null}
                onSelectMarket={handleSelectMarket}
              />
            ))}
          </div>

          {(loading || searching) && (
            <div className={styles.loading}>
              <div className={styles.spinner} />
              <span>{searching ? 'Searching...' : 'Loading...'}</span>
            </div>
          )}

          {!loading && !searching && !searchResults && hasMore && events.length > 0 && (
            <button className={styles.loadMore} onClick={() => load(offset + PAGE_SIZE, false)}>
              Load more
            </button>
          )}

          {!loading && !searching && !searchResults && !hasMore && events.length > 0 && (
            <p className={styles.end}>No more events</p>
          )}
        </main>

        {selectedMarket && (
          <aside className={styles.aside}>
            <MarketPanel
              key={selectedMarket.id}
              market={selectedMarket}
              onClose={() => setSelectedMarket(null)}
            />
          </aside>
        )}
      </div>
    </div>
  )
}
