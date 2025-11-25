const cache = new Map<string, { data: any; timestamp: number }>()
const CACHE_DURATION = 5 * 60 * 1000 // 5 minutes

export const cacheUtils = {
  set(key: string, data: any) {
    cache.set(key, { data, timestamp: Date.now() })
  },

  get(key: string) {
    const cached = cache.get(key)
    if (!cached) return null
    
    if (Date.now() - cached.timestamp > CACHE_DURATION) {
      cache.delete(key)
      return null
    }
    
    return cached.data
  },

  clear() {
    cache.clear()
  },

  invalidate(key: string) {
    cache.delete(key)
  }
}
