<script setup lang="ts">
import EntityList from '../components/EntityList.vue'

const columns = [
  { key: 'firstName', title: 'الاسم الأول' },
  { key: 'lastName', title: 'اسم العائلة' },
  { key: 'group.groupName', title: 'المجموعة' },
]
</script>

<template>
  <EntityList title="الموظفون" endpoint="/api/employees" :columns="columns" />
</template>
