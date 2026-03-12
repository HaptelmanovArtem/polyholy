export interface Market {
  id: string
  question: string
  slug: string
  outcomes: string
  outcomePrices: string
  clobTokenIds: string
  acceptingOrders: boolean
  bestBid: number
  bestAsk: number
  spread: number
}

export interface Event {
  id: string
  title: string
  description: string
  markets: Market[]
}
