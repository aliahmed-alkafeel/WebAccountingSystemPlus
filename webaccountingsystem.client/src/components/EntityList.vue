<script setup lang="ts">
import api from '@/services/api'
import { isAxiosError } from 'axios'
import { computed, onUnmounted, ref, shallowRef, watch } from 'vue'
import { useRoute } from 'vue-router'
import { useDisplay } from 'vuetify'

export type Row = Record<string, unknown>

export type Column = {
  key: string
  title: string
  width?: number
  sortable?: boolean
  value?: (row: Row) => string
  headerProps?: { class?: string }
}

type PagedResponse = {
  items: {
    items: Row[]
    totalCount: number
  }
}

type Sort = {
  key: string
  order?: 'asc' | 'desc' | boolean
}

type TableOptions = {
  page: number
  itemsPerPage: number
  sortBy: readonly Sort[]
}

export type ListParams = Record<string, string | number | boolean | undefined>

const emit = defineEmits<{
  edit: [item: Row]
  delete: [item: Row]
}>()

const props = defineProps<{
  endpoint: string
  columns: Column[]
  query?: Record<string, string | number | boolean>
  disablePagination?: boolean
  tree?: {
    rows: Row[]
    load: (endpoint: string, params: ListParams, signal: AbortSignal) => Promise<void>
  }
  rowProps?: (context: { item: Row }) => { class?: string }
}>()

const route = useRoute()
const { mobile, mdAndDown, lgAndDown } = useDisplay()
const actionsWidth = computed(() => {
  if (mobile.value) return 90
  if (mdAndDown.value) return 100
  if (lgAndDown.value) return 110
  return 130
})

const headers = computed(() => [
  ...props.columns.map(column => ({
    ...column,
    width: column.width !== undefined
      ? `calc(${column.width}% - ${actionsWidth.value * column.width / 100}px)`
      : undefined,
  })),
  {
    key: 'actions',
    title: 'الإجراءات',
    sortable: false,
    width: `${actionsWidth.value}px`,
    align: 'center' as const,
  },
])

const hasColumnWidths = computed(() =>
  headers.value.some(header => header.width !== undefined),
)

const serverItems = shallowRef<Row[]>([])
const totalItems = ref(0)
const page = ref(1)
const itemsPerPage = ref(props.disablePagination ? -1 : 10)
const loading = ref(true)
const error = ref('')
const needsLogin = ref(false)

let request: AbortController | undefined
let lastOptions: TableOptions = { page: 1, itemsPerPage: itemsPerPage.value, sortBy: [] }

watch(
  () => props.query,
  () => {
    if (page.value !== 1) {
      page.value = 1
    } else {
      void loadItems({ ...lastOptions, page: 1 })
    }
  },
)

async function loadItems(options: TableOptions) {
  lastOptions = options
  request?.abort()

  const controller = new AbortController()
  request = controller

  loading.value = true
  error.value = ''
  needsLogin.value = false

  try {
    const sort = options.sortBy[0]
    const sortValue =
      sort?.order === 'asc' || sort?.order === 'desc'
        ? `${sort.key}_${sort.order}`
        : undefined

    const params = {
      ...props.query,
      page: options.page,
      pageSize: options.itemsPerPage,
      sort: sortValue,
    }
    if (props.tree) {
      await props.tree.load(props.endpoint, params, controller.signal)
      return
    }

    const { data } = await api.get<PagedResponse>(props.endpoint, {
      signal: controller.signal,
      headers: {
        Accept: 'application/json',
      },
      params,
    })

    if (controller.signal.aborted) return

    const page = data?.items

    if (
      !page ||
      !Array.isArray(page.items) ||
      !Number.isSafeInteger(page.totalCount) ||
      page.totalCount < 0
    ) {
      throw new Error('Expected a paginated response')
    }

    serverItems.value = page.items
    totalItems.value = page.totalCount
  } catch (cause) {
    if (controller.signal.aborted) return

    needsLogin.value =
      isAxiosError(cause) && cause.response?.status === 401

    error.value = needsLogin.value
      ? 'سجّل الدخول لعرض هذه البيانات.'
      : 'تعذّر تحميل البيانات.'
  } finally {
    if (!controller.signal.aborted) loading.value = false
  }
}

defineExpose({ reload: () => loadItems(lastOptions) })

onUnmounted(() => request?.abort())
</script>

<template>
  <div>
    <v-alert v-if="error" type="error" variant="tonal">
      {{ error }}

      <template v-if="needsLogin" #append>
        <v-btn
          :to="{ name: 'login', query: { returnTo: String(route.name) } }"
          variant="text"
        >
          تسجيل الدخول
        </v-btn>
      </template>
    </v-alert>

    <v-card v-show="!error" class="entity-table-card" variant="outlined">
      <v-data-table-server
        class="data-table"
        :class="{ 'data-table--percent-widths': hasColumnWidths && !mobile }"
        :style="{ '--entity-column-count': headers.length }"
        fixed-header
        v-model:page="page"
        v-model:items-per-page="itemsPerPage"
        :hide-default-footer="props.disablePagination"
        :items-per-page-options="[10, 25, 50]"
        :headers="headers"
        :items="props.tree?.rows ?? serverItems"
        :items-length="props.tree?.rows.length ?? totalItems"
        :loading="loading"
        :row-props="props.rowProps"
        item-value="id"
        page-text="{0} إلى {1} من أصل {2}"
        loading-text="جارٍ تحميل البيانات..."
        no-data-text="لا توجد سجلات."
        @update:options="loadItems">
        <template v-for="name in Object.keys($slots)" v-slot:[name]="slotProps">
          <slot :name="name" v-bind="slotProps" />
        </template>
<template #item.actions="{ item }">
  <div class="d-flex justify-center ga-2">
    <v-btn
      icon="mdi-pencil-outline"
      color="primary"
      variant="text"
      size="small"
      title="تعديل"
      @click.stop="emit('edit', item)" />

    <v-btn
      icon="mdi-delete-outline"
      color="error"
      variant="text"
      size="small"
      title="حذف"
      @click.stop="emit('delete', item)"
    />
  </div>
</template>
      </v-data-table-server>
    </v-card>
  </div>
</template>

<style scoped>
.entity-table-card {
  border-color: rgb(var(--v-theme-outline));
  border-radius: 1rem;
  background: rgb(var(--v-theme-surface));
  box-shadow: 0 8px 24px rgba(var(--v-theme-shadow), 0.06);
}

  .data-table :deep(.v-table__wrapper) {
    min-height: calc( var(--v-table-header-height) + var(--v-table-row-height) * 10 );
    max-height: 800px;
    overflow-y: auto;
  }

.data-table :deep(.v-table__wrapper > table) {
  min-width: calc(var(--entity-column-count) * 6.5rem);
}

.data-table :deep(.v-table__wrapper > table > thead > tr > th) {
  background: rgb(var(--v-theme-surface-tint));
  color: rgb(var(--v-theme-on-surface));
  font-weight: 700;
}

.data-table--percent-widths :deep(.v-table__wrapper > table) {
  table-layout: fixed;
}

.data-table--percent-widths :deep(th),
.data-table--percent-widths :deep(td) {
  overflow-wrap: anywhere;
}

.data-table :deep(.v-data-table-footer) {
  justify-content: center;
  padding-block: 0.5rem;
  border-block-start: 1px solid rgb(var(--v-theme-outline));
}
  .data-table :deep(tbody tr > td) {
    padding-block: 8px;
  }

  .data-table :deep(tbody tr:hover > td) {
    background-color: rgb(var(--v-theme-surface-tint));
  }

  .data-table :deep(tbody tr.inactive-row > td) {
    background-color: rgb(var(--v-theme-surface-muted));
    color: rgb(var(--v-theme-secondary));
  }
</style>
