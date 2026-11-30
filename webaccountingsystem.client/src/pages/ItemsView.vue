<script setup lang="ts">
import EntityList from '../components/EntityList.vue'

const columns = [
  { key: 'name', title: 'الاسم' },
  { key: 'category.name', title: 'الصنف' },
  { key: 'price', title: 'السعر' },
]
</script>

<template>
  <EntityList title="المواد" endpoint="/api/items" :columns="columns" />
</template>
