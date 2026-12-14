<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { useDate } from 'vuetify'
import { createVoucherRules as rules } from '@/validators/vouchers'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'

const list = useTemplateRef('list')
const accounts = useEntityOptions('/api/accounts')
const currencies = useEntityOptions<{ id: string; currencyEqual: number }>('/api/currencies')
const voucher = ref({
  voucherType: '',
  accountTreeGuid: null as string | null,
  currencyGuid: null as string | null,
  currencyEqualValue: 1,
  amount: '',
  date: useDate().toISO(new Date()),
  notes: '',
})

function selectCurrency(id: string | null) {
  voucher.value.currencyEqualValue = currencies.options.items.find(c => c.id === id)?.currencyEqual ?? 1
}

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'voucherType', label: 'نوع السند' },
  { key: 'minAmount', label: 'الحد الأدنى للمبلغ', type: 'number' },
  { key: 'fromDate', label: 'من تاريخ', type: 'date' },
  { key: 'toDate', label: 'إلى تاريخ', type: 'date' },
]

const columns: Column[] = [
  { key: 'voucherNumber', title: 'رقم السند', width: 12 },
  { key: 'voucherType', title: 'النوع', width: 10 },
  { key: 'accountTree.accountName', title: 'الحساب', width: 18, sortable: false },
  { key: 'date', title: 'التاريخ', width: 12, value: row => formatDate(row.date) },
  { key: 'amount', title: 'المبلغ', width: 12 },
  { key: 'currency.currencySymbol', title: 'العملة', width: 10 },
  { key: 'currencyEqualValue', title: 'سعر الصرف', width: 12, sortable: false },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader title="السندات">
      <InsertEntity
        type="سند"
        endpoint="/api/vouchers"
        :data="voucher"
        @open="accounts.load(); currencies.load()"
        @saved="list?.reload()"
      >
        <v-select
          v-model="voucher.voucherType"
          :items="['سند قبض', 'سند صرف']"
          label="نوع السند"
          :rules="rules.voucherType"
        />
        <v-autocomplete
          v-model="voucher.accountTreeGuid"
          v-bind="accounts.options"
          item-title="accountName"
          label="الحساب"
          :rules="rules.accountTreeGuid"
        />
        <v-autocomplete
          v-model="voucher.currencyGuid"
          v-bind="currencies.options"
          item-title="currencyName"
          label="العملة"
          :rules="rules.currencyGuid"
          @update:model-value="selectCurrency"
        />
        <v-text-field
          v-model.number="voucher.currencyEqualValue"
          type="number"
          step="0.000001"
          label="سعر الصرف"
          :rules="rules.currencyEqualValue"
        />
        <v-text-field v-model.number="voucher.amount" type="number" label="المبلغ" :rules="rules.amount" />
        <v-text-field v-model="voucher.date" type="date" label="التاريخ" :rules="rules.date" />
        <v-textarea v-model="voucher.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="رقم السند أو اسم الحساب" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/vouchers/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
