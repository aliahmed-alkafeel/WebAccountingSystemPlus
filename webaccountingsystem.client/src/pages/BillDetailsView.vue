<script setup lang="ts">
import { onUnmounted, ref, shallowRef, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { isAxiosError } from 'axios'
import PageActions from '@/components/shared/PageActions.vue'
import POSDialog from '@/components/Bills/POSDialog.vue'
import { formatDate } from '@/components/shared/entityListFormat'
import { useBillForm, type BillDetails } from '@/composables/useBillForm'
import { hasPermission } from '@/services/permissionService'
import api from '@/services/api'

const route = useRoute()
const router = useRouter()
const { form, openEdit } = useBillForm()
const bill = shallowRef<BillDetails>()
const search = ref('')
const loading = ref(false)
const error = ref('')
const money = new Intl.NumberFormat('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
let request: AbortController | undefined
let searchTimer: number | undefined

type Target = 'latest' | 'previous' | 'next' | 'reload' | number

async function load(target: Target) {
  window.clearTimeout(searchTimer)
  request?.abort()
  const controller = new AbortController()
  request = controller
  loading.value = true
  error.value = ''
  try {
    const path = typeof target === 'number' ? `number/${target}`
      : target === 'reload' ? form.id : 'browse'
    const params = target === 'next' || target === 'previous'
      ? { currentId: bill.value?.id, next: target === 'next' }
      : undefined
    const { data, status } = await api.get<BillDetails>(`/api/bills/${path}`, {
      params, signal: controller.signal,
    })
    if (controller.signal.aborted) return
    if (status === 204) {
      bill.value = undefined
      search.value = ''
      return
    }
    if (!data?.id || !Array.isArray(data.billItems)) throw new Error('Invalid bill')
    bill.value = data
    search.value = String(data.billNumber)
    if ((target !== 'latest' || route.query.number != null) && route.query.number !== String(data.billNumber)) {
      await router.replace({ name: 'bill-details', query: { number: String(data.billNumber) } })
    }
  } catch (cause) {
    if (controller.signal.aborted) return
    if (target === 'reload') bill.value = undefined
    if (isAxiosError(cause) && cause.response?.status === 404) {
      error.value = typeof target === 'number' || target === 'reload'
        ? 'لم يتم العثور على الفاتورة المطلوبة.'
        : 'خدمة تصفّح الفواتير غير متاحة. تأكّد من تشغيل النسخة المحدّثة من الخادم.'
    } else {
      error.value = 'تعذّر تحميل تفاصيل الفاتورة. حاول مرة أخرى.'
    }
  } finally {
    if (!controller.signal.aborted) loading.value = false
  }
}

function updateNumber(value: string) {
  window.clearTimeout(searchTimer)
  search.value = value
  error.value = ''
  if (value.trim() && value.trim() !== String(bill.value?.billNumber)) {
    searchTimer = window.setTimeout(() => findBill(value), 2000)
  }
}

function findBill(value: string) {
  window.clearTimeout(searchTimer)
  const digits = value.trim().replace(/[٠-٩]/g, digit => String('٠١٢٣٤٥٦٧٨٩'.indexOf(digit)))
  if (!/^\d+$/.test(digits) || Number(digits) < 1 || Number(digits) > 2147483647) {
    error.value = 'أدخل رقم فاتورة صحيحًا.'
    return
  }
  void load(Number(digits))
}

function selectNumber(event: FocusEvent) {
  if (event.target instanceof HTMLInputElement) event.target.select()
}

function restoreEmptyNumber() {
  if (!search.value.trim() && bill.value) updateNumber(String(bill.value.billNumber))
}

function editBill() {
  if (!bill.value) return
  updateNumber(String(bill.value.billNumber))
  openEdit(bill.value)
}

watch(() => route.query.number, number => {
  if (route.name !== 'bill-details') return
  if (number == null) void load('latest')
  else if (String(number) !== String(bill.value?.billNumber)) findBill(String(number))
}, { immediate: true })

function saved() {
  form.formOpen = false
  void load('reload')
}

onUnmounted(() => {
  window.clearTimeout(searchTimer)
  request?.abort()
})
</script>

<template>
  <section class="bill-page">
    <PageActions>
      <v-btn
        v-if="bill && hasPermission('إدارة الفواتير')"
        class="navbar-action"
        color="primary"
        variant="flat"
        aria-label="تعديل الفاتورة"
        title="تعديل الفاتورة"
        :disabled="loading"
        @click="editBill"
      >
        <v-icon icon="mdi-pencil-outline" size="20" />
        <span class="navbar-action-label">تعديل الفاتورة</span>
      </v-btn>
    </PageActions>

    <POSDialog
      v-if="hasPermission('إدارة الفواتير')"
      v-model="form.formOpen"
      mode="edit"
      :type="`فاتورة ${form.data.billType} رقم ${form.data.billNumber}`"
      :endpoint="form.endpoint"
      v-model:data="form.data"
      @saved="saved"
    />

    <v-card class="bill-details" variant="outlined" :aria-busy="loading">
      <v-progress-linear v-if="loading" color="primary" indeterminate absolute />
      <div class="bill-toolbar">
        <div class="d-flex align-center ga-3" aria-live="polite">
          <v-avatar color="primary" variant="tonal" rounded="lg" size="44">
            <v-icon icon="mdi-receipt-text-outline" size="26" />
          </v-avatar>
          <template v-if="bill">
            <h2>فاتورة رقم <bdi>{{ bill.billNumber }}</bdi></h2>
            <v-chip
              :color="bill.billType === 'بيع' ? 'success' : 'primary'"
              size="large"
              class="font-weight-bold"
            >
              {{ bill.billType }}
            </v-chip>
          </template>
          <h2 v-else>تصفّح الفواتير</h2>
        </div>
        <form class="bill-navigation" @submit.prevent="findBill(search)">
          <v-btn
            type="button"
            variant="text"
            color="primary"
            aria-label="السابقة"
            prepend-icon="mdi-chevron-right"
            :disabled="loading || !bill"
            @click="load('previous')"
          >السابقة</v-btn>
          <v-text-field
            :model-value="search"
            label="رقم الفاتورة"
            inputmode="numeric"
            density="compact"
            variant="outlined"
            hide-details
            color="primary"
            :disabled="loading"
            @update:model-value="updateNumber"
            @focus="selectNumber"
            @blur="restoreEmptyNumber"
          >
            <template #append-inner>
              <v-btn
                type="submit"
                icon="mdi-magnify"
                aria-label="بحث برقم الفاتورة"
                color="primary"
                variant="text"
                size="small"
                :disabled="loading"
                @click.stop
              />
            </template>
          </v-text-field>
          <v-btn
            type="button"
            variant="text"
            color="primary"
            aria-label="التالية"
            append-icon="mdi-chevron-left"
            :disabled="loading || !bill"
            @click="load('next')"
          >التالية</v-btn>
        </form>
      </div>
      <v-divider />
      <v-alert v-if="error" class="ma-4" type="error" variant="tonal" role="alert">
        {{ error }}
        <template v-if="!bill" #append>
          <v-btn variant="text" :disabled="loading" @click="load('latest')">آخر فاتورة</v-btn>
        </template>
      </v-alert>
      <template v-if="bill">
        <dl class="bill-info">
          <div class="bill-account">
            <dt>الحساب المحاسبي</dt>
            <dd>{{ bill.accountTree.accountName }}</dd>
          </div>
          <div>
            <dt>التاريخ</dt>
            <dd><bdi>{{ formatDate(bill.date) }}</bdi></dd>
          </div>
          <div>
            <dt>أُنشئت بواسطة</dt>
            <dd><bdi>{{ bill.createdUserName || '—' }}</bdi></dd>
          </div>
          <div>
            <dt>العملة</dt>
            <dd>{{ bill.currency.currencyName }} <bdi>{{ bill.currency.currencySymbol }}</bdi></dd>
          </div>
          <div>
            <dt>سعر الصرف</dt>
            <dd><bdi>{{ bill.currencyEqualValue.toFixed(6) }}</bdi></dd>
          </div>
          <div class="bill-notes">
            <dt>الملاحظات</dt>
            <dd>{{ bill.notes?.trim() || 'لا توجد ملاحظات' }}</dd>
          </div>
        </dl>

        <v-card class="bill-card" variant="outlined">
          <v-table :key="bill.id" class="bill-items" fixed-header aria-label="بنود الفاتورة">
            <thead>
              <tr>
                <th scope="col">المادة</th>
                <th scope="col">الكمية</th>
                <th scope="col">سعر الوحدة</th>
                <th scope="col" class="text-end">الإجمالي</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="line in bill.billItems" :key="line.id" class="bill-line">
                <td>
                  {{ line.item.name }}
                  <div v-if="line.notes" class="text-secondary text-body-small">{{ line.notes }}</div>
                </td>
                <td><bdi>{{ line.qty.toLocaleString('en-US') }}</bdi></td>
                <td><bdi>{{ money.format(line.price) }}</bdi></td>
                <td class="text-end font-weight-bold"><bdi>{{ money.format(line.qty * line.price) }}</bdi></td>
              </tr>
              <tr v-if="!bill.billItems.length">
                <td colspan="4" class="text-center text-secondary">لا توجد بنود لهذه الفاتورة.</td>
              </tr>
            </tbody>
          </v-table>
          <footer class="bill-total">
            <span>إجمالي الفاتورة</span>
            <strong class="text-primary">
              <bdi>{{ money.format(bill.totalAmount) }}</bdi> <bdi>{{ bill.currency.currencySymbol }}</bdi>
            </strong>
          </footer>
        </v-card>
      </template>
      <div v-else-if="!error" class="pa-8 text-center text-secondary" role="status">
        {{ loading ? 'جارٍ تحميل الفاتورة…' : 'لا توجد فواتير لعرضها.' }}
      </div>
    </v-card>
  </section>
</template>

<style scoped src="../components/shared/entityDialog.css"></style>
<style scoped>
.bill-page, .bill-details, .bill-card {
  display: flex;
  flex-direction: column;
}

.bill-page {
  max-height: calc(100dvh - var(--v-layout-top, 0px) - 2 * var(--workspace-padding));
}

.bill-details {
  --inset: clamp(0.875rem, 2vw, 1.5rem);
  overflow-y: auto;
  font-variant-numeric: tabular-nums;
  background: rgb(var(--v-theme-surface));
  border-color: rgb(var(--v-theme-outline));
  border-radius: 1rem;
  box-shadow: 0 8px 24px rgba(var(--v-theme-shadow), 0.06);
}

.bill-card {
  min-height: 14rem;
  margin: 0 var(--inset) var(--inset);
  border-color: rgb(var(--v-theme-outline));
  border-radius: 0.75rem;
}

.bill-toolbar, .bill-total {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  padding: 1rem var(--inset);
}

.bill-toolbar h2, .bill-total strong {
  font-size: 1.25rem;
}

.bill-navigation {
  display: flex;
  align-items: center;
  gap: 0.25rem;
  width: min(100%, 25rem);
}

.bill-navigation :deep(.v-field) {
  border-radius: 0.625rem;
  padding-inline-end: 0.25rem;
}

.bill-info {
  display: grid;
  grid-template-columns: 2fr 1.4fr repeat(3, 1fr);
  gap: 1rem;
  margin: 0;
  padding: var(--inset);
  overflow-wrap: anywhere;
}

.bill-info dt {
  color: rgb(var(--v-theme-secondary));
  font-size: 0.875rem;
  margin-bottom: 0.25rem;
}

.bill-info dd, .bill-total {
  font-weight: 600;
}

.bill-info dd {
  margin-inline-start: 0;
}

.bill-notes {
  grid-column: 1 / -1;
  white-space: pre-line;
}

.bill-items {
  flex: 0 1 calc(var(--v-table-header-height) + var(--v-table-row-height) * 10);
  min-height: 0;
}

.bill-items th, .bill-items td {
  padding: 0.5rem var(--inset);
  white-space: nowrap;
}

.bill-items th {
  background: rgb(var(--v-theme-surface-tint));
  font-weight: 700;
}

.bill-line:hover > td {
  background-color: rgb(var(--v-theme-surface-tint));
}

.bill-items td:first-child {
  width: 40%;
  min-width: 9rem;
  white-space: normal;
  overflow-wrap: anywhere;
}

.bill-total {
  flex-shrink: 0;
  border-block-start: 1px solid rgb(var(--v-theme-outline));
  background: rgb(var(--v-theme-surface-muted));
}

@media (max-width: 760px) {
  .bill-info {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .bill-account {
    grid-column: 1 / -1;
  }

  .bill-navigation {
    width: 100%;
  }
}

@media (max-width: 540px) {
  .bill-card {
    margin-inline: 0.375rem;
  }

  .bill-items th, .bill-items td {
    padding-inline: 0.375rem;
    font-size: 0.8125rem;
  }

  .bill-items td:first-child {
    min-width: 5.5rem;
    width: auto;
  }
}

@media (max-width: 440px) {
  .bill-navigation > .v-btn {
    min-width: 2.5rem;
    padding-inline: 0;
  }

  .bill-navigation > .v-btn :deep(.v-btn__content) {
    display: none;
  }

  .bill-navigation > .v-btn :deep(.v-btn__prepend),
  .bill-navigation > .v-btn :deep(.v-btn__append) {
    margin: 0;
  }
}
</style>
