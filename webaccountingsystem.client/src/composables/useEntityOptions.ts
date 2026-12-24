import { shallowReactive, watch } from 'vue'
import api from '@/services/api'
import { hasPermission } from '@/services/permissionService'

export function activeOptions<T extends { id: string; isActive: boolean }>(items: T[], originalId?: string | null) {
  return items.filter(item => item.isActive || item.id === originalId)
}

export function useEntityOptions<T extends { id: string } = { id: string }>(endpoint: string, permission: string) {
  const options = shallowReactive({
    items: [] as T[],
    itemValue: 'id',
    loading: false,
    errorMessages: '',
  })

  function denyAccess() {
    options.items = []
    options.errorMessages = 'ليست لديك صلاحية عرض هذه الخيارات.'
  }

  watch(() => hasPermission(permission), allowed => {
    if (!allowed) denyAccess()
  })

  async function load() {
    if (!hasPermission(permission)) return denyAccess()
    options.loading = true
    options.errorMessages = ''
    try {
      const { data } = await api.get<T[]>(endpoint)
      options.items = data
    } catch {
      options.items = []
      options.errorMessages = 'تعذّر تحميل الخيارات.'
    } finally {
      options.loading = false
    }
  }

  return { options, load }
}
