<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { createCurrencyRules as rules } from '@/validators/currencies'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'

const list = useTemplateRef('list')
const currency = ref({
  currencyName: '',
  currencySymbol: '',
  currencyEqual: 1,
  isMain: false,
  isActive: true,
  notes: '',
})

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
    <AppHeader title="العملات">
      <InsertEntity
        type="عملة"
        endpoint="/api/currencies"
        :data="currency"
        @saved="list?.reload()"
      >
        <v-text-field v-model="currency.currencyName" label="اسم العملة" :rules="rules.currencyName" />
        <v-text-field v-model="currency.currencySymbol" label="رمز العملة" :rules="rules.currencySymbol" />
        <v-checkbox
          v-model="currency.isMain"
          label="عملة رئيسية"
          hide-details
          @update:model-value="main => { if (main) currency.currencyEqual = 1 }"
        />
        <v-text-field
          v-model.number="currency.currencyEqual"
          label="سعر الصرف"
          type="number"
          step="0.000001"
          :readonly="currency.isMain"
          :rules="rules.currencyEqual(currency)"
        />
        <v-checkbox v-model="currency.isActive" label="فعّالة" hide-details />
        <v-textarea v-model="currency.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="اسم العملة أو رمزها" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/currencies/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
