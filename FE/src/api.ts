import type { Event } from './types'

const BASE_URL = 'http://localhost:5034'

export async function fetchEvents(limit = 10, offset = 0): Promise<Event[]> {
  const res = await fetch(`${BASE_URL}/events?limit=${limit}&offset=${offset}`)
  if (!res.ok) throw new Error(`Failed to fetch events: ${res.statusText}`)
  return res.json()
}

export async function fetchEventsBySlug(slug: string, limit = 10, offset = 0): Promise<Event[]> {
  const res = await fetch(`${BASE_URL}/events/${encodeURIComponent(slug)}?limit=${limit}&offset=${offset}`)
  if (!res.ok) throw new Error(`Failed to fetch events: ${res.statusText}`)
  return res.json()
}
