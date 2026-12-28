<script setup lang="ts">
import { computed, reactive, ref, useTemplateRef } from 'vue'
import PageActions from '../components/shared/PageActions.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { activeOptions, useEntityOptions } from '@/composables/useEntityOptions'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Column, type Row } from '../components/shared/EntityList.vue'
import { toLocalDateTimeInput } from '../components/shared/dateTime'
import { formatDate } from '../components/shared/entityListFormat'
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
  isMain: boolean
  isActive: boolean
}>('/api/currencies', 'عرض العملات')

const originalAccountId = ref<string | null>(null)
const originalCurrencyId = ref<string | null>(null)

function rememberSelection() {
  originalAccountId.value = form.mode === 'edit' ? form.data.accountTreeGuid : null
  originalCurrencyId.value = form.mode === 'edit' ? form.data.currencyGuid : null
}

const leafAccounts = computed(() =>
  activeOptions(accounts.options.items, originalAccountId.value).filter(account => account.isLeaf)
)

const currencyOptions = computed(() =>
  activeOptions(currencies.options.items, originalCurrencyId.value)
)

function newVoucher() {
  return {
    voucherNumber: undefined as string | undefined,
    voucherType: '',
    accountTreeGuid: null as string | null,
    currencyGuid: null as string | null,
    currencyEqualValue: 1,
    amount: '' as number | '',
    date: toLocalDateTimeInput(new Date()),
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
    date: String(row.date).slice(0, 16),
  })
}

const selectedCurrency = computed(() =>
  currencyOptions.value.find(currency => currency.id === form.data.currencyGuid)
)

function selectCurrency(id: string | null) {
  form.data.currencyGuid = id
  const currency = selectedCurrency.value
  form.data.currencyEqualValue = currency?.isMain ? 1 : currency?.currencyEqual ?? 1
}

function selectDefaultCurrency() {
  if (form.mode !== 'insert' || form.data.currencyGuid) return

  const main = currencyOptions.value.find(currency => currency.isMain)
  if (main) selectCurrency(main.id)
}

async function loadOptions() {
  const voucher = form.data
  rememberSelection()
  await Promise.all([accounts.load(), currencies.load()])

  if (!form.formOpen || form.data !== voucher) return

  if (selectedCurrency.value?.isMain) voucher.currencyEqualValue = 1
  selectDefaultCurrency()
}

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'voucherType', label: 'نوع السند', rules: filterRules.voucherType },
  { key: 'minAmount', label: 'الحد الأدنى للمبلغ', type: 'number', rules: filterRules.minAmount },
  { key: 'fromDate', label: 'من تاريخ', type: 'date' },
  { key: 'toDate', label: 'إلى تاريخ', type: 'date' },
]

const columns: Column[] = [
  { key: 'voucherNumber', title: 'رقم السند', width: 11 },
  { key: 'voucherType', title: 'النوع', width: 9 },
  { key: 'accountTree.accountName', title: 'الحساب', width: 13 },
  { key: 'date', title: 'التاريخ', width: 15, value: row => formatDate(row.date) },
  { key: 'amount', title: 'المبلغ', width: 12 },
  { key: 'currency.currencySymbol', title: 'العملة', width: 8 },
  { key: 'currencyEqualValue', title: 'سعر الصرف', width: 10 },
  { key: 'createdUserName', title: 'أُنشئ بواسطة', width: 11, value: row => String(row.createdUserName ?? '—') },
  { key: 'notes', title: 'الملاحظات', width: 10 },
]
</script>

<template>
  <section>
    <PageActions type="سند" :can-add="hasPermission('إدارة السندات')" @add="form.insert()" />
    <EntityForm v-if="hasPermission('إدارة السندات')"
                v-model="form.formOpen"
                :mode="form.mode"
                type="سند"
                :endpoint="form.endpoint"
                :data="form.data"
                @open="loadOptions"
                @inserted="form.reset(); selectDefaultCurrency()"
                @saved="rememberSelection(); list?.reload()">
      <v-select v-model="form.data.voucherType"
                :items="['سند قبض', 'سند صرف']"
                label="نوع السند"
                :rules="voucherRules.voucherType" />

      <v-autocomplete v-model="form.data.accountTreeGuid"
                      v-bind="accounts.options"
                      :items="leafAccounts"
                      item-title="accountName"
                      label="الحساب"
                      :rules="voucherRules.accountTreeGuid" />
      <v-autocomplete :model-value="selectedCurrency?.id ?? null"
                      v-bind="currencies.options"
                      :items="currencyOptions"
                      item-title="currencyName"
                      label="العملة"
                      :rules="voucherRules.currencyGuid"
                      @update:model-value="selectCurrency" />
      <v-text-field class="half"
                    v-model.number="form.data.amount"
                    type="number"
                    label="المبلغ"
                    :rules="voucherRules.amount" />
      <v-text-field class="half"
                    v-model.number="form.data.currencyEqualValue"
                    type="number"
                    step="0.000001"
                    label="سعر الصرف"
                    :disabled="selectedCurrency?.isMain || undefined"
                    :rules="voucherRules.currencyEqualValue" />
      <v-text-field v-model="form.data.date"
                    type="datetime-local"
                    label="التاريخ والوقت"
                    :rules="voucherRules.date" />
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
