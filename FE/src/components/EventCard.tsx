import type { Event, Market } from '../types'
import MarketCard from './MarketCard'
import styles from './EventCard.module.css'

interface Props {
  event: Event
  selectedMarketId: string | null
  onSelectMarket: (market: Market) => void
}

export default function EventCard({ event, selectedMarketId, onSelectMarket }: Props) {
  return (
    <div className={styles.card}>
      <div className={styles.header}>
        <h2 className={styles.title}>{event.title}</h2>
      </div>
      <div className={styles.markets}>
        {event.markets.map(market => (
          <MarketCard
            key={market.id}
            market={market}
            selected={selectedMarketId === market.id}
            onSelect={onSelectMarket}
          />
        ))}
      </div>
    </div>
  )
}
