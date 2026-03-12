import {useEffect, useState} from 'react'
import type {Market} from '../types'
import {SignalRSocket} from '../signalr'
import styles from './MarketPanel.module.css'

interface Props {
    market: Market
    onClose: () => void
}

interface PriceUpdate {
    outcome: string
    buy: number
    sell: number
}

function toCents(value: number): number {
    return Math.round(value * 100)
}

function initPrices(market: Market, outcomes: string[]): Record<string, PriceUpdate> {
    const init: Record<string, PriceUpdate> = {}
    outcomes.forEach((outcome) => {
        const isNo = outcome.toLowerCase() === 'no'
        init[outcome] = {
            outcome,
            buy: isNo ? 100 - toCents(market.bestBid) : toCents(market.bestAsk),
            sell: isNo ? 100 - toCents(market.bestAsk) : toCents(market.bestBid),
        }
    })
    return init
}

export default function MarketPanel({market, onClose}: Props) {
    const outcomes: string[] = JSON.parse(market.outcomes)
    const [side, setSide] = useState<'buy' | 'sell'>('buy')
    const [prices, setPrices] = useState<Record<string, PriceUpdate>>(() => initPrices(market, outcomes))
    const [wsStatus, setWsStatus] = useState<'connecting' | 'connected' | 'disconnected'>('connecting')

    useEffect(() => {
            const socket = new SignalRSocket()

            socket.onConnected = () => {
                setWsStatus('connected')
                const clobTokenIds: string[] = JSON.parse(market.clobTokenIds)
                socket.invoke('Subscribe', clobTokenIds[0])
            }

            socket.onDisconnected = () => setWsStatus('disconnected')

            const clobTokenIds: string[] = JSON.parse(market.clobTokenIds)

            socket.onMessage = (msg) => {
                if (msg.target !== 'poly' || !Array.isArray(msg.arguments)) return
                try {
                    const payload = JSON.parse(msg.arguments[msg.arguments.length - 1] as string) as {
                        event_type: string
                        price_changes: Array<{ asset_id: string; side: string; best_bid: string; best_ask: string }>
                    }

                    if (payload.event_type !== 'price_change') return
                    console.log('payload', payload)

                    setPrices(prev => {
                            const next = {...prev}

                            for (const change of payload.price_changes) {
                                const idx = clobTokenIds.indexOf(change.asset_id)
                                if (idx === -1) continue
                                const outcome = outcomes[idx]
                                const current = next[outcome] ?? prev[outcome]
                                const bestAsk = parseFloat(change.best_ask)
                                const bestBid = parseFloat(change.best_bid);

                                if (change.side === 'BUY') {
                                    for (const outcome in outcomes) {
                                        const isNo = outcomes.indexOf(outcome) === 1;
                                        next[outcome] = {
                                            ...current,
                                            buy: isNo ? 100 - toCents(bestAsk) : toCents(bestAsk)
                                        }
                                    }
                                } else if (change.side === 'SELL') {
                                    for (const outcome in outcomes) {
                                        const isNo = outcomes.indexOf(outcome) === 1;
                                        next[outcome] = {
                                            ...current,
                                            sell: isNo ? 100 - toCents(bestBid) : toCents(bestBid)
                                        }
                                    }
                                }
                            }
                            // else if (e.event_type === 'book') {
                            //   const idx = clobTokenIds.indexOf(e.asset_id as string)
                            //   if (idx === -1) continue
                            //   const bids = e.bids as Array<{ price: string }>
                            //   const asks = e.asks as Array<{ price: string }>
                            //   const bestBid = bids.length > 0 ? toCents(Math.max(...bids.map(b => parseFloat(b.price)))) : null
                            //   const bestAsk = asks.length > 0 ? toCents(Math.min(...asks.map(a => parseFloat(a.price)))) : null
                            //
                            //   outcomes.forEach((o, i) => {
                            //     const matched = i === idx
                            //     if (bestAsk !== null) next[o] = { ...next[o], buy: matched ? bestAsk : 100 - bestAsk }
                            //     if (bestBid !== null) next[o] = { ...next[o], sell: matched ? bestBid : 100 - bestBid }
                            //   })
                            // }

                            return next
                        }
                    )
                } catch {
                    // ignore malformed messages
                }
            }

            socket.connect('ws://localhost:5034/hubs/poly').catch(() => setWsStatus('disconnected'))

            return () => socket.close()
        }
        ,
        [market.id]
    )

    return (
        <div className={styles.panel}>
            <div className={styles.panelHeader}>
                <div className={styles.panelHeaderLeft}>
                    <span className={`${styles.wsIndicator} ${styles[wsStatus]}`} title={wsStatus}/>
                    <span className={styles.wsLabel}>{wsStatus}</span>
                </div>
                <button className={styles.close} onClick={onClose}>✕</button>
            </div>

            <h3 className={styles.question}>{market.question}</h3>
            <p className={styles.slug}>{market.slug}</p>

            <div className={styles.switcher} onClick={() => setSide(s => s === 'buy' ? 'sell' : 'buy')}>
                <span className={`${styles.switchOption} ${side === 'buy' ? styles.switchActive : ''}`}>Buy</span>
                <span className={`${styles.switchOption} ${side === 'sell' ? styles.switchActive : ''}`}>Sell</span>
                <div className={`${styles.switchThumb} ${side === 'sell' ? styles.switchThumbRight : ''}`}/>
            </div>

            <div className={styles.outcomeList}>
                {outcomes.map((outcome) => {
                    const p = prices[outcome]
                    const price = p ? (side === 'buy' ? p.buy : p.sell) : 0
                    const isYes = outcome.toLowerCase() === 'yes'
                    const isNo = outcome.toLowerCase() === 'no'

                    return (
                        <div
                            key={outcome}
                            className={`${styles.outcomeRow} ${isYes ? styles.yes : ''} ${isNo ? styles.no : ''}`}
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
