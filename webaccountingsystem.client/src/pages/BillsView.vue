<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { useDate } from 'vuetify'
import { createBillRules as rules } from '@/validators/bills'
import { billItemRules } from '@/validators/billItems'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'

const list = useTemplateRef('list')
const accounts = useEntityOptions('/api/accounts')
const currencies = useEntityOptions<{ id: string; currencyEqual: number }>('/api/currencies')
const items = useEntityOptions<{ id: string; price: number }>('/api/items')
const newLine = () => ({ itemGuid: null as string | null, qty: 1, price: 0, notes: '' })
const bill = ref({
  billType: '',
  accountTreeGuid: null as string | null,
  currencyGuid: null as string | null,
  currencyEqualValue: 1,
  date: useDate().toISO(new Date()),
  billItems: [newLine()],
  notes: '',
})

function selectCurrency(id: string | null) {
  bill.value.currencyEqualValue = currencies.options.items.find(c => c.id === id)?.currencyEqual ?? 1
}

function selectItem(line: ReturnType<typeof newLine>, id: string | null) {
  line.price = items.options.items.find(item => item.id === id)?.price ?? 0
}

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'billType', label: 'نوع الفاتورة' },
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
      <InsertEntity
        type="فاتورة"
        endpoint="/api/bills"
        :data="bill"
        @open="accounts.load(); currencies.load(); items.load()"
        @saved="list?.reload()"
      >
        <v-select v-model="bill.billType" :items="['شراء', 'بيع']" label="نوع الفاتورة" :rules="rules.billType" />
        <v-autocomplete
          v-model="bill.accountTreeGuid"
          v-bind="accounts.options"
          item-title="accountName"
          label="الحساب"
          :rules="rules.accountTreeGuid"
        />
        <v-autocomplete
          v-model="bill.currencyGuid"
          v-bind="currencies.options"
          item-title="currencyName"
          label="العملة"
          :rules="rules.currencyGuid"
          @update:model-value="selectCurrency"
        />
        <v-text-field :model-value="bill.currencyEqualValue" label="سعر الصرف" readonly />
        <v-text-field v-model="bill.date" type="date" label="التاريخ" :rules="rules.date" />
        <div v-for="(line, index) in bill.billItems" :key="index">
          <div class="d-flex align-center justify-space-between mb-2">
            <span>البند {{ index + 1 }}</span>
            <v-btn
              v-if="bill.billItems.length > 1"
              type="button"
              variant="text"
              color="error"
              @click="bill.billItems.splice(index, 1)"
            >حذف البند</v-btn>
          </div>
          <v-autocomplete
            v-model="line.itemGuid"
            v-bind="items.options"
            item-title="name"
            label="المنتج"
            :rules="billItemRules.itemGuid"
            @update:model-value="selectItem(line, $event)"
          />
          <div class="d-flex ga-2">
            <v-text-field v-model.number="line.qty" type="number" label="الكمية" :rules="billItemRules.qty" />
            <v-text-field v-model.number="line.price" type="number" step="0.01" label="السعر" :rules="billItemRules.price" />
          </div>
          <v-text-field v-model="line.notes" label="ملاحظات البند" :rules="billItemRules.notes" />
        </div>
        <v-btn type="button" color="primary" variant="text" class="mb-3" @click="bill.billItems.push(newLine())">
          إضافة بند
        </v-btn>
        <v-textarea v-model="bill.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="رقم الفاتورة أو اسم الحساب" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/bills/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
