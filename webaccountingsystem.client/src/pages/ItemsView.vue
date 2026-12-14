<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { createItemRules as rules } from '@/validators/items'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Row } from '../components/EntityList.vue'

const list = useTemplateRef('list')
const categories = useEntityOptions('/api/categories')
const item = ref({ name: '', categoryGuid: null as string | null, price: '', isActive: true, notes: '' })

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'minPrice', label: 'الحد الأدنى للسعر', type: 'number' },
  { key: 'maxPrice', label: 'الحد الأعلى للسعر', type: 'number' },
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّالة', falseLabel: 'غير فعّالة' },
]

const columns = [
  { key: 'code', title: 'رمز المادة', width: 13, sortable: false },
  { key: 'name', title: 'الاسم', width: 22 },
  { key: 'category.name', title: 'الصنف', width: 16 },
  {
    key: 'price',
    title: 'السعر',
    width: 13,
    headerProps: { class: 'price-heading' },
  },
  { key: 'isActive', title: 'الحالة', width: 12 },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]

function itemRowProps({ item }: { item: Row }) {
  return item.isActive === false ? { class: 'inactive-row' } : {}
}
</script>

<template>
  <section>
    <AppHeader title="المواد">
      <InsertEntity
        type="منتج"
        endpoint="/api/items"
        :data="item"
        @open="categories.load"
        @saved="list?.reload()"
      >
        <v-text-field v-model="item.name" label="اسم المنتج" :rules="rules.name" />
        <v-autocomplete
          v-model="item.categoryGuid"
          v-bind="categories.options"
          item-title="name"
          label="الصنف"
          :rules="rules.categoryGuid"
        />
        <v-text-field v-model.number="item.price" label="السعر" type="number" step="0.01" :rules="rules.price" />
        <v-checkbox v-model="item.isActive" label="فعّال" hide-details />
        <v-textarea v-model="item.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="اسم المادة" :filters="filters" @apply="query = $event" />
<EntityList
  ref="list"
  class="items-table"
  endpoint="/api/items/GetPaged"
  :columns="columns"
  :query="query"
  :row-props="itemRowProps"
>

  <template #item.isActive="{ value }">
    <v-chip :color="value === true ? 'success' : 'secondary'" size="small">
      {{ value === true ? 'فعّال' : 'غير فعّال' }}
    </v-chip>
  </template>
</EntityList>
  </section>
</template>
<style scoped>
.items-table :deep(tbody tr > td) {
  padding-block: 12px;
}

.items-table :deep(tbody tr:hover > td) {
  background-color: rgb(var(--v-theme-surface-tint));
}

  .items-table :deep(tbody tr.inactive-row > td) {
    background-color: rgb(var(--v-theme-surface-muted));
    color: rgb(var(--v-theme-secondary));
  }
</style>
