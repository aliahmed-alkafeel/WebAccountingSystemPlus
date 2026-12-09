<script setup lang="ts">
import axios from 'axios'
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

const props = defineProps<{
  endpoint: string
  columns: Column[]
  query?: Record<string, string | number | boolean>
  rowProps?: (context: { item: Row }) => { class?: string }
}>()

const route = useRoute()
const { mobile } = useDisplay()

const headers = computed(() =>
  props.columns.map((column, index) => ({
    ...column,
    width:
      index < props.columns.length - 1 && column.width !== undefined
        ? `${column.width}%`
        : undefined,
  })),
)

const hasColumnWidths = computed(() =>
  headers.value.some(header => header.width !== undefined),
)

const serverItems = shallowRef<Row[]>([])
const totalItems = ref(0)
const page = ref(1)
const itemsPerPage = ref(10)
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

    const token = localStorage.getItem('token')

    const { data } = await axios.get<PagedResponse>(props.endpoint, {
      signal: controller.signal,
      headers: {
        Accept: 'application/json',
        Authorization: `Bearer ${token}`
      },
      params: {
        ...props.query,
        page: options.page,
        pageSize: options.itemsPerPage,
        sort: sortValue,
      },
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
      axios.isAxiosError(cause) && cause.response?.status === 401

    error.value = needsLogin.value
      ? 'سجّل الدخول لعرض هذه البيانات.'
      : 'تعذّر تحميل البيانات.'
  } finally {
    if (!controller.signal.aborted) loading.value = false
  }
}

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
        :style="{ '--entity-column-count': columns.length }"
        fixed-header
        v-model:page="page"
        v-model:items-per-page="itemsPerPage"
        :items-per-page-options="[10, 25, 50]"
        :headers="headers"
        :items="serverItems"
        :items-length="totalItems"
        :loading="loading"
        :row-props="props.rowProps"
        item-value="id"
        page-text="{0} إلى {1} من أصل {2}"
        loading-text="جارٍ تحميل البيانات..."
        no-data-text="لا توجد سجلات."
        @update:options="loadItems"
        height="576px">
        <template v-for="name in Object.keys($slots)" v-slot:[name]="slotProps">
          <slot :name="name" v-bind="slotProps" />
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
  max-height: min(64vh, 42rem);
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
</style>
