<script setup lang="ts">
import EntityList from '../components/EntityList.vue'

const columns = [
  { key: 'voucherNumber', title: 'رقم السند' },
  { key: 'voucherType', title: 'النوع' },
  { key: 'amount', title: 'المبلغ' },
  { key: 'currency.currencySymbol', title: 'العملة' },
  { key: 'date', title: 'التاريخ' },
]
</script>

<template>
  <EntityList title="السندات" endpoint="/api/vouchers" :columns="columns" />
</template>
