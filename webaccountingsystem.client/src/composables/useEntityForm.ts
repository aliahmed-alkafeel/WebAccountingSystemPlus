import { computed, ref, toRaw } from 'vue'
import type { Row } from '@/components/EntityList.vue'

export function useEntityForm<T extends object>(baseUrl: string, makeData: () => T) {
  const data = ref(makeData())
  const formOpen = ref(false)
  const deleteOpen = ref(false)
  const recordName = ref('')
  const id = ref('')
  const mode = computed(() => id.value ? 'edit' : 'insert')
  const endpoint = computed(() => id.value ? `${baseUrl}/${id.value}` : baseUrl)

  function insert() {
    id.value = ''
    data.value = makeData()
    formOpen.value = true
  }

  function edit(row: Row) {
    if (!row.id) return

    const defaults = makeData()
    const fields: Row = {}
    for (const key of Object.keys(defaults)) {
      if (row[key] != null) fields[key] = toRaw(row[key])
    }
    data.value = { ...defaults, ...structuredClone(fields) }
    id.value = String(row.id)
    formOpen.value = true
  }

  function confirmDelete(recordId: unknown, name: unknown) {
    if (!recordId) return
    id.value = String(recordId)
    recordName.value = String(name ?? '')
    deleteOpen.value = true
  }

  return { data, id, formOpen, deleteOpen, mode, endpoint, recordName, insert, edit, confirmDelete }
}
