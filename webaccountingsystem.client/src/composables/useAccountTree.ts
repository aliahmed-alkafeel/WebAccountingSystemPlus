import {
  computed, onUnmounted, reactive,
  ref, shallowReactive, watch
} from 'vue'

import api from '@/services/api'
import type { ListParams, PagedResponse, Row } from '@/components/shared/EntityList.vue'

type Account = Row & {
  id: string
  parentGuid: string | null
  accountCode: string
  accountName: string
  isActive: boolean
  isLeaf: boolean
}

type TreeRow = Account & {
  depth: number
  expandable: boolean
  open: boolean
}

export function useAccountTree() {
  const branches = reactive(new Map<string | null, Account[]>())
  const expanded = reactive(new Set<string>())
  const collapsedMatches = reactive(new Set<string>())
  const pending = shallowReactive(new Map<string, AbortController>())
  const failed = reactive(new Set<string>())
  const filtered = ref(false)

  let endpoint = ''
  let params: ListParams = {}

  async function fetchRows(signal: AbortSignal, parentGuid?: string) {
    const { data } = await api.get<PagedResponse<Account>>(endpoint, {
      signal,
      params: { ...params, tree: true, parentGuid },
    })

    return data.items
  }

  function cancelBranches() {
    pending.forEach(controller => controller.abort())
    pending.clear()
  }

  onUnmounted(cancelBranches)

  async function load(url: string, options: ListParams, signal: AbortSignal) {
    cancelBranches()
    branches.clear()
    failed.clear()

    if (
      params.search !== options.search ||
      params.isActive !== options.isActive ||
      params.isLeaf !== options.isLeaf
    ) {
      collapsedMatches.clear()
    }

    endpoint = url
    params = options

    filtered.value =
      Boolean(options.search) ||
      options.isActive != null ||
      options.isLeaf != null

    const accounts = await fetchRows(signal)

    if (signal.aborted) return

    if (!filtered.value) {
      branches.set(null, accounts)
      return
    }

    for (const account of accounts) {
      if (!branches.has(account.parentGuid))
        branches.set(account.parentGuid, [])

      branches.get(account.parentGuid)!.push(account)
    }
  }

  const rows = computed(() => {
    const result: TreeRow[] = []

    function visit(parent: string | null, depth: number) {
      for (const account of branches.get(parent) ?? []) {
        const children = branches.get(account.id)

        const expandable = !account.isLeaf && (
          filtered.value
            ? Boolean(children?.length)
            : children === undefined || children.length > 0
        )

        const open = expandable && (
          filtered.value
            ? !collapsedMatches.has(account.id)
            : expanded.has(account.id)
        )

        result.push({ ...account, depth, expandable, open })

        if (open)
          visit(account.id, depth + 1)
      }
    }

    visit(null, 0)

    return result
  })

  function toggle(id: string) {
    const state = filtered.value ? collapsedMatches : expanded

    if (state.has(id))
      state.delete(id)
    else
      state.add(id)
  }

  async function loadChildren(id: string) {
    if (pending.has(id) || branches.has(id) || filtered.value)
      return

    const controller = new AbortController()

    pending.set(id, controller)
    failed.delete(id)

    try {
      const children = await fetchRows(controller.signal, id)

      if (!controller.signal.aborted)
        branches.set(id, children)
    } catch {
      if (!controller.signal.aborted)
        failed.add(id)
    } finally {
      if (pending.get(id) === controller)
        pending.delete(id)
    }
  }

  watch(rows, visible => {
    if (filtered.value) return

    for (const row of visible) {
      if (row.open && !failed.has(row.id))
        void loadChildren(row.id)
    }
  })

  function refresh(
    _oldParent?: string | null,
    account?: { parentGuid: string | null; isActive: boolean },
    id?: string
  ) {
    if (id && !account)
      expanded.delete(id)

    return true
  }

  return {
    tree: reactive({ rows, load }),
    toggle,
    pending,
    failed,
    retry: loadChildren,
    refresh,
  }
}
