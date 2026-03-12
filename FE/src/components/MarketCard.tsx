import { useState } from 'react'
import type { Market } from '../types'
import styles from './MarketCard.module.css'

interface Props {
  market: Market
  selected: boolean
  onSelect: (market: Market) => void
}

function toCents(value: number): number {
  return Math.round(value * 100)
}

export default function MarketCard({ market, selected, onSelect }: Props) {
  const outcomes: string[] = JSON.parse(market.outcomes)
  const [side, setSide] = useState<'buy' | 'sell'>('buy')

  return (
    <div
      className={`${styles.card} ${selected ? styles.selected : ''}`}
      onClick={() => onSelect(market)}
    >
      <div className={styles.header}>
        <p className={styles.question}>{market.question}</p>
        <div
          className={styles.switcher}
          onClick={e => { e.stopPropagation(); setSide(s => s === 'buy' ? 'sell' : 'buy') }}
        >
          <span className={`${styles.switchOption} ${side === 'buy' ? styles.switchActive : ''}`}>Buy</span>
          <span className={`${styles.switchOption} ${side === 'sell' ? styles.switchActive : ''}`}>Sell</span>
          <div className={`${styles.switchThumb} ${side === 'sell' ? styles.switchThumbRight : ''}`} />
        </div>
      </div>

      <div className={styles.outcomes}>
        {outcomes.map((outcome) => {
          const isYes = outcome.toLowerCase() === 'yes'
          const isNo = outcome.toLowerCase() === 'no'
          const buy = isNo ? 100 - toCents(market.bestBid) : toCents(market.bestAsk)
          const sell = isNo ? 100 - toCents(market.bestAsk) : toCents(market.bestBid)
          const price = side === 'buy' ? buy : sell

          return (
            <div
              key={outcome}
              className={`${styles.outcome} ${isYes ? styles.yes : ''} ${isNo ? styles.no : ''}`}
            >
              <span className={styles.outcomeName}>{outcome}</span>
              <span className={`${styles.price} ${side === 'buy' ? styles.buyPrice : styles.sellPrice}`}>
                {price}¢
              </span>
            </div>
          )
        })}
      </div>
    </div>
  )
}
