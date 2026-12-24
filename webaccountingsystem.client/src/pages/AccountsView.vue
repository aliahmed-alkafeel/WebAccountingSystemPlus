<script setup lang="ts">
import { computed, reactive, ref, shallowRef, useTemplateRef, watch } from 'vue'
import api from '@/services/api'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { activeOptions } from '@/composables/useEntityOptions'
import { hasPermission } from '@/services/permissionService'
import { useAccountTree } from '@/composables/useAccountTree'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Column, type PagedResponse, type Row } from '../components/shared/EntityList.vue'
import { formatStatus } from '../components/shared/entityListFormat'
import { accountRules } from '@/validators/accountsTree'

const list = useTemplateRef('list')
const { tree, toggle, pending, failed, retry, refresh } = useAccountTree()
const form = reactive(useEntityForm('/api/accounts', () => ({
  accountCode: '',
  accountName: '',
  parentGuid: null as string | null,
  isActive: true,
  notes: '',
})))

let previousParent: string | null

function editAccount(row: Row) {
  form.edit({
    id: row.id,
    accountCode: row.accountCode,
    accountName: row.accountName,
    parentGuid: row.parentGuid ?? null,
    isActive: row.isActive,
    notes: row.notes ?? '',
  })
  previousParent = form.data.parentGuid
}

function confirmDelete(row: Row) {
  previousParent = row.parentGuid ? String(row.parentGuid) : null
  form.confirmDelete(row.id, row.accountName)
}

function saved() {
  const reload = form.mode === 'edit'
    ? refresh(previousParent, form.data, form.id)
    : refresh(undefined, form.data)
  previousParent = form.data.parentGuid
  parents.value = activeOptions(parents.value, previousParent)
  if (reload) void list.value?.reload()
}

function deleted() {
  if (refresh(previousParent, undefined, form.id)) void list.value?.reload()
}

type Parent = { id: string; accountCode: string; accountName: string; isActive: boolean }
const parentTitle = (item: Parent) => `${item.accountCode} - ${item.accountName}`
const parents = shallowRef<Parent[]>([])
const selectedParent = computed(() => parents.value.find(item => item.id === form.data.parentGuid))
const parentSearch = ref('')
const findingParent = ref(false)
const parentError = ref('')

// نعرض الحسابات الظاهرة ونبحث في الخادم عن أي أب لم يُحمّل فرعه بعد.
watch([
  () => form.formOpen && hasPermission('عرض شجرة الحسابات') && hasPermission('إدارة شجرة الحسابات'),
  parentSearch,
], ([open, text], _, onCleanup) => {
  findingParent.value = false
  parentError.value = ''
  if (!open) {
    parentSearch.value = ''
    parents.value = []
    return
  }
  function showOptions(items: Parent[]) {
    const selected = selectedParent.value
    const options = items.filter(item => item.id !== form.id)
    if (selected && !options.some(item => item.id === selected.id)) options.unshift(selected)
    parents.value = activeOptions(options, form.mode === 'edit' ? previousParent : null)
  }
  const search = text?.trim()
  if (!search || (selectedParent.value && search === parentTitle(selectedParent.value))) {
    showOptions(tree.rows)
    return
  }

  const controller = new AbortController()
  findingParent.value = true
  const timer = setTimeout(async () => {
    try {
      const { data } = await api.get<PagedResponse<Parent>>('/api/accounts/GetPaged', {
        params: { page: 1, pageSize: -1, search },
        signal: controller.signal,
      })
      if (!controller.signal.aborted) showOptions(data.items)
    } catch {
      if (!controller.signal.aborted) parentError.value = 'تعذّر البحث عن الحساب الأب.'
    } finally {
      if (!controller.signal.aborted) findingParent.value = false
    }
  }, 250)
  onCleanup(() => {
    clearTimeout(timer)
    controller.abort()
  })
})
watch(
  () => form.data.parentGuid,
  async (parentGuid, _, onCleanup) => {
    if (selectedParent.value?.isActive === false) form.data.isActive = false
    if (form.mode !== 'insert' || !form.formOpen) return

    form.data.accountCode = ''

    if (!parentGuid) return

    const parent = selectedParent.value
    if (!parent) return

    const controller = new AbortController()
    onCleanup(() => controller.abort())

      const { data } = await api.get<PagedResponse<Parent>>('/api/accounts/GetPaged', {
        params: {
          parentGuid,
          page: 1,
          pageSize: -1,
        },
        signal: controller.signal,
      })

      if (controller.signal.aborted || !form.formOpen) return

      const prefix = parent.accountCode

      const numbers = data.items
        .filter(item => item.accountCode.startsWith(prefix))
        .map(item => Number(item.accountCode.slice(prefix.length)))
        .filter(number => Number.isInteger(number) && number > 0)

      const nextNumber = Math.max(0, ...numbers) + 1

      if (nextNumber > 99) return

      form.data.accountCode = prefix + String(nextNumber).padStart(2, '0')
  }
)
const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّال', falseLabel: 'غير فعّال' },
  { key: 'isLeaf', label: 'نوع العقدة', type: 'boolean', trueLabel: 'حساب فرعي', falseLabel: 'حساب رئيسي' },
]

const columns: Column[] = [
  { key: 'accountCode', title: 'رمز الحساب', width: 15 },
  { key: 'accountName', title: 'اسم الحساب', width: 24 },
  { key: 'parent.accountName', title: 'الحساب الأب', width: 20, sortable: false },
  {
    key: 'isLeaf', title: 'نوع الحساب', width: 14, sortable: false,
    value: row => row.isLeaf ? 'فرعي' : 'رئيسي',
  },
  {
    key: 'isActive', title: 'الحالة', width: 12, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader type="حساب" :can-add="hasPermission('إدارة شجرة الحسابات')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة شجرة الحسابات')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="حساب"
      :endpoint="form.endpoint"
      :data="form.data"
      @saved="saved"
      @inserted="form.reset(); parentSearch = ''"
    >

      <v-text-field
        class="half"
        v-model="form.data.accountName"
        label="اسم الحساب"
        :rules="accountRules.accountName" />
      <v-autocomplete
        v-if="hasPermission('عرض شجرة الحسابات')"
        class="half"
        v-model="form.data.parentGuid"
        v-model:search="parentSearch"
        :items="parents"
        item-value="id"
        :item-title="parentTitle"
        :loading="findingParent"
        :error-messages="parentError"
        no-filter
        hide-selected
        label="الحساب الأب"
        clearable
        :rules="accountRules.parentGuid"
      />
            <v-text-field
        class="half"
        v-model="form.data.accountCode"
        label="رمز الحساب"
        :rules="accountRules.accountCode"
      />
      <v-checkbox
        class="half"
        v-model="form.data.isActive"
        :disabled="(selectedParent?.isActive === false && !form.data.isActive) || undefined"
        label="فعّال"
        hide-details
      />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="accountRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة شجرة الحسابات')"
      v-model="form.deleteOpen"
      type="حساب"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="deleted"
    />
    <EntityFilters search-label="رمز الحساب أو اسمه" :filters="filters" @apply="query = $event" />
    <EntityList
      :form="form"
      :can-manage="hasPermission('إدارة شجرة الحسابات')"
      ref="list"
      endpoint="/api/accounts/GetPaged"
      :columns="columns"
      :query="query"
      disable-pagination
      :tree="tree"
      @edit="editAccount"
      @delete="confirmDelete">

      <template #[`item.accountCode`]="{ item }">
        <div class="account-code" :style="{ '--indent': `${item.depth}rem` }">
          <v-btn
            v-if="item.expandable"
            :icon="failed.has(item.id) ? 'mdi-refresh' : item.open ? 'mdi-chevron-down' : 'mdi-chevron-left'"
            :loading="pending.has(item.id)"
            :color="failed.has(item.id) ? 'error' : 'primary'"
            :aria-expanded="item.open"
            :title="failed.has(item.id) ? 'تعذّر تحميل الحسابات الفرعية. إعادة المحاولة' : item.open ? 'طي الحساب' : 'توسيع الحساب'"
            variant="text"
            size="28"
            @click.stop="failed.has(item.id) ? retry(item.id) : toggle(item.id)"
          />
          <span v-else class="arrow-space" />
          <v-icon
            :icon="item.isLeaf ? 'mdi-file-outline' : item.open ? 'mdi-folder-open' : 'mdi-folder'"
            :color="item.isLeaf ? 'secondary' : 'primary'"
            size="20"
            aria-hidden="true"
          />
          <span class="code-value">{{ item.accountCode }}</span>
        </div>
      </template>
      <template #[`item.isLeaf`]="{ item, value }">
        <v-chip :color="item.isLeaf ? 'info' : 'primary'" size="small" variant="tonal">
          {{ value }}
        </v-chip>
      </template>
    </EntityList>
  </section>
</template>

<style scoped>
.account-code {
  display: flex;
  align-items: center;
}

.account-code::before {
  content: '';
  flex: 0 1 var(--indent);
}

.arrow-space {
  flex: 0 0 28px;
}

.code-value {
  flex: none;
  margin-inline-start: 4px;
  max-width: calc(100% - 52px);
  overflow-wrap: anywhere;
}
</style>
