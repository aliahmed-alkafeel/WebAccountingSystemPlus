<script setup lang="ts">
import { computed, reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { useDate } from 'vuetify'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column, type Row } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'
import { voucherRules } from '@/validators/vouchers'
import { filterRules } from '@/validators/filters'

const list = useTemplateRef('list')
const accounts = useEntityOptions<{
  id: string
  accountName: string
  isActive: boolean
  isLeaf: boolean
}>('/api/accounts', 'عرض شجرة الحسابات')
const currencies = useEntityOptions<{
  id: string
  currencyEqual: number
  isActive: boolean
}>('/api/currencies', 'عرض العملات')
const dates = useDate()

const leafAccounts = computed(() =>
  accounts.options.items.filter(account => account.isLeaf && account.isActive)
)

const activeCurrencies = computed(() =>
  currencies.options.items.filter(currency => currency.isActive)
)

function newVoucher() {
  return {
    voucherNumber: undefined as string | undefined,
    voucherType: '',
    accountTreeGuid: null as string | null,
    currencyGuid: null as string | null,
    currencyEqualValue: 1,
    amount: '' as number | '',
    date: dates.toISO(new Date()),
    notes: '',
  }
}

const form = reactive(useEntityForm('/api/vouchers', newVoucher))

function editVoucher(row: Row) {
  const account = row.accountTree as { id: string } | null
  const currency = row.currency as { id: string } | null
  form.edit({
    ...row,
    accountTreeGuid: account?.id ?? null,
    currencyGuid: currency?.id ?? null,
    currencyEqualValue: Number(row.currencyEqualValue ?? 1),
    amount: Number(row.amount),
    date: String(row.date).slice(0, 10),
  })
}

const selectedCurrency = computed(() =>
  activeCurrencies.value.find(currency => currency.id === form.data.currencyGuid)
)

function selectCurrency(id: string | null) {
  form.data.currencyGuid = id
  form.data.currencyEqualValue = selectedCurrency.value?.currencyEqual ?? 1
}

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'voucherType', label: 'نوع السند', rules: filterRules.voucherType },
  { key: 'minAmount', label: 'الحد الأدنى للمبلغ', type: 'number', rules: filterRules.minAmount },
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
    <AppHeader title="السندات" type="سند" :can-add="hasPermission('إدارة السندات')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة السندات')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="سند"
      :endpoint="form.endpoint"
      :data="form.data"
      @open="accounts.load(); currencies.load()"
      @inserted="form.reset"
      @saved="list?.reload()"
    >
      <v-select
        class="half"
        v-model="form.data.voucherType"
        :items="['سند قبض', 'سند صرف']"
        label="نوع السند"
        :rules="voucherRules.voucherType"
      />
      <v-text-field
        class="half"
        v-model="form.data.date"
        type="date"
        label="التاريخ"
        :rules="voucherRules.date"
      />
      <v-autocomplete
        class="half"
        v-model="form.data.accountTreeGuid"
        v-bind="accounts.options"
        :items="leafAccounts"
        item-title="accountName"
        label="الحساب"
        :rules="voucherRules.accountTreeGuid"
      />
      <v-text-field
        class="half"
        v-model.number="form.data.amount"
        type="number"
        label="المبلغ"
        :rules="voucherRules.amount"
      />
      <v-autocomplete
        class="half"
        :model-value="selectedCurrency?.id ?? null"
        v-bind="currencies.options"
        :items="activeCurrencies"
        item-title="currencyName"
        label="العملة"
        :rules="voucherRules.currencyGuid"
        @update:model-value="selectCurrency"
      />
      <v-text-field
        class="half"
        v-model.number="form.data.currencyEqualValue"
        type="number"
        step="0.000001"
        label="سعر الصرف"
        :rules="voucherRules.currencyEqualValue"
      />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="voucherRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة السندات')"
      v-model="form.deleteOpen"
      type="سند"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="رقم السند أو اسم الحساب" :filters="filters" @apply="query = $event" />
    <EntityList
      :form="form"
      :can-manage="hasPermission('إدارة السندات')"
      ref="list" endpoint="/api/vouchers/GetPaged" :columns="columns" :query="query"
      @edit="editVoucher"
      @delete="row => form.confirmDelete(row.id, row.voucherNumber)"
    >
      <template #[`item.voucherType`]="{ value }">
        <v-chip :color="value === 'سند قبض' ? 'success' : 'error'" size="small" variant="tonal">
          {{ value }}
        </v-chip>
      </template>
    </EntityList>
  </section>
</template>
