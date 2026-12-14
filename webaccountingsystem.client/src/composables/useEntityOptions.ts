import { shallowReactive } from 'vue'
import api from '@/services/api'

export function useEntityOptions<T extends { id: string } = { id: string }>(endpoint: string) {
  const options = shallowReactive({
    items: [] as T[],
    itemValue: 'id',
    loading: false,
    errorMessages: '',
  })

  async function load() {
    options.loading = true
    options.errorMessages = ''
    try {
      options.items = (await api.get<T[]>(endpoint)).data
    } catch {
      options.items = []
      options.errorMessages = 'تعذّر تحميل الخيارات.'
    } finally {
      options.loading = false
    }
  }

  return { options, load }
}
