<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { createCategoryRules as rules } from '@/validators/categories'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column, type Row } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'
function editCategory(item: Row) {
  console.log('Edit:', item.id)
}

function deleteCategory(item: Row) {
  console.log('Delete:', item.id)
}
const list = useTemplateRef('list')
const category = ref({ name: '', isActive: true, notes: '' })

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّال', falseLabel: 'غير فعّال' },
]

const columns: Column[] = [
  { key: 'name', title: 'اسم الصنف', width: 35 },
  {
    key: 'isActive', title: 'الحالة', width: 18, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات' },
]
</script>

<template>
  <section>
    <AppHeader title="الأصناف">
      <InsertEntity
        type="صنف"
        endpoint="/api/categories"
        :data="category"
        @saved="list?.reload()"
      >
        <v-text-field v-model="category.name" label="اسم الصنف" :rules="rules.name" />
        <v-checkbox v-model="category.isActive" label="فعّال" hide-details />
        <v-textarea v-model="category.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="اسم الصنف" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/categories/GetPaged" :columns="columns" :query="query"   @edit="editCategory"
  @delete="deleteCategory"/>
  </section>
</template>
