<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'billType', label: 'نوع الفاتورة' },
  { key: 'fromDate', label: 'من تاريخ', type: 'date' },
  { key: 'toDate', label: 'إلى تاريخ', type: 'date' },
]

const columns: Column[] = [
  { key: 'billNumber', title: 'رقم الفاتورة', width: 12 },
  { key: 'billType', title: 'النوع', width: 9 },
  { key: 'accountTree.accountName', title: 'الحساب', width: 18 },
  { key: 'date', title: 'التاريخ', width: 12, value: row => formatDate(row.date) },
  { key: 'totalAmount', title: 'الإجمالي', width: 12, sortable: false },
  { key: 'currency.currencySymbol', title: 'العملة', width: 10, sortable: false },
  { key: 'currencyEqualValue', title: 'سعر الصرف', width: 12, sortable: false },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">الفواتير</h1>
    <EntityFilters search-label="رقم الفاتورة أو اسم الحساب" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/bills/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
