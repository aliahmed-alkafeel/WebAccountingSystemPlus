<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Column } from '../components/shared/EntityList.vue'
import { formatStatus } from '../components/shared/entityListFormat'
import { categoryRules } from '@/validators/categories'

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
    <AppHeader type="صنف" :can-add="hasPermission('إدارة الأصناف')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة الأصناف')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="صنف"
      :endpoint="form.endpoint"
      :data="form.data"
      @inserted="form.reset"
      @saved="list?.reload()">

      <v-text-field
        class="half"
        v-model="form.data.name"
        label="اسم الصنف"
        :rules="categoryRules.name"/>

      <v-checkbox class="half" v-model="form.data.isActive" label="فعّال" hide-details />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="categoryRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة الأصناف')"
      v-model="form.deleteOpen"
      type="صنف"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"/>

    <EntityFilters search-label="اسم الصنف" :filters="filters" @apply="query = $event" />
    <EntityList
      :form="form"
      :can-manage="hasPermission('إدارة الأصناف')"
      ref="list" endpoint="/api/categories/GetPaged" :columns="columns" :query="query"
      @edit="form.edit"
      @delete="row => form.confirmDelete(row.id, row.name)" />
  </section>
</template>
