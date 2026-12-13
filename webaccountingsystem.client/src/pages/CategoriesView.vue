<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { formatStatus } from '../components/entityListFormat'

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّال', falseLabel: 'غير فعّال' },
]

const columns: Column[] = [
  { key: 'name', title: 'اسم الصنف', width: 35 },
  {
    key: 'isActive', title: 'الحالة', width: 18, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات' },
]
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">الأصناف</h1>
    <InsertEntity type="صنف"></InsertEntity>
    <EntityFilters search-label="اسم الصنف" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/categories/GetPaged" :columns="columns" :query="query" ></EntityList>
  </section>
</template>
