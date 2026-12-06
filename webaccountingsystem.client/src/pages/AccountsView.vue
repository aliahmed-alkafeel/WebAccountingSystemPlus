<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'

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
    <h1 class="text-h5 mb-4">شجرة الحسابات</h1>
    <EntityFilters search-label="رمز الحساب أو اسمه" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/accounts/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
