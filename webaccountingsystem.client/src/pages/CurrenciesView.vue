<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّالة', falseLabel: 'غير فعّالة' },
  { key: 'isMain', label: 'نوع العملة', type: 'boolean', trueLabel: 'رئيسية', falseLabel: 'ثانوية' },
]

const columns: Column[] = [
  { key: 'currencyName', title: 'العملة', width: 23 },
  { key: 'currencySymbol', title: 'الرمز', width: 12 },
  { key: 'currencyEqual', title: 'سعر الصرف', width: 16 },
  {
    key: 'isMain', title: 'نوع العملة', width: 16, sortable: false,
    value: row => row.isMain ? 'أساسية' : 'ثانوية',
  },
  {
    key: 'isActive', title: 'الحالة', width: 14, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">العملات</h1>
    <EntityFilters search-label="اسم العملة أو رمزها" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/currencies/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
