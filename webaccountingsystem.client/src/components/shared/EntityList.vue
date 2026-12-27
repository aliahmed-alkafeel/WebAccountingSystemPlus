<script setup lang="ts">
import api from '@/services/api'
import { computed, onUnmounted, ref, shallowRef, watch } from 'vue'
import { useDisplay } from 'vuetify'
import EntityPagination from './EntityPagination.vue'
export type Row = Record<string, unknown>

export type Column = {
  key: string
  title: string
  width?: number
  sortable?: boolean
  value?: (row: Row) => string
  headerProps?: { class?: string }
}

export type PagedResponse<T = Row> = {
  items: T[]
  totalCount: number
}

type TableOptions = {
  page: number
  itemsPerPage: number
  sortBy: readonly {
    key: string
    order?: 'asc' | 'desc' | boolean
  }[]
}

export type ListParams = Record<string, string | number | boolean | undefined>

const emit = defineEmits<{
  edit: [item: Row]
  delete: [item: Row]
}>()

const props = defineProps<{
  endpoint: string
  columns: Column[]
  canManage: boolean
  form: { id: string; formOpen: boolean; deleteOpen: boolean }
  query?: Record<string, string | number | boolean>
  disablePagination?: boolean
  tree?: {
    rows: Row[]
    load: (endpoint: string, params: ListParams, signal: AbortSignal) => Promise<void>
  }
  rowProps?: (context: { item: Row }) => { class?: string }
}>()

const { mobile, mdAndDown, lgAndDown } = useDisplay()
const actionsWidth = computed(() => {
  if (!props.canManage) return 0
  if (mobile.value) return 90
  if (mdAndDown.value) return 100
  if (lgAndDown.value) return 110
  return 130
})

const headers = computed(() => {
const columns = props.columns.map(column => ({
  ...column,
  width: column.width !== undefined
    ? `calc(${column.width}cqw - ${actionsWidth.value * column.width / 100}px)`
    : undefined,
}))
  if (!props.canManage) return columns
  return [...columns, {
    key: 'actions',
    title: 'الإجراءات',
    sortable: false,
    width: `${actionsWidth.value}px`,
    align: 'center' as const,
    cellProps: { style: { paddingBlock: '4px' } },
  }]
})

const hasColumnWidths = computed(() =>
  props.columns.some(column => column.width !== undefined),
)

const serverItems = shallowRef<Row[]>([])
const totalItems = ref(0)
const page = ref(1)
const itemsPerPage = ref(props.disablePagination ? -1 : 10)
const loading = ref(true)
const error = ref('')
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

  try {
    const sort = options.sortBy[0]

    const params = {
      ...props.query,
      page: options.page,
      pageSize: options.itemsPerPage,
      sortBy: sort?.key,
      sortOrder: sort?.order,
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

    if (
      !Array.isArray(data?.items) ||
      !Number.isSafeInteger(data.totalCount) ||
      data.totalCount < 0
    ) {
      throw new Error('Expected a paginated response')
    }

    serverItems.value = data.items
    totalItems.value = data.totalCount
  } catch {
    if (controller.signal.aborted) return
    error.value = 'تعذّر تحميل البيانات.'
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
    </v-alert>
    <v-card v-show="!error" class="entity-table-card" variant="outlined">
      <v-data-table-server
        class="data-table"
        :class="{ 'data-table--percent-widths': hasColumnWidths && !mobile }"
        :style="{ '--entity-column-count': headers.length }"
        v-model:page="page"
        v-model:items-per-page="itemsPerPage"
        :headers="headers"
        :items="props.tree?.rows ?? serverItems"
        :items-length="props.tree?.rows.length ?? totalItems"
        :loading="loading"
        :row-props="context => ({
          class: [
            props.rowProps?.(context)?.class,
            { 'selected-row': form.id && (form.formOpen || form.deleteOpen) && form.id === context.item.id },
          ],
        })"
        item-value="id"
        loading-text="جارٍ تحميل البيانات..."
        no-data-text="لا توجد سجلات."
        @update:options="loadItems">
        <template v-for="name in Object.keys($slots)" v-slot:[name]="slotProps">
          <slot :name="name" v-bind="slotProps" />
        </template>
        <template v-if="!$slots['item.isActive']" #[`item.isActive`]="{ item, value }">
          <v-chip
            v-if="typeof item.isActive === 'boolean'"
            :color="item.isActive ? 'success' : 'error'"
            size="small"
            variant="tonal"
          >
            {{ value }}
          </v-chip>
          <template v-else>{{ value }}</template>
        </template>
        <template v-if="canManage" #[`item.actions`]="{ item }">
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
              @click.stop="emit('delete', item)" />
          </div>
        </template>
        <template #bottom="{ pageCount, itemsLength, setItemsPerPage }">
          <EntityPagination
            v-if="!disablePagination"
            v-model:page="page"
            :items-per-page="itemsPerPage"
            :items-length="itemsLength"
            :page-count="pageCount"
            @update:items-per-page="setItemsPerPage"
          />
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
    container-type: inline-size;
    height: calc( var(--v-table-header-height) + var(--v-table-row-height) * 10 );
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

  .data-table :deep(tbody tr > td) {
    padding-block: 6px;
  }

  .data-table :deep(tbody tr:hover > td) {
    background-color: rgb(var(--v-theme-surface-tint));
  }

  .data-table :deep(tbody tr.inactive-row > td) {
    background-color: rgb(var(--v-theme-surface-muted));
    color: rgb(var(--v-theme-secondary));
  }
  .data-table :deep(tbody tr.selected-row > td) {
    background-color: rgba(255, 193, 7, 0.25);
  }
  .data-table :deep(thead) {
    position: sticky;
    top: 0;
    z-index: 2;
  }
/*  .data-table :deep(.v-table__wrapper) {
    height: calc(var(--v-table-header-height) + var(--v-table-row-height) * 10);
  }*/
</style>
