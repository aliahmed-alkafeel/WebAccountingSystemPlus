<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { createCurrencyRules as rules } from '@/validators/currencies'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'

const list = useTemplateRef('list')
const form = reactive(useEntityForm('/api/currencies', () => ({
  currencyName: '',
  currencySymbol: '',
  currencyEqual: 1,
  isMain: false,
  isActive: true,
  notes: '',
})))

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّالة', falseLabel: 'غير فعّالة' },
  { key: 'isMain', label: 'نوع العملة', type: 'boolean', trueLabel: 'رئيسية', falseLabel: 'ثانوية' },
]

const columns: Column[] = [
  { key: 'currencyName', title: 'العملة', width: 23 },
  { key: 'currencySymbol', title: 'الرمز', width: 12 },
  { key: 'currencyEqual', title: 'سعر الصرف', width: 16 },
  {
    key: 'isMain', title: 'نوع العملة', width: 16, sortable: false,
    value: row => row.isMain ? 'أساسية' : 'ثانوية',
  },
  {
    key: 'isActive', title: 'الحالة', width: 14, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader title="العملات" type="عملة" @add="form.insert()" />
    <EntityForm
      v-model="form.formOpen"
      :mode="form.mode"
      type="عملة"
      :endpoint="form.endpoint"
      :data="form.data"
      @saved="list?.reload()"
    >
      <v-text-field class="half" v-model="form.data.currencyName" label="اسم العملة" :rules="rules.currencyName" />
      <v-text-field class="half" v-model="form.data.currencySymbol" label="رمز العملة" :rules="rules.currencySymbol" />
      <v-checkbox
        class="half"
        v-model="form.data.isMain"
        label="عملة رئيسية"
        hide-details
        @update:model-value="main => { if (main) form.data.currencyEqual = 1 }"
      />
      <v-checkbox class="half" v-model="form.data.isActive" label="فعّالة" hide-details />
      <v-text-field
        v-model.number="form.data.currencyEqual"
        label="سعر الصرف"
        type="number"
        step="0.000001"
        :readonly="form.data.isMain"
        :rules="rules.currencyEqual(form.data)"
      />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
    </EntityForm>
    <DeleteEntity
      v-model="form.deleteOpen"
      type="عملة"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم العملة أو رمزها" :filters="filters" @apply="query = $event" />
    <EntityList
      ref="list" endpoint="/api/currencies/GetPaged" :columns="columns" :query="query"
      @edit="form.edit"
      @delete="row => form.confirmDelete(row.id, row.currencyName)"
    />
  </section>
</template>
