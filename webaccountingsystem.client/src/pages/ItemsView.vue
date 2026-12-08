<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Row } from '../components/EntityList.vue'

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'minPrice', label: 'الحد الأدنى للسعر', type: 'number' },
  { key: 'maxPrice', label: 'الحد الأعلى للسعر', type: 'number' },
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّالة', falseLabel: 'غير فعّالة' },
]

const columns = [
  { key: 'code', title: 'رمز المادة', width: 13, sortable: false },
  { key: 'name', title: 'الاسم', width: 22 },
  { key: 'category.name', title: 'الصنف', width: 16 },
  {
    key: 'price',
    title: 'السعر',
    width: 13,
    headerProps: { class: 'price-heading' },
  },
  { key: 'isActive', title: 'الحالة', width: 12 },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]

function itemRowProps({ item }: { item: Row }) {
  return item.isActive === false ? { class: 'inactive-row' } : {}
}
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">المواد</h1>
    <EntityFilters search-label="اسم المادة" :filters="filters" @apply="query = $event" />
<EntityList
  class="items-table"
  endpoint="/api/items/GetPaged"
  :columns="columns"
  :query="query"
  :row-props="itemRowProps"
>

  <template #item.isActive="{ value }">
    <v-chip :color="value === true ? 'success' : 'secondary'" size="small">
      {{ value === true ? 'فعّال' : 'غير فعّال' }}
    </v-chip>
  </template>
</EntityList>
  </section>
</template>
<style scoped>
.items-table :deep(tbody tr > td) {
  padding-block: 12px;
}

.items-table :deep(tbody tr:hover > td) {
  background-color: rgb(var(--v-theme-surface-tint));
}

  .items-table :deep(tbody tr.inactive-row > td) {
    background-color: rgb(var(--v-theme-surface-muted));
    color: rgb(var(--v-theme-secondary));
  }
</style>
