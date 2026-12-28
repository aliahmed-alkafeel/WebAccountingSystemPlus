<script setup lang="ts">
import { computed, reactive, ref, shallowRef, useTemplateRef, watch } from 'vue'
import api from '@/services/api'
import PageActions from '../components/shared/PageActions.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { useAccountTree } from '@/composables/useAccountTree'
import EntityFilters, {
    type ListFilter,
    type ListQuery,
} from '../components/shared/EntityFilters.vue'
import EntityList, {
    type Column,
    type PagedResponse,
    type Row,
} from '../components/shared/EntityList.vue'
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

function editAccount(row: Row) {
    form.edit({
      id: row.id,
      accountCode: row.accountCode,
      accountName: row.accountName,
      parentGuid: row.parentGuid ?? null,
      isActive: row.isActive,
      notes: row.notes ?? '',
    })
}

function confirmDelete(row: Row) {
    form.confirmDelete(row.id, row.accountName)
}

function saved() {
    const reload = refresh(form.data, form.id)

    accountsVersion.value++

    if (reload) void list.value?.reload()
}

function deleted() {
    if (refresh(undefined, form.id))
      void list.value?.reload()
}

type Parent = {
    id: string
    accountCode: string
    accountName: string
    parentGuid: string | null
    isLeaf: boolean
    isActive: boolean
}

const accounts = shallowRef<Parent[]>([])
const findingParent = ref(false)
const parentError = ref('')
const accountsVersion = ref(0)

const parentTitle = (item: Parent) =>
    `${item.accountCode} - ${item.accountName}`

const parents = computed(() => {
    if (form.mode !== 'edit' || !form.id)
      return accounts.value

    const childrenByParent = new Map<string, string[]>()

    for (const account of accounts.value) {
      if (!account.parentGuid) continue

      const children = childrenByParent.get(account.parentGuid) ?? []
      children.push(account.id)
      childrenByParent.set(account.parentGuid, children)
    }

    const excludedIds = new Set([form.id])

    for (const id of excludedIds) {
      for (const childId of childrenByParent.get(id) ?? [])
        excludedIds.add(childId)
    }

    return accounts.value.filter(account => !excludedIds.has(account.id))
})

const selectedParent = computed(() =>
    accounts.value.find(item => item.id === form.data.parentGuid)
)

watch(
    [
      () => form.formOpen &&
        hasPermission('عرض شجرة الحسابات') &&
        hasPermission('إدارة شجرة الحسابات'),
      () => form.data.isActive,
      accountsVersion,
    ],
    async ([open, isChildActive], _, onCleanup) => {
      accounts.value = []
      parentError.value = ''
      findingParent.value = false

      if (!open) return

      const controller = new AbortController()
      onCleanup(() => controller.abort())

      findingParent.value = true

      try {
        const { data } = await api.get<Parent[]>('/api/accounts/GetValidParentAccounts', {
          params: { isChildActive },
          signal: controller.signal,
        })

        if (!controller.signal.aborted)
          accounts.value = data
      } catch {
        if (!controller.signal.aborted)
          parentError.value = 'تعذّر تحميل الحسابات.'
      } finally {
        if (!controller.signal.aborted)
          findingParent.value = false
      }
    }
)

watch(
    () => form.formOpen ? form.data.parentGuid : null,
    async (parentGuid, _, onCleanup) => {
      if (selectedParent.value?.isActive === false)
        form.data.isActive = false

      if (form.mode !== 'insert' || !form.formOpen) return

      parentError.value = ''
      form.data.accountCode = ''

      const parent = selectedParent.value

      if (!parentGuid || !parent) return

      const prefix = parent.accountCode

      let children: Parent[] = []
      if (!parent.isLeaf) {
        // نحتاج رموز جميع الأبناء، حتى غير المؤهلين ليكونوا حسابات أب.
        const controller = new AbortController()
        onCleanup(() => controller.abort())
        try {
          const { data } = await api.get<PagedResponse<Parent>>('/api/accounts/GetPaged', {
            params: { parentGuid, pageSize: -1 },
            signal: controller.signal,
          })
          if (controller.signal.aborted || form.data.accountCode) return
          children = data.items
        } catch {
          if (!controller.signal.aborted)
            parentError.value = 'تعذّر تحميل الحسابات الفرعية.'
          return
        }
      }

      const numbers = children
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
    {
      key: 'isActive',
      label: 'الحالة',
      type: 'boolean',
      trueLabel: 'فعّال',
      falseLabel: 'غير فعّال',
    },
    {
      key: 'isLeaf',
      label: 'نوع العقدة',
      type: 'boolean',
      trueLabel: 'حساب فرعي',
      falseLabel: 'حساب رئيسي',
    },
]

const columns: Column[] = [
    { key: 'accountCode', title: 'رمز الحساب', width: 20 },
    { key: 'accountName', title: 'اسم الحساب', width: 24 },
    { key: 'parent.accountName', title: 'الحساب الأب', width: 21 },
    {
      key: 'isLeaf',
      title: 'نوع الحساب',
      width: 11,
      value: row => row.isLeaf ? 'فرعي' : 'رئيسي',
    },
    {
      key: 'isActive',
      title: 'الحالة',
      width: 10,
      value: row => formatStatus(row.isActive),
    },
    { key: 'notes', title: 'الملاحظات', width: 14 },
]
</script>

<template>
  <section>
    <PageActions type="حساب"
               :can-add="hasPermission('إدارة شجرة الحسابات')"
               @add="form.insert()" />

    <EntityForm v-if="hasPermission('إدارة شجرة الحسابات')"
                v-model="form.formOpen"
                :mode="form.mode"
                type="حساب"
                :endpoint="form.endpoint"
                :data="form.data"
                @saved="saved"
                @inserted="form.reset()">
      <v-text-field v-model="form.data.accountName"
                    label="اسم الحساب"
                    :rules="accountRules.accountName" />

      <v-autocomplete v-if="hasPermission('عرض شجرة الحسابات')"
                      v-model="form.data.parentGuid"
                      :items="parents"
                      item-value="id"
                      :item-title="parentTitle"
                      :loading="findingParent"
                      :disabled="findingParent"
                      :error-messages="parentError"
                      hide-selected
                      label="الحساب الأب"
                      clearable
                      :rules="accountRules.parentGuid" />

      <v-text-field class="half"
                    v-model="form.data.accountCode"
                    label="رمز الحساب"
                    :rules="accountRules.accountCode" />

      <v-switch class="half"
                v-model="form.data.isActive"
                :disabled="(selectedParent?.isActive === false && !form.data.isActive) || undefined"
                label="فعّال" />

      <v-textarea v-model="form.data.notes"
                  label="الملاحظات"
                  rows="2"
                  :rules="accountRules.notes" />
    </EntityForm>

    <DeleteEntity v-if="hasPermission('إدارة شجرة الحسابات')"
                  v-model="form.deleteOpen"
                  type="حساب"
                  :endpoint="form.endpoint"
                  :name="form.recordName"
                  @deleted="deleted" />

    <EntityFilters search-label="رمز الحساب أو اسمه"
                   :filters="filters"
                   @apply="query = $event" />

    <EntityList :form="form"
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
        <div class="account-code"
             :style="{ '--indent': `${item.depth}rem` }">
          <v-btn v-if="item.expandable"
                 :icon="failed.has(item.id) ? 'mdi-refresh' : item.open ? 'mdi-chevron-down' : 'mdi-chevron-left'"
                 :loading="pending.has(item.id)"
                 :color="failed.has(item.id) ? 'error' : 'primary'"
                 :aria-expanded="item.open"
                 :title="failed.has(item.id) ? 'تعذّر تحميل الحسابات الفرعية. إعادة المحاولة' : item.open ? 'طي الحساب' : 'توسيع الحساب'"
                 variant="text"
                 size="28"
                 @click.stop="failed.has(item.id) ? retry(item.id) : toggle(item.id)" />

          <span v-else class="arrow-space" />

          <v-icon :icon="item.isLeaf ? 'mdi-file-outline' : item.open ? 'mdi-folder-open' : 'mdi-folder'"
                  :color="item.isLeaf ? 'secondary' : 'primary'"
                  size="20"
                  aria-hidden="true" />

          <span class="code-value">{{ item.accountCode }}</span>
        </div>
      </template>

      <template #[`item.isLeaf`]="{ item, value }">
        <v-chip :color="item.isLeaf ? 'info' : 'primary'"
                size="small"
                variant="tonal">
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
