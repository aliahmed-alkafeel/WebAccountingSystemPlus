<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'voucherType', label: 'نوع السند' },
  { key: 'minAmount', label: 'الحد الأدنى للمبلغ', type: 'number' },
  { key: 'fromDate', label: 'من تاريخ', type: 'date' },
  { key: 'toDate', label: 'إلى تاريخ', type: 'date' },
]

const columns: Column[] = [
  { key: 'voucherNumber', title: 'رقم السند', width: 12 },
  { key: 'voucherType', title: 'النوع', width: 10 },
  { key: 'accountTree.accountName', title: 'الحساب', width: 18, sortable: false },
  { key: 'date', title: 'التاريخ', width: 12, value: row => formatDate(row.date) },
  { key: 'amount', title: 'المبلغ', width: 12 },
  { key: 'currency.currencySymbol', title: 'العملة', width: 10 },
  { key: 'currencyEqualValue', title: 'سعر الصرف', width: 12, sortable: false },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">السندات</h1>
    <EntityFilters search-label="رقم السند أو اسم الحساب" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/vouchers/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
