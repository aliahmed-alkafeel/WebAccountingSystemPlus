<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { useEntityOptions } from '@/composables/useEntityOptions'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Row } from '../components/EntityList.vue'
import { itemRules } from '@/validators/items'
import { filterRules } from '@/validators/filters'

const list = useTemplateRef('list')
const categories = useEntityOptions('/api/categories', 'عرض الأصناف')
const form = reactive(useEntityForm('/api/items', () => ({
  name: '',
  barcode: '',
  categoryGuid: null as string | null,
  price: '' as number | '',
  isActive: true,
  notes: '',
})))

function editItem(row: Row) {
  const category = row.category as { id: string } | null
  const data: Row = { ...row, categoryGuid: category?.id ?? null, price: Number(row.price) }
  delete data.stockQuantity
  form.edit(data)
}

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'minPrice', label: 'الحد الأدنى للسعر', type: 'number', rules: filterRules.minPrice },
  { key: 'maxPrice', label: 'الحد الأعلى للسعر', type: 'number' },
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّالة', falseLabel: 'غير فعّالة' },
]

const columns = [
  { key: 'barcode', title: 'الباركود', width: 17 },
  { key: 'name', title: 'الاسم', width: 22 },
  { key: 'category.name', title: 'الصنف', width: 16 },
  {
    key: 'price',
    title: 'السعر',
    width: 13,
    headerProps: { class: 'price-heading' },
  },
  { key: 'stockQuantity', title: 'المخزون', width: 10, sortable: false },
  { key: 'isActive', title: 'الحالة', width: 12 },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]

function itemRowProps({ item }: { item: Row }) {
  return item.isActive === false ? { class: 'inactive-row' } : {}
}
</script>

<template>
  <section>
    <AppHeader title="المواد" type="منتج" :can-add="hasPermission('إدارة المواد')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة المواد')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="منتج"
      :endpoint="form.endpoint"
      :data="form.data"
      @open="categories.load"
      @saved="list?.reload()"
    >
      <v-text-field
        v-model="form.data.barcode"
        label="الباركود"
        prepend-inner-icon="mdi-barcode-scan"
        dir="ltr"
        autocomplete="off"
        :rules="itemRules.barcode"
        @keydown.enter.prevent
      />
      <v-text-field
        class="half"
        v-model="form.data.name"
        label="اسم المنتج"
        :rules="itemRules.name"
      />
      <v-autocomplete
        class="half"
        v-model="form.data.categoryGuid"
        v-bind="categories.options"
        item-title="name"
        label="الصنف"
        :rules="itemRules.categoryGuid"
      />
      <v-text-field
        class="half"
        v-model.number="form.data.price"
        label="السعر"
        type="number"
        step="0.01"
        :rules="itemRules.price"
      />
      <v-checkbox class="half" v-model="form.data.isActive" label="فعّال" hide-details />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="itemRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة المواد')"
      v-model="form.deleteOpen"
      type="منتج"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم المادة أو الباركود" :filters="filters" @apply="query = $event" />
<EntityList
  :can-manage="hasPermission('إدارة المواد')"
  ref="list"
  class="items-table"
  endpoint="/api/items/GetPaged"
  :columns="columns"
  :query="query"
  :row-props="itemRowProps"
  @edit="editItem"
  @delete="row => form.confirmDelete(row.id, row.name)"
>

  <template #item.barcode="{ value }">
    <bdi dir="ltr">{{ value }}</bdi>
  </template>
  <template #item.isActive="{ value }">
    <v-chip :color="value === true ? 'success' : 'secondary'" size="small">
      {{ value === true ? 'فعّال' : 'غير فعّال' }}
    </v-chip>
  </template>
</EntityList>
  </section>
</template>
