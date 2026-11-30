<script setup lang="ts">
import EntityList from '../components/EntityList.vue'

const columns = [
  { key: 'billNumber', title: 'رقم الفاتورة' },
  { key: 'billType', title: 'النوع' },
  { key: 'accountTree.accountName', title: 'الحساب' },
  { key: 'date', title: 'التاريخ' },
]
</script>

<template>
  <EntityList title="الفواتير" endpoint="/api/bills" :columns="columns" />
</template>
