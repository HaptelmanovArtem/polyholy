// Minimal SignalR JSON protocol over native WebSocket
// Message separator used by SignalR
const SEP = '\x1e'

function encode(obj: object): string {
  return JSON.stringify(obj) + SEP
}

function decode(raw: string): object[] {
  return raw
    .split(SEP)
    .filter(s => s.length > 0)
    .map(s => JSON.parse(s))
}

export interface SignalRMessage {
  type: number
  target?: string
  arguments?: unknown[]
  error?: string
}

const PING_INTERVAL = 5_000

export class SignalRSocket {
  private ws: WebSocket | null = null
  private handshakeDone = false
  private messageBuffer = ''
  private pingTimer: ReturnType<typeof setInterval> | null = null

  onConnected?: () => void
  onDisconnected?: () => void
  onMessage?: (msg: SignalRMessage) => void

  async connect(url: string): Promise<void> {
    // 1. Negotiate to get connection token
    const negotiateUrl = url
      .replace('ws://', 'http://')
      .replace('wss://', 'https://')
    const res = await fetch(`${negotiateUrl}/negotiate?negotiateVersion=1`, { method: 'POST' })
    const { connectionToken } = await res.json()

    // 2. Open WebSocket with token
    const wsUrl = `${url}?id=${encodeURIComponent(connectionToken)}`
    this.ws = new WebSocket(wsUrl)

    this.ws.onopen = () => {
      // 3. Send handshake
      this.ws!.send(encode({ protocol: 'json', version: 1 }))
    }

    this.ws.onclose = () => {
      this.stopPing()
      this.handshakeDone = false
      this.onDisconnected?.()
    }

    this.ws.onerror = () => {
      this.stopPing()
      this.handshakeDone = false
      this.onDisconnected?.()
    }

    this.ws.onmessage = (e: MessageEvent) => {
      this.messageBuffer += e.data
      const messages = decode(this.messageBuffer)
      this.messageBuffer = ''

      for (const msg of messages as SignalRMessage[]) {
        if (!this.handshakeDone) {
          this.handshakeDone = true
          if (!('error' in msg)) {
            this.startPing()
            this.onConnected?.()
          }
          continue
        }
        if (msg.type === 6) {
          // server ping — respond with pong
          this.ws!.send(encode({ type: 6 }))
        } else if (msg.type === 1) {
          this.onMessage?.(msg)
        }
      }
    }
  }

  private startPing(): void {
    this.pingTimer = setInterval(() => {
      if (this.ws?.readyState === WebSocket.OPEN) {
        this.ws.send(encode({ type: 6 }))
      }
    }, PING_INTERVAL)
  }

  private stopPing(): void {
    if (this.pingTimer !== null) {
      clearInterval(this.pingTimer)
      this.pingTimer = null
    }
  }

  invoke(method: string, ...args: unknown[]): void {
    if (this.ws?.readyState === WebSocket.OPEN && this.handshakeDone) {
      this.ws.send(encode({ type: 1, target: method, arguments: args }))
    }
  }

  close(): void {
    this.stopPing()
    this.ws?.close()
  }
}
