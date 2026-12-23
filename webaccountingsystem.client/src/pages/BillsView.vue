<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import POSDialog from '../components/Bills/POSDialog.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useBillForm, type BillDetails } from '@/composables/useBillForm'
import { hasPermission } from '@/services/permissionService'
import api from '@/services/api'
import { toast } from 'vue3-toastify'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column, type Row } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'
import { filterRules } from '@/validators/filters'

const list = useTemplateRef('list')
const { form, openEdit } = useBillForm()
const loadingBill = ref(false)
const billTypes = ['شراء', 'بيع']

async function editBill(row: Row) {
  if (loadingBill.value) return
  loadingBill.value = true
  try {
    const { data } = await api.get<BillDetails>(`/api/bills/${row.id}`)
    openEdit(data, row.id)
  } catch {
    toast.error('تعذّر تحميل تفاصيل الفاتورة وبنودها.')
  } finally {
    loadingBill.value = false
  }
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
          @click="form.insert({ billType: type })"
        >
          إضافة فاتورة {{ type }}
        </v-btn>
      </div>
    </AppHeader>
    <POSDialog
      v-if="hasPermission('إدارة الفواتير')"
      v-model="form.formOpen"
      :mode="form.mode"
      :type="`فاتورة ${form.data.billType}`"
      :endpoint="form.endpoint"
      v-model:data="form.data"
      @inserted="form.reset"
      @saved="list?.reload()" />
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
      :form="form"
      :can-manage="hasPermission('إدارة الفواتير')"
      ref="list" endpoint="/api/bills/GetPaged" :columns="columns" :query="query"
      @edit="editBill"
      @delete="row => form.confirmDelete(row.id, row.billNumber)"
    >
      <template #[`item.billNumber`]="{ item }">
        <RouterLink
          class="text-primary font-weight-bold text-decoration-none"
          :to="{ name: 'bill-details', query: { number: String(item.billNumber) } }"
          :aria-label="`عرض تفاصيل الفاتورة رقم ${item.billNumber}`"
        >{{ item.billNumber }}</RouterLink>
      </template>
      <template #[`item.billType`]="{ value }">
        <v-chip :color="value === 'بيع' ? 'success' : 'primary'" size="small" variant="tonal">
          {{ value }}
        </v-chip>
      </template>
    </EntityList>
  </section>
</template>

<style scoped src="../components/shared/entityDialog.css"></style>
