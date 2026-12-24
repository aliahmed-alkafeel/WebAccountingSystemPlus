import { computed, ref, toRaw } from 'vue'
import type { Row } from '@/components/shared/EntityList.vue'

export function useEntityForm<T extends object>(baseUrl: string, makeData: () => T) {
  const data = ref(makeData())
  const formOpen = ref(false)
  const deleteOpen = ref(false)
  const recordName = ref('')
  const id = ref('')
  const mode = computed(() => id.value ? 'edit' : 'insert')
  const endpoint = computed(() => id.value ? `${baseUrl}/${id.value}` : baseUrl)
  let initialValues: Partial<T> | undefined

  function reset() {
    data.value = { ...makeData(), ...initialValues }
  }

  function insert(initial?: Partial<T>) {
    id.value = ''
    initialValues = initial
    reset()
    formOpen.value = true
  }

  function edit(row: Row) {
    if (!row.id) return

    data.value = structuredClone(toRaw(row)) as T
    id.value = String(row.id)
    formOpen.value = true
  }

  function confirmDelete(recordId: unknown, name: unknown) {
    if (!recordId) return
    id.value = String(recordId)
    recordName.value = String(name ?? '')
    deleteOpen.value = true
  }

  return { data, id, formOpen, deleteOpen, mode, endpoint, recordName, insert, reset, edit, confirmDelete }
}
