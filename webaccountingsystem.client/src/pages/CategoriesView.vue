<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { createCategoryRules as rules } from '@/validators/categories'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'

const list = useTemplateRef('list')
const form = reactive(useEntityForm('/api/categories', () => ({
  name: '',
  isActive: true,
  notes: '',
})))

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
    <AppHeader title="الأصناف" type="صنف" @add="form.insert()" />
    <EntityForm
      v-model="form.formOpen"
      :mode="form.mode"
      type="صنف"
      :endpoint="form.endpoint"
      :data="form.data"
      @saved="list?.reload()"
    >
      <v-text-field class="half" v-model="form.data.name" label="اسم الصنف" :rules="rules.name" />
      <v-checkbox class="half" v-model="form.data.isActive" label="فعّال" hide-details />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
    </EntityForm>
    <DeleteEntity
      v-model="form.deleteOpen"
      type="صنف"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم الصنف" :filters="filters" @apply="query = $event" />
    <EntityList
      ref="list" endpoint="/api/categories/GetPaged" :columns="columns" :query="query"
      @edit="form.edit"
      @delete="row => form.confirmDelete(row.id, row.name)"
    />
  </section>
</template>
