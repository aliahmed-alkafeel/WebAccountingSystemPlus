<script setup lang="ts">
import { computed, onUnmounted, ref, watch } from 'vue'
import { useDate } from 'vuetify'
import AppHeader from '@/components/shared/AppHeader.vue'
import api from '@/services/api'
import { filterRules } from '@/validators/filters'

type Total = { currency: string; amount: number; count: number }
type Report = {
  bills: {
    sales: Total[]
    purchases: Total[]
    topProducts: { name: string; barcode: string; quantity: number }[]
    topCategories: { name: string; quantity: number; productCount: number }[]
  } | null
  vouchers: {
    receipts: Total[]
    payments: Total[]
    cashFlow: {
      currency: string
      receipts: number
      payments: number
      net: number
      topAccounts: { code: string; name: string; amount: number }[]
    }[]
  } | null
}

const dates = useDate()
const numbers = new Intl.NumberFormat('en-US', { maximumFractionDigits: 2 })
const periods = ['اليوم', 'الأسبوع', 'الشهر', 'السنة', 'مخصص']
const period = ref('اليوم')
const from = ref('')
const to = ref('')
const validRange = computed(() => !!from.value && !!to.value && from.value <= to.value)
const rangeLabel = ref('')
const report = ref<Report>()
const loading = ref(false)
const error = ref(false)
let request: AbortController | undefined

function selectPeriod() {
  if (period.value === 'مخصص') return

  const start = new Date()
  const end = new Date(start)
  if (period.value === 'الأسبوع') {
    const saturday = start.getDate() - (start.getDay() + 1) % 7
    start.setDate(saturday)
    end.setDate(saturday + 6)
  } else if (period.value === 'الشهر') {
    start.setDate(1)
    end.setMonth(start.getMonth() + 1, 0)
  } else if (period.value === 'السنة') {
    start.setMonth(0, 1)
    end.setMonth(11, 31)
  }
  from.value = dates.toISO(start) + 'T00:00'
  to.value = dates.toISO(end) + 'T23:59'
  loadReport()
}

async function loadReport() {
  if (!validRange.value) return
  request?.abort()
  request = new AbortController()
  const { signal } = request
  loading.value = true
  error.value = false
  report.value = undefined

  try {
    const format = new Intl.DateTimeFormat('ar-IQ-u-nu-latn', {
      dateStyle: 'medium', timeStyle: period.value === 'مخصص' ? 'short' : undefined,
    })
    rangeLabel.value = format.formatRange(new Date(from.value), new Date(to.value))
    const { data } = await api.get<Report>('/api/reports', {
      params: { from: from.value, to: to.value }, signal,
    })
    if (!signal.aborted) report.value = data
  } catch {
    if (!signal.aborted) error.value = true
  } finally {
    if (!signal.aborted) loading.value = false
  }
}

watch(period, selectPeriod, { immediate: true })
onUnmounted(() => request?.abort())

const paymentGroups = computed(() =>
  report.value?.vouchers?.cashFlow.filter(flow => flow.topAccounts.length) ?? []
)

const cards = computed(() => {
  const bills = report.value?.bills
  const vouchers = report.value?.vouchers
  return [
    { title: 'المبيعات', totals: bills?.sales, icon: 'mdi-shopping-outline', color: 'primary', unit: 'الفواتير' },
    { title: 'المشتريات', totals: bills?.purchases, icon: 'mdi-cart-outline', color: 'secondary', unit: 'الفواتير' },
    { title: 'المقبوضات', totals: vouchers?.receipts, icon: 'mdi-arrow-bottom-left', color: 'success', unit: 'السندات' },
    { title: 'المدفوعات', totals: vouchers?.payments, icon: 'mdi-arrow-top-right', color: 'error', unit: 'السندات' },
  ].filter(card => card.totals)
})
</script>

<template>
  <section class="reports">
    <AppHeader title="التقارير">
      <v-btn v-if="period !== 'مخصص'"
        color="primary" style="border-radius:8px" prepend-icon="mdi-refresh" :loading="loading"
        @click="selectPeriod"
      >تحديث</v-btn>
    </AppHeader>

    <div class="panel filters">
      <div class="d-flex align-center justify-space-between flex-wrap ga-3">
        <div class="periods" role="group" aria-label="فترة التقرير">
          <v-btn
            v-for="option in periods" :key="option"
            :aria-pressed="period === option" :variant="period === option ? 'flat' : 'text'"
            :color="period === option ? 'primary' : 'secondary'" rounded="lg"
            @click="period = option"
          >{{ option }}</v-btn>
        </div>
        <span class="text-body-2 text-secondary">
          <v-icon icon="mdi-calendar-range-outline" size="19" class="me-1" />
          {{ rangeLabel }}
        </span>
      </div>
      <v-form v-if="period === 'مخصص'" class="custom-range mt-4" @submit.prevent="loadReport">
        <v-text-field
          v-model="from" type="datetime-local" label="من" color="primary"
          density="compact" variant="outlined" hide-details="auto"
        />
        <v-text-field
          v-model="to" type="datetime-local" label="إلى" color="primary"
          density="compact" variant="outlined" hide-details="auto" :rules="filterRules.toDate(from)"
        />
        <v-btn
          type="submit" color="primary" variant="flat" rounded="lg" height="40"
          :disabled="!validRange" :loading="loading"
        >عرض التقرير</v-btn>
      </v-form>
    </div>

    <v-progress-linear v-if="loading" indeterminate color="primary" aria-label="تحميل التقرير" />
    <v-alert v-else-if="error" type="error" variant="tonal">
      تعذّر تحميل التقرير.
      <v-btn variant="text" @click="loadReport">إعادة المحاولة</v-btn>
    </v-alert>

    <template v-else-if="report">
      <div class="cards">
        <article v-for="card in cards" :key="card.title" class="panel metric">
          <div class="d-flex align-center ga-3 mb-4">
            <v-avatar :color="card.color" variant="tonal" rounded="lg" size="38">
              <v-icon :icon="card.icon" size="22" />
            </v-avatar>
            <h2>{{ card.title }}</h2>
          </div>
          <div v-for="total in card.totals" :key="total.currency" class="amount">
            <bdi>{{ numbers.format(total.amount) }}</bdi>
            <small>{{ total.currency }}</small>
          </div>
          <div v-if="!card.totals?.length" class="amount">0</div>
          <div class="mt-auto pt-2 text-secondary text-body-2">
            عدد {{ card.unit }} {{ numbers.format(card.totals?.reduce((sum, t) => sum + t.count, 0) ?? 0) }}
          </div>
        </article>
      </div>

      <div class="details">
        <article v-if="report.bills" class="panel">
          <h2><v-icon icon="mdi-podium" color="primary" class="me-2" />المنتجات الأكثر مبيعًا</h2>
          <ol v-if="report.bills.topProducts.length" class="products">
            <li v-for="(product, index) in report.bills.topProducts" :key="index" class="d-flex align-center ga-3">
              <v-avatar color="primary" variant="tonal" size="30" class="text-body-2">{{ index + 1 }}</v-avatar>
              <div class="flex-grow-1">
                <div class="d-flex justify-space-between align-center ga-2 mb-2">
                  <span :title="product.barcode">{{ product.name }}</span>
                  <strong class="text-no-wrap">{{ numbers.format(product.quantity) }} وحدة</strong>
                </div>
                <v-progress-linear
                  :model-value="product.quantity" :max="report.bills.topProducts[0]?.quantity"
                  color="primary" rounded height="6" aria-hidden="true"
                />
              </div>
            </li>
          </ol>
          <div v-else class="empty"><v-icon icon="mdi-package-variant-closed" />لا توجد مبيعات في هذه الفترة.</div>
        </article>

        <article v-if="report.vouchers" class="panel">
          <h2><v-icon icon="mdi-swap-vertical" color="primary" class="me-2" />صافي حركة السندات</h2>
          <div v-for="flow in report.vouchers.cashFlow" :key="flow.currency" class="cash-flow">
            <div class="d-flex justify-space-between flex-wrap align-center ga-2">
              <strong>{{ flow.currency }}</strong>
              <bdi class="amount" :class="flow.net < 0 ? 'text-error' : 'text-success'">{{ numbers.format(flow.net) }}</bdi>
            </div>
            <v-progress-linear
              :model-value="flow.receipts" :max="flow.receipts + flow.payments"
              color="success" bg-color="error" :bg-opacity="1" rounded height="8" class="my-3" aria-hidden="true"
            />
            <div class="d-flex justify-space-between flex-wrap ga-2 text-body-2">
              <span class="text-success">قبض {{ numbers.format(flow.receipts) }}</span>
              <span class="text-error">صرف {{ numbers.format(flow.payments) }}</span>
            </div>
          </div>
          <div v-if="!report.vouchers.cashFlow.length" class="empty">
            <v-icon icon="mdi-file-document-outline" />لا توجد سندات في هذه الفترة.
          </div>
        </article>
      </div>

      <div class="details mt-4">
        <article v-if="report.bills" class="panel">
          <h2><v-icon icon="mdi-shape-outline" color="primary" class="me-2" />الأصناف الأكثر مبيعًا</h2>
          <ol v-if="report.bills.topCategories.length" class="ranking">
            <li v-for="(category, index) in report.bills.topCategories" :key="index">
              <v-avatar color="primary" variant="tonal" size="30" class="text-body-2">{{ index + 1 }}</v-avatar>
              <div>
                {{ category.name }}
                <small>عدد المنتجات المختلفة {{ numbers.format(category.productCount) }}</small>
              </div>
              <strong>{{ numbers.format(category.quantity) }} وحدة</strong>
            </li>
          </ol>
          <div v-else class="empty"><v-icon icon="mdi-shape-outline" />لا توجد مبيعات في هذه الفترة.</div>
        </article>

        <article v-if="report.vouchers" class="panel">
          <h2><v-icon icon="mdi-bank-transfer-out" color="primary" class="me-2" />الحسابات الأعلى صرفًا</h2>
          <div v-for="group in paymentGroups" :key="group.currency" class="mt-4">
            <v-chip color="primary" size="small" label>{{ group.currency }}</v-chip>
            <ol class="ranking">
              <li v-for="(account, index) in group.topAccounts" :key="account.code">
                <v-avatar color="primary" variant="tonal" size="30" class="text-body-2">{{ index + 1 }}</v-avatar>
                <div>
                  {{ account.name }}
                  <small>رمز الحساب <bdi>{{ account.code }}</bdi></small>
                </div>
                <strong><bdi>{{ numbers.format(account.amount) }}</bdi></strong>
              </li>
            </ol>
          </div>
          <div v-if="!paymentGroups.length" class="empty">
            <v-icon icon="mdi-bank-transfer-out" />لا توجد سندات صرف في هذه الفترة.
          </div>
        </article>
      </div>
    </template>
  </section>
</template>

<style scoped>
.reports { container-type: inline-size; }
.panel {
  min-width: 0;
  padding: clamp(1rem, 2vw, 1.5rem);
  border: 1px solid rgb(var(--v-theme-outline));
  border-radius: 1rem;
  background: rgb(var(--v-theme-surface));
  box-shadow: 0 3px 12px rgba(var(--v-theme-shadow), 0.04);
  overflow-wrap: anywhere;
}

.filters, .cards { margin-bottom: 1rem; }
.filters { padding: 0.875rem 1rem; }
.periods { display: flex; flex-wrap: wrap; gap: 0.25rem; }
.periods .v-btn { min-width: 0; padding-inline: clamp(0.5rem, 1.3vw, 1.25rem); }
.custom-range, .cards, .details { display: grid; gap: 1rem; }
.custom-range { grid-template-columns: repeat(2, minmax(0, 1fr)) auto; align-items: start; }
.cards { grid-auto-flow: column; grid-auto-columns: minmax(0, 1fr); }
.details { grid-template-columns: repeat(auto-fit, minmax(min(100%, 22rem), 1fr)); }
.metric { display: flex; flex-direction: column; }
h2 { font-size: 1.0625rem; font-weight: 700; }
.amount { font-size: clamp(1.25rem, 2vw, 1.65rem); font-weight: 700; font-variant-numeric: tabular-nums; }
.metric .amount { display: flex; flex-wrap: wrap; align-items: baseline; column-gap: 0.4rem; line-height: 1.55; }
.amount small { font-size: 0.875rem; color: rgb(var(--v-theme-secondary)); }
.products { display: grid; gap: 1.125rem; margin-top: 1.5rem; padding: 0; }
.products strong { font-size: 0.875rem; }
.ranking { margin-top: 0.5rem; padding: 0; }
.ranking li { display: grid; grid-template-columns: auto 1fr auto; gap: 0.75rem; align-items: center; padding-block: 0.75rem; }
.ranking li + li { border-top: 1px solid rgb(var(--v-theme-outline)); }
.ranking small { display: block; color: rgb(var(--v-theme-secondary)); }
.ranking strong { font-size: 0.875rem; font-variant-numeric: tabular-nums; }
.cash-flow { margin-top: 1.25rem; padding: 1rem; border-radius: 0.75rem; background: rgb(var(--v-theme-surface-muted)); }
.empty { display: grid; justify-items: center; gap: 0.75rem; padding-block: 2.5rem; color: rgb(var(--v-theme-secondary)); }
.empty .v-icon { font-size: 2rem; }

@container (max-width: 850px) {
  .cards { grid-auto-flow: row; grid-template-columns: repeat(2, minmax(0, 1fr)); }
}

@container (max-width: 680px) {
  .custom-range { grid-template-columns: minmax(0, 1fr); }
  .cards { gap: 0.75rem; }
  .metric { padding: 0.75rem; }
  .metric h2 { font-size: 0.9rem; }
}
</style>
