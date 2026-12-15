import { computed, onUnmounted, reactive, ref, shallowReactive, watch } from 'vue'
import api from '@/services/api'
import type { ListParams, Row } from '@/components/EntityList.vue'

type Account = Row & {
  id: string
  parentGuid: string | null
  accountCode: string
  accountName: string
  isLeaf: boolean
}

export function useAccountTree() {
  const branches = reactive(new Map<string | null, Account[]>())
  const matches = reactive(new Map<string | null, Account[]>())
  const expanded = reactive(new Set<string>())
  const collapsedMatches = reactive(new Set<string>())
  const pending = shallowReactive(new Map<string, AbortController>())
  const failed = reactive(new Set<string>())
  const filtered = ref(false)
  let endpoint = ''
  let params: ListParams = {}

  async function fetchRows(signal: AbortSignal, parentGuid?: string) {
    const { data } = await api.get<{ items: { items: Account[] } }>(endpoint, {
      signal,
      params: { ...params, tree: true, parentGuid },
    })
    if (!Array.isArray(data?.items?.items)) throw new Error('تعذّر تحميل الحسابات.')
    return data.items.items
  }

  function cancelBranches() {
    for (const controller of pending.values()) controller.abort()
    pending.clear()
  }

  onUnmounted(cancelBranches)

  async function load(url: string, options: ListParams, signal: AbortSignal) {
    const searching = Boolean(options.search) || options.isActive != null || options.isLeaf != null
    if (searching || params.sort !== options.sort) {
      cancelBranches()
      failed.clear()
    }
    if (params.sort !== options.sort) branches.clear()
    if (params.search !== options.search || params.isActive !== options.isActive || params.isLeaf !== options.isLeaf) {
      collapsedMatches.clear()
    }
    matches.clear()
    endpoint = url
    params = options
    filtered.value = searching
    const accounts = await fetchRows(signal)
    if (signal.aborted) return

    if (!searching) {
      branches.set(null, accounts)
      return
    }

    // نتائج البحث تحتوي على مسارات المطابقات فقط، ولا نطلب أبناء إضافيين عند فتحها.
    for (const account of accounts) {
      const siblings = matches.get(account.parentGuid)
      if (siblings) siblings.push(account)
      else matches.set(account.parentGuid, [account])
    }
  }

  const rows = computed(() => {
    const source = filtered.value ? matches : branches
    const visible = []
    const stack = (source.get(null) ?? []).map(account => ({ account, depth: 0 })).reverse()
    while (stack.length) {
      const { account, depth } = stack.pop()!
      const children = source.get(account.id)
      const expandable = !account.isLeaf && (!filtered.value || Boolean(children?.length))
      const open = expandable && (filtered.value
        ? !collapsedMatches.has(account.id)
        : expanded.has(account.id))
      visible.push({ ...account, depth, expandable, open })

      if (open && children) {
        for (let i = children.length - 1; i >= 0; i--) {
          stack.push({ account: children[i]!, depth: depth + 1 })
        }
      }
    }
    return visible
  })

  function toggle(id: string) {
    const state = filtered.value ? collapsedMatches : expanded
    if (state.has(id)) state.delete(id)
    else state.add(id)
  }

  function setLeaf(id: string, isLeaf: boolean | undefined) {
    for (const siblings of branches.values()) {
      const parent = siblings.find(account => account.id === id)
      if (parent) {
        // عند الحذف من نتائج البحث قد لا يكون أبناء هذا الأب محمّلين في الشجرة.
        if (isLeaf !== undefined) parent.isLeaf = isLeaf
        else if (parent.parentGuid) invalidate(parent.parentGuid)
        break
      }
    }
    if (isLeaf) expanded.delete(id)
  }

  async function loadChildren(id: string) {
    if (pending.has(id) || branches.has(id) || filtered.value) return
    const controller = new AbortController()
    pending.set(id, controller)
    failed.delete(id)
    try {
      const children = await fetchRows(controller.signal, id)
      if (controller.signal.aborted) return
      branches.set(id, children)
      if (!children.length) setLeaf(id, true)
    } catch {
      if (!controller.signal.aborted) failed.add(id)
    } finally {
      if (pending.get(id) === controller) pending.delete(id)
    }
  }

  // عند استعادة الفروع المفتوحة لا نحمّل إلا ما أصبح مرئياً منها.
  watch(rows, visible => {
    if (filtered.value) return
    for (const row of visible) {
      if (row.open && !failed.has(row.id)) void loadChildren(row.id)
    }
  })

  function invalidate(id: string) {
    pending.get(id)?.abort()
    pending.delete(id)
    failed.delete(id)
    branches.delete(id)
  }

  function refresh(oldParent?: string | null, account?: { parentGuid: string | null; isActive: boolean }, id?: string) {
    const newParent = account?.parentGuid

    // يظهر اسم الحساب عند أبنائه، وقد يؤدي إيقافه أو نقله إلى إيقاف جميع فروعه.
    if (id) {
      const stack = [id]
      while (stack.length) {
        const current = stack.pop()!
        if (!account?.isActive || oldParent !== newParent) {
          for (const child of branches.get(current) ?? []) stack.push(child.id)
        }
        invalidate(current)
      }
      if (!account) expanded.delete(id)
      if (oldParent && oldParent !== newParent) {
        const siblings = branches.get(oldParent)
        if (!siblings) setLeaf(oldParent, undefined)
        else if (siblings.length === 1 && siblings[0]?.id === id) setLeaf(oldParent, true)
      }
    }
    for (const parent of new Set([oldParent, newParent])) {
      if (!parent) continue
      if (parent === newParent && parent !== oldParent) setLeaf(parent, false)
      invalidate(parent)
    }
    const rootChanged = oldParent === null || newParent === null
    if (rootChanged) branches.delete(null)
    return filtered.value || rootChanged
  }

  return {
    tree: reactive({ rows, load }),
    toggle, pending, failed, retry: loadChildren, refresh,
  }
}
