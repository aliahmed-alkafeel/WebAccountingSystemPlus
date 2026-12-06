<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList from '../components/EntityList.vue'

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'roleName', label: 'اسم الصلاحية' },
]

const columns = [
  { key: 'groupName', title: 'اسم المجموعة', width: 25 },
  { key: 'rolesText', title: 'الصلاحيات', width: 50, sortable: false },
  { key: 'notes', title: 'الملاحظات' },
]
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">المجموعات</h1>
    <EntityFilters search-label="اسم المجموعة" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/groups/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
