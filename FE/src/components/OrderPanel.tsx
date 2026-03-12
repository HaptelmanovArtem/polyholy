import { useState } from 'react'
import type { Market } from '../types'
import styles from './OrderPanel.module.css'

interface Props {
  market: Market
  outcome: string
  side: 'buy' | 'sell'
  price: number
  onClose: () => void
}

export default function OrderPanel({ market, outcome, side, price, onClose }: Props) {
  const [amount, setAmount] = useState('')

  const shares = amount && price > 0 ? (parseFloat(amount) / price * 100).toFixed(2) : '—'
  const isBuy = side === 'buy'

  return (
    <div className={`${styles.panel} ${isBuy ? styles.buyPanel : styles.sellPanel}`}>
      <div className={styles.panelHeader}>
        <span className={styles.panelTitle}>
          <span className={isBuy ? styles.buyLabel : styles.sellLabel}>
            {isBuy ? 'Buy' : 'Sell'}
          </span>
          {' '}{outcome}
        </span>
        <button className={styles.close} onClick={onClose}>✕</button>
      </div>

      <div className={styles.row}>
        <span className={styles.rowLabel}>Price</span>
        <span className={styles.rowValue}>{price}¢</span>
      </div>

      <div className={styles.row}>
        <span className={styles.rowLabel}>Amount ($)</span>
        <input
          className={styles.input}
          type="number"
          min="0"
          step="0.01"
          placeholder="0.00"
          value={amount}
          onChange={e => setAmount(e.target.value)}
          autoFocus
        />
      </div>

      <div className={styles.row}>
        <span className={styles.rowLabel}>Shares</span>
        <span className={styles.rowValue}>{shares}</span>
      </div>

      <button
        className={`${styles.submit} ${isBuy ? styles.submitBuy : styles.submitSell}`}
        disabled={!amount || parseFloat(amount) <= 0}
      >
        {isBuy ? 'Buy' : 'Sell'} {outcome} @ {price}¢
      </button>

      <p className={styles.slug}>{market.slug}</p>
    </div>
  )
}
