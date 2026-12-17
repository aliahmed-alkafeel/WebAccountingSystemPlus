<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { useEntityOptions } from '@/composables/useEntityOptions'
import api from '@/services/api'
import { toast } from 'vue3-toastify'
import { useDate } from 'vuetify'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column, type Row } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'
import { billRules, billItemRules } from '@/validators/bills'
import { filterRules } from '@/validators/filters'

const list = useTemplateRef('list')
const accounts = useEntityOptions('/api/accounts', 'عرض شجرة الحسابات')
const currencies = useEntityOptions<{ id: string; currencyEqual: number }>('/api/currencies', 'عرض العملات')
const items = useEntityOptions<{
  id: string
  name: string
  barcode: string
  price: number
  isActive: boolean
}>('/api/items', 'عرض الأصناف')
const barcode = ref('')
const dates = useDate()

type BillLine = { id?: string; itemGuid: string | null; qty: number; price: number; notes: string }

function newLine(): BillLine {
  return { itemGuid: null, qty: 1, price: 0, notes: '' }
}

function newBill() {
  return {
    billNumber: undefined as number | undefined,
    billType: '',
    accountTreeGuid: null as string | null,
    currencyGuid: null as string | null,
    currencyEqualValue: 1,
    date: dates.toISO(new Date()),
    billItems: [newLine()],
    notes: '',
  }
}

const form = reactive(useEntityForm('/api/bills', newBill))
const loadingBill = ref(false)
const billTypes = ['شراء', 'بيع']

async function editBill(row: Row) {
  if (loadingBill.value) return
  loadingBill.value = true
  try {
    const { data } = await api.get<Row & { billItems: BillLine[] }>(`/api/bills/${row.id}`)
    if (data?.id !== row.id || !Array.isArray(data.billItems) ||
        data.billItems.some(line => !line.id || !line.itemGuid)) {
      toast.error('بيانات الفاتورة غير مكتملة. تعذّر فتح التعديل.')
      return
    }
    if (form.formOpen || form.deleteOpen) return

    form.edit({
      ...data,
      date: String(data.date).slice(0, 10),
      currencyEqualValue: Number(data.currencyEqualValue ?? 1),
      billItems: data.billItems.map(({ id, itemGuid, qty, price, notes }) =>
        ({ id, itemGuid, qty, price, notes: notes ?? '' })
      ),
    })
  } catch {
    toast.error('تعذّر تحميل تفاصيل الفاتورة وبنودها.')
  } finally {
    loadingBill.value = false
  }
}

function selectCurrency(id: string | null) {
  form.data.currencyEqualValue = currencies.options.items.find(c => c.id === id)?.currencyEqual ?? 1
}

function selectItem(line: BillLine, id: string | null) {
  line.price = items.options.items.find(item => item.id === id)?.price ?? 0
}

function scanBarcode() {
  const code = barcode.value.trim()
  if (!code) return
  barcode.value = ''

  const item = items.options.items.find(item => item.barcode === code)
  if (!item || !item.isActive) {
    toast.error(item ? 'المادة غير فعّالة.' : 'لا توجد مادة بهذا الباركود.')
    return
  }

  const lines = form.data.billItems
  const existing = lines.find(line => line.itemGuid === item.id)
  if (existing) {
    existing.qty++
    return
  }

  let line = lines.find(line => !line.itemGuid)
  if (!line) {
    line = newLine()
    lines.push(line)
  }
  line.itemGuid = item.id
  line.price = item.price
}

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'billType', label: 'نوع الفاتورة', rules: filterRules.billType },
  { key: 'fromDate', label: 'من تاريخ', type: 'date' },
  { key: 'toDate', label: 'إلى تاريخ', type: 'date' },
]

const columns: Column[] = [
  { key: 'billNumber', title: 'رقم الفاتورة', width: 12 },
  { key: 'billType', title: 'النوع', width: 9 },
  { key: 'accountTree.accountName', title: 'الحساب', width: 18 },
  { key: 'date', title: 'التاريخ', width: 12, value: row => formatDate(row.date) },
  { key: 'totalAmount', title: 'الإجمالي', width: 12, sortable: false },
  { key: 'currency.currencySymbol', title: 'العملة', width: 10, sortable: false },
  { key: 'currencyEqualValue', title: 'سعر الصرف', width: 12, sortable: false },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader title="الفواتير">
      <div v-if="hasPermission('إدارة الفواتير')" class="d-flex flex-wrap ga-2">
        <v-btn
          v-for="type in billTypes"
          :key="type"
          class="insert-button"
          color="primary"
          variant="flat"
          prepend-icon="mdi-plus"
          @click="form.insert(); form.data.billType = type"
        >
          إضافة فاتورة {{ type }}
        </v-btn>
      </div>
    </AppHeader>
    <EntityForm
      v-if="hasPermission('إدارة الفواتير')"
      v-model="form.formOpen"
      :mode="form.mode"
      :type="`فاتورة ${form.data.billType}`"
      :endpoint="form.endpoint"
      :data="form.data"
      @open="barcode = ''; accounts.load(); currencies.load(); items.load()"
      @saved="list?.reload()"
    >
      <v-select
        v-if="form.mode === 'edit'"
        class="half"
        v-model="form.data.billType"
        :items="billTypes"
        label="نوع الفاتورة"
        :rules="billRules.billType"
      />
      <v-text-field
        :class="{ half: form.mode === 'edit' }"
        v-model="form.data.date"
        type="date"
        label="التاريخ"
        :rules="billRules.date"
      />
      <v-autocomplete
        v-model="form.data.accountTreeGuid"
        v-bind="accounts.options"
        item-title="accountName"
        label="الحساب"
        :rules="billRules.accountTreeGuid"
      />
      <v-autocomplete
        class="half"
        v-model="form.data.currencyGuid"
        v-bind="currencies.options"
        item-title="currencyName"
        label="العملة"
        :rules="billRules.currencyGuid"
        @update:model-value="selectCurrency"
      />
      <v-text-field
        class="half"
        :model-value="form.data.currencyEqualValue"
        label="سعر الصرف"
        readonly
        :rules="billRules.currencyEqualValue"
      />
      <v-text-field
        v-model="barcode"
        label="باركود المادة"
        placeholder="امسح الباركود أو اضغط Enter"
        prepend-inner-icon="mdi-barcode-scan"
        dir="ltr"
        autocomplete="off"
        :disabled="items.options.loading || !!items.options.errorMessages"
        @keydown.enter.prevent="scanBarcode"
      >
        <template #append-inner>
          <v-btn type="button" variant="text" color="primary" size="small" @click="scanBarcode">إضافة</v-btn>
        </template>
      </v-text-field>
      <template v-for="(line, index) in form.data.billItems" :key="index">
        <div class="d-flex align-center justify-space-between">
          <span>البند {{ index + 1 }}</span>
          <v-btn
            v-if="form.data.billItems.length > 1"
            type="button"
            variant="text"
            color="error"
            @click="form.data.billItems.splice(index, 1)"
          >حذف البند</v-btn>
        </div>
        <v-autocomplete
          v-model="line.itemGuid"
          v-bind="items.options"
          :item-title="item => `${item.name} — ${item.barcode}`"
          label="المنتج"
          :rules="billItemRules.itemGuid"
          @update:model-value="selectItem(line, $event)"
        />
        <v-text-field
          class="half"
          v-model.number="line.qty"
          type="number"
          label="الكمية"
          :rules="billItemRules.qty"
        />
        <v-text-field
          class="half"
          v-model.number="line.price"
          type="number"
          step="0.01"
          label="السعر"
          :rules="billItemRules.price"
        />
        <v-text-field v-model="line.notes" label="ملاحظات البند" :rules="billItemRules.notes" />
      </template>
      <v-btn type="button" color="primary" variant="text" @click="form.data.billItems.push(newLine())">
        إضافة بند
      </v-btn>
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="billRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة الفواتير')"
      v-model="form.deleteOpen"
      type="فاتورة"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="رقم الفاتورة أو اسم الحساب" :filters="filters" @apply="query = $event" />
    <EntityList
      :can-manage="hasPermission('إدارة الفواتير')"
      ref="list" endpoint="/api/bills/GetPaged" :columns="columns" :query="query"
      @edit="editBill"
      @delete="row => form.confirmDelete(row.id, row.billNumber)"
    />
  </section>
</template>

<style scoped src="../components/shared/entityDialog.css"></style>
