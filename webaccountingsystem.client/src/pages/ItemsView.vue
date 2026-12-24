<script setup lang="ts">
import { computed, reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { activeOptions, useEntityOptions } from '@/composables/useEntityOptions'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Row } from '../components/shared/EntityList.vue'
import { formatStatus } from '../components/shared/entityListFormat'
import { itemRules } from '@/validators/items'
import { filterRules } from '@/validators/filters'

const list = useTemplateRef('list')
const categories = useEntityOptions<{ id: string; name: string; isActive: boolean }>('/api/categories', 'عرض الأصناف')
const form = reactive(useEntityForm('/api/items', () => ({
  name: '',
  barcode: '',
  categoryGuid: null as string | null,
  price: '' as number | '',
  isActive: true,
  notes: '',
})))

const originalCategoryId = ref<string | null>(null)
const categoryOptions = computed(() =>
  activeOptions(categories.options.items, form.mode === 'edit' ? originalCategoryId.value : null)
)

const selectedCategory = computed(() =>
  categoryOptions.value.find(category => category.id === form.data.categoryGuid)
)

function selectCategory(id: string | null) {
  form.data.categoryGuid = id
  if (selectedCategory.value?.isActive === false) form.data.isActive = false
}

function editItem(row: Row) {
  const category = row.category as { id: string } | null
  originalCategoryId.value = category?.id ?? null
  const data: Row = { ...row, categoryGuid: originalCategoryId.value, price: Number(row.price) }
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
  { key: 'name', title: 'اسم المادة', width: 22 },
  { key: 'category.name', title: 'الصنف', width: 16 },
  {
    key: 'price',
    title: 'السعر',
    width: 13,
    headerProps: { class: 'price-heading' },
  },
  { key: 'stockQuantity', title: 'المخزون', width: 10, sortable: false },
  { key: 'isActive', title: 'الحالة', width: 12, value: (row: Row) => formatStatus(row.isActive, 'فعّالة') },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader type="مادة" :can-add="hasPermission('إدارة المواد')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة المواد')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="مادة"
      :endpoint="form.endpoint"
      :data="form.data"
      @open="categories.load"
      @inserted="form.reset"
      @saved="originalCategoryId = form.data.categoryGuid; list?.reload()"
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
        label="اسم المادة"
        :rules="itemRules.name"
      />
      <v-autocomplete
        class="half"
        :model-value="selectedCategory?.id ?? null"
        v-bind="categories.options"
        :items="categoryOptions"
        item-title="name"
        label="الصنف"
        :rules="itemRules.categoryGuid"
        @update:model-value="selectCategory"
      />
      <v-text-field
        class="half"
        v-model.number="form.data.price"
        label="السعر"
        type="number"
        step="0.01"
        :rules="itemRules.price"
      />
      <v-checkbox
        class="half"
        v-model="form.data.isActive"
        :disabled="(selectedCategory?.isActive === false && !form.data.isActive) || undefined"
        label="فعّالة"
        hide-details
      />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="itemRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة المواد')"
      v-model="form.deleteOpen"
      type="مادة"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم المادة أو الباركود" :filters="filters" @apply="query = $event" />
<EntityList
  :form="form"
  :can-manage="hasPermission('إدارة المواد')"
  ref="list"
  class="items-table"
  endpoint="/api/items/GetPaged"
  :columns="columns"
  :query="query"
  @edit="editItem"
  @delete="row => form.confirmDelete(row.id, row.name)"
>

  <template #[`item.barcode`]="{ value }">
    <bdi dir="ltr">{{ value }}</bdi>
  </template>
</EntityList>
  </section>
</template>
