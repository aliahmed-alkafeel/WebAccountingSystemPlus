<script setup lang="ts">
import EntityList from '../components/EntityList.vue'

const columns = [
  { key: 'groupName', title: 'اسم المجموعة' },
  { key: 'notes', title: 'الملاحظات' },
]
</script>

<template>
  <EntityList title="المجموعات" endpoint="/api/groups" :columns="columns" />
</template>
