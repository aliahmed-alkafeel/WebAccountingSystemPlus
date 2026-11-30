<script setup lang="ts">
import EntityList from '../components/EntityList.vue'

const columns = [
  { key: 'accountCode', title: 'رمز الحساب' },
  { key: 'accountName', title: 'اسم الحساب' },
]
</script>

<template>
  <EntityList title="شجرة الحسابات" endpoint="/api/accounts" :columns="columns" />
</template>
