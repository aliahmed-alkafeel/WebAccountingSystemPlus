<script setup lang="ts">
import { computed, nextTick, ref, shallowRef, useTemplateRef, watch } from 'vue'
import { activeOptions, useEntityOptions } from '@/composables/useEntityOptions'
import { toast } from 'vue3-toastify'
import { entityError } from '../shared/entityError'
import type { SubmitEventPromise } from 'vuetify'
import api from '@/services/api'
import { billItemRules, billRules } from '@/validators/bills'
import { filterRules } from '@/validators/filters'

const open = defineModel<boolean>({ required: true })

export type BillLine = {
  id?: string
  itemGuid: string | null
  item: { name: string }
  qty: number
  price: number
  basePrice?: number
  notes: string
}

export type BillData = {
  id?: string
  billNumber?: number
  billType: string
  accountTreeGuid: string | null
  currencyGuid: string | null
  currencyEqualValue: number
  date: string
  notes: string
  billItems: BillLine[]
}

type Product = {
  id: string
  name: string
  barcode: string
  price: number
  isActive: boolean
  stockQuantity?: number
  category: {
    id: string
    name: string
    isActive: boolean
  } | null
}

type ProductGroup = {
  id: string
  name: string
  items: Product[]
}

const props = defineProps<{
  mode: 'insert' | 'edit'
  type: string
  title?: string
  endpoint: string
}>()

const data = defineModel<BillData>('data', { required: true })
const emit = defineEmits<{ saved: []; inserted: [] }>()

const field = {
  color: 'primary',
  density: 'comfortable',
  variant: 'outlined',
  hideDetails: 'auto',
}

const defaults = {
  VTextField: field,
  VSelect: field,
  VAutocomplete: field,
}

const saving = ref(false)
const formKey = ref(0)
const search = ref('')
const categoryId = ref('all')
const searchField = useTemplateRef('searchField')

const products = useEntityOptions<Product>('/api/items', 'عرض المواد')
const accounts = useEntityOptions<{
  id: string
  accountName: string
  isActive: boolean
  isLeaf: boolean
}>('/api/accounts', 'عرض شجرة الحسابات')
const currencies = useEntityOptions<{
  id: string
  currencySymbol: string
  currencyEqual: number
  isMain: boolean
  isActive: boolean
}>('/api/currencies', 'عرض العملات')

const originalAccountId = ref<string | null>(null)
const originalCurrencyId = ref<string | null>(null)
const originalLineIds = shallowRef(new Map<string, string>())

const leafAccounts = computed(() =>
  activeOptions(accounts.options.items, originalAccountId.value).filter(account => account.isLeaf)
)

const currencyOptions = computed(() =>
  activeOptions(currencies.options.items, originalCurrencyId.value)
)

function defaultAccountId(billType: string) {
  if (billType !== 'بيع' && billType !== 'شراء') return null

  const name = billType === 'بيع' ? 'المبيعات' : 'المشتريات'
  const matches = leafAccounts.value.filter(account => account.isActive && account.accountName.trim() === name)
  return matches.length === 1 ? matches[0]!.id : null
}

function selectBillType(type: string) {
  if (type === data.value.billType) return

  data.value.billType = type
  data.value.accountTreeGuid = defaultAccountId(type)
}

function selectCurrency(id: string | null) {
  data.value.currencyGuid = id
  const currency = selectedCurrency.value
  data.value.currencyEqualValue = currency?.isMain ? 1 : currency?.currencyEqual ?? 1
}

const selectedCurrency = computed(() =>
  currencyOptions.value.find(currency => currency.id === data.value.currencyGuid)
)

const exchangeRate = computed<number>((previous = 1) => {
  const rate = data.value.currencyEqualValue
  return Number.isFinite(rate) && rate > 0 ? rate : previous
})

function priceInCurrency(basePrice: number) {
  return Math.round(basePrice * 100 / exchangeRate.value) / 100
}

watch([data, exchangeRate], ([bill], [previousBill, previousRate]) => {
  if (bill !== previousBill) return

  for (const line of bill.billItems) {
    if (!Number.isFinite(line.price)) continue
    // نحتفظ بالسعر بالعملة الرئيسية لتجنب تكرار التقريب عند تغيير الصرف.
    line.basePrice ??= line.price * previousRate
    line.price = priceInCurrency(line.basePrice)
  }
})

const availableProducts = computed(() =>
  products.options.items.filter(product =>
    (product.isActive && product.category?.isActive) || originalLineIds.value.has(product.id)
  )
)

const exactBarcodeProduct = computed(() => {
  const barcode = search.value.trim()

  if (!barcode) return undefined

  return availableProducts.value.find(
    product => product.barcode === barcode
  )
})

const filteredProducts = computed(() => {
  const query = search.value.trim().toLowerCase()

  if (exactBarcodeProduct.value) return [exactBarcodeProduct.value]

  return availableProducts.value.filter(product =>
    product.name.toLowerCase().includes(query) ||
    product.barcode.toLowerCase().includes(query)
  )
})

const groupedProducts = computed(() => {
  const groups = new Map<string, ProductGroup>()

  for (const product of filteredProducts.value) {
    const id = product.category?.id ?? 'uncategorized'

    const group: ProductGroup = groups.get(id) ?? {
      id,
      name: product.category?.name ?? 'بدون صنف',
      items: [],
    }

    group.items.push(product)
    groups.set(id, group)
  }

  return Array.from(groups.values())
})

async function addProduct(product: Product) {
  const existing = data.value.billItems.find(item => item.itemGuid === product.id)

  if (existing) {
    existing.qty++
  } else {
    data.value.billItems.push({
      id: originalLineIds.value.get(product.id),
      itemGuid: product.id,
      item: { name: product.name },
      qty: 1,
      basePrice: product.price,
      price: priceInCurrency(product.price),
      notes: '',
    })
  }

  if (search.value !== '') {
    await clearSearchWithFocus()
  }
}

async function clearSearchWithFocus() {
  search.value = ''
  await nextTick()
  searchField.value?.focus()
}

const total = computed(() =>
  data.value.billItems.reduce((sum, item) => sum + item.qty * item.price, 0)
)

async function save(event: SubmitEventPromise) {
  if (saving.value) return

  saving.value = true

  try {
    if (!(await event).valid) return

    if (!data.value.billItems.length) {
      toast.error('يجب إضافة مادة واحدة على الأقل.')
      return
    }

    const payload = {
      ...data.value,
      billItems: data.value.billItems.map(({ id, itemGuid, qty, price, notes }) =>
        ({ id, itemGuid, qty, price, notes })
      ),
    }

    if (props.mode === 'edit') {
      await api.put(props.endpoint, payload)
      data.value.billItems = []
      open.value = false
    } else {
      await api.post(props.endpoint, payload)
      emit('inserted')
      formKey.value++
    }

    toast.success(
      props.mode === 'edit'
        ? 'تم التعديل بنجاح.'
        : 'تمت الإضافة بنجاح.'
    )

    emit('saved')
  } catch (cause) {
    toast.error(entityError(cause, 'تعذّر الحفظ. حاول مرة أخرى.'))
  } finally {
    saving.value = false
  }
}

async function loadNextBillNumber(bill: BillData) {
  const needsNumber = () => open.value && data.value === bill && bill.billNumber == null

  try {
    const { data: nextNumber } = await api.get<number>(`${props.endpoint}/next-number`)
    if (needsNumber()) bill.billNumber = nextNumber
  } catch (cause) {
    if (needsNumber()) {
      toast.error(entityError(cause, 'تعذّر جلب رقم الفاتورة التالي. أدخل الرقم يدويًا.'))
    }
  }
}

watch([open, data], async ([active, bill]) => {
  if (!active) return

  search.value = ''
  categoryId.value = 'all'
  originalAccountId.value = props.mode === 'edit' ? bill.accountTreeGuid : null
  originalCurrencyId.value = props.mode === 'edit' ? bill.currencyGuid : null
  const lineIds = new Map<string, string>()
  if (props.mode === 'edit') {
    for (const line of bill.billItems) {
      if (line.id && line.itemGuid) lineIds.set(line.itemGuid, line.id)
    }
  }
  originalLineIds.value = lineIds
  products.load()
  if (props.mode === 'insert' && bill.billNumber == null) void loadNextBillNumber(bill)
  await Promise.all([accounts.load(), currencies.load()])

  if (!open.value || data.value !== bill) return

  if (selectedCurrency.value?.isMain && bill.currencyEqualValue !== 1) {
    // عند فتح فاتورة قديمة نحتفظ بأسعار بنودها بعملة الفاتورة.
    for (const line of bill.billItems) line.basePrice = line.price
    bill.currencyEqualValue = 1
  }
  if (props.mode !== 'insert') return

  if (!bill.accountTreeGuid) {
    bill.accountTreeGuid = defaultAccountId(bill.billType)
  }

  if (!bill.currencyGuid) {
    const main = currencyOptions.value.find(currency => currency.isMain)
    if (main) selectCurrency(main.id)
  }
})

watch(exactBarcodeProduct, (product, _, onCleanup) => {
  if (!product) return

  const timer = setTimeout(() => {
    if (open.value) addProduct(product)
  }, 170)

  onCleanup(() => clearTimeout(timer))
})
</script>

<template>
  <v-dialog v-model="open" class="pos-dialog" persistent aria-labelledby="pos-title">
    <v-form :key="formKey" class="h-100" :disabled="saving" @submit.prevent="save">
      <v-card class="insert-card h-100">
        <v-defaults-provider :defaults="defaults">
          <header class="insert-header">
            <div class="pos-title">
              <v-avatar color="primary" rounded="lg" size="42">
                <v-icon
                  :icon="mode === 'edit' ? 'mdi-receipt-text-edit-outline' : 'mdi-receipt-text-plus-outline'"
                  size="25"
                />
              </v-avatar>
              <h2 id="pos-title">{{ title ?? `${mode === 'edit' ? 'تعديل' : 'إضافة'} ${type}` }}</h2>
            </div>

            <v-text-field
              ref="searchField"
              v-model="search"
              class="pos-search"
              placeholder="ابحث باسم المادة أو الباركود"
              aria-label="البحث بالاسم أو الباركود"
              autocomplete="off"
              prepend-inner-icon="mdi-magnify"
              variant="solo"
              flat
              :rules="filterRules.search"
              @update:model-value="categoryId = 'all'"
              @keydown.enter.prevent
            >
              <template #append-inner>
                <v-btn
                  v-if="search"
                  type="button"
                  icon="mdi-close"
                  variant="text"
                  size="small"
                  aria-label="مسح البحث"
                  @click.stop="clearSearchWithFocus"
                />
                <v-icon v-else icon="mdi-barcode-scan" color="secondary" size="21" />
              </template>
            </v-text-field>

            <v-btn
              type="button"
              icon="mdi-close"
              aria-label="إغلاق"
              variant="text"
              color="secondary"
              size="small"
              :disabled="saving"
              @click="open = false"
            />
          </header>

          <div class="pos-workspace">
            <div class="pos-content" :inert="saving">
              <section class="catalog" aria-label="المواد">
                <v-progress-linear v-if="products.options.loading" color="primary" indeterminate />
                <v-alert v-else-if="products.options.errorMessages" type="error" variant="tonal">
                  {{ products.options.errorMessages }}
                </v-alert>
                <div v-else-if="!groupedProducts.length" class="empty-state" role="status">
                  <v-icon icon="mdi-package-variant-closed" size="40" />
                  {{ search ? 'لا توجد مواد مطابقة للبحث' : 'لا توجد مواد متاحة' }}
                </div>

                <template v-else>
                  <v-tabs
                    v-model="categoryId"
                    class="categories"
                    aria-label="تصفية المواد حسب الصنف"
                    height="40"
                    hide-slider
                    show-arrows
                  >
                    <v-tab value="all" prepend-icon="mdi-view-grid-outline">الكل</v-tab>
                    <v-tab v-for="group in groupedProducts" :key="group.id" :value="group.id">
                      {{ group.name }}
                    </v-tab>
                  </v-tabs>

                  <div :key="categoryId" class="product-grid">
                    <template v-for="group in groupedProducts" :key="group.id">
                      <template v-if="categoryId === 'all' || categoryId === group.id">
                        <button
                          v-for="product in group.items"
                          :key="product.id"
                          type="button"
                          class="product"
                          @click="addProduct(product)"
                        >
                          <strong>{{ product.name }}</strong>
                          <span
                            class="stock"
                            :class="{ 'out-of-stock': product.stockQuantity != null && product.stockQuantity <= 0 }"
                          >
                            <v-icon icon="mdi-package-variant-closed" size="15" />
                            المخزون {{ product.stockQuantity ?? 'غير متاح' }}
                          </span>
                          <span class="product-price">
                            <span>
                              <bdi>{{ priceInCurrency(product.price).toLocaleString('en-US') }}</bdi>
                              <small>{{ selectedCurrency?.currencySymbol }}</small>
                            </span>
                            <v-icon icon="mdi-plus" />
                          </span>
                        </button>
                      </template>
                    </template>
                  </div>
                </template>
              </section>

              <section class="cart" aria-labelledby="cart-title">
                <h3 id="cart-title">
                  <v-icon icon="mdi-cart-outline" color="primary" size="23" />
                  سلة الفاتورة
                  <span class="line-count">{{ data.billItems.length }}</span>
                </h3>
                <div v-if="!data.billItems.length" class="empty-state">
                  <svg viewBox="0 0 160 120" fill="none" aria-hidden="true">
                    <circle cx="80" cy="60" r="54" fill="currentColor" opacity=".08" />
                    <g stroke="currentColor" stroke-linecap="round" stroke-linejoin="round">
                      <path d="M24 99h112M41 29v10m-5-5h10m75 27v12m-6-6h12" stroke-width="3" opacity=".35" />
                      <g transform="rotate(-12 80 50)">
                        <rect x="61" y="27" width="37" height="36" rx="5" fill="rgb(var(--v-theme-surface))" stroke-width="3" />
                        <path d="M75 28h9v12h-9z" fill="currentColor" opacity=".4" />
                      </g>
                      <path d="M44 51h64l-6 24H56z" fill="currentColor" opacity=".2" />
                      <path d="M123 34h-11l-11 48a5 5 0 0 1-5 4H58M108 51H44l10 21a6 6 0 0 0 5 3h43" stroke-width="4" />
                      <circle cx="63" cy="94" r="4" fill="currentColor" />
                      <circle cx="94" cy="94" r="4" fill="currentColor" />
                    </g>
                  </svg>
                  <strong>السلة فارغة</strong>
                  اختر مادة أو امسح الباركود لإضافتها إلى الفاتورة
                </div>
                <v-table v-else fixed-header class="cart-table" aria-label="مواد الفاتورة">
                  <thead>
                    <tr>
                      <th scope="col">المادة</th>
                      <th scope="col">الكمية</th>
                      <th scope="col">سعر الوحدة</th>
                      <th scope="col">الإجمالي</th>
                      <th scope="col" aria-label="حذف" />
                    </tr>
                  </thead>
                  <tbody>
                    <tr v-for="(line, index) in data.billItems" :key="line.id ?? line.itemGuid ?? index">
                      <td class="line-name">{{ line.item.name }}</td>
                      <td class="line-qty">
                        <v-text-field
                          v-model.number="line.qty"
                          class="stepper"
                          :aria-label="`كمية ${line.item.name}`"
                          :rules="billItemRules.qty"
                          type="number"
                          inputmode="numeric"
                          min="1"
                          step="1"
                          density="compact"
                          @focus="($event.target as HTMLInputElement).select()"
                          @keydown.enter.prevent
                        >
                          <template #prepend-inner>
                            <v-btn
                              type="button"
                              icon="mdi-plus"
                              color="primary"
                              variant="text"
                              size="30"
                              aria-label="زيادة الكمية"
                              @click.stop="line.qty++"
                            />
                          </template>
                          <template #append-inner>
                            <v-btn
                              type="button"
                              icon="mdi-minus"
                              variant="text"
                              size="30"
                              aria-label="تقليل الكمية"
                              :disabled="line.qty <= 1"
                              @click.stop="line.qty--"
                            />
                          </template>
                        </v-text-field>
                      </td>
                      <td class="line-price">
                        <v-text-field
                          v-model.number="line.price"
                          :rules="billItemRules.price"
                          :aria-label="`سعر الوحدة للمادة ${line.item.name}`"
                          type="number"
                          density="compact"
                          min="0"
                          step="any"
                          @update:model-value="line.basePrice = undefined"
                        />
                      </td>
                      <td class="line-total">
                        <bdi>{{ (line.qty * line.price).toLocaleString('en-US') }}</bdi>
                      </td>
                      <td class="line-remove">
                        <v-btn
                          type="button"
                          icon="mdi-delete-outline"
                          color="error"
                          variant="text"
                          size="small"
                          aria-label="حذف المادة"
                          @click="data.billItems.splice(index, 1)"
                        />
                      </td>
                    </tr>
                  </tbody>
                </v-table>
              </section>
            </div>

            <section class="pos-info" :class="{ 'is-edit': mode === 'edit' }" aria-label="بيانات الفاتورة">
              <v-text-field
                v-model.number="data.billNumber"
                label="رقم الفاتورة"
                type="number"
                min="1"
                max="2147483647"
                step="1"
                :rules="billRules.billNumber"
              />

              <v-select
                v-if="mode === 'edit'"
                :model-value="data.billType"
                :items="['شراء', 'بيع']"
                label="نوع الفاتورة"
                :rules="billRules.billType"
                :disabled="saving || accounts.options.loading || !!accounts.options.errorMessages"
                @update:model-value="selectBillType"
              />

              <v-autocomplete
                v-model="data.accountTreeGuid"
                class="pos-account"
                v-bind="accounts.options"
                :items="leafAccounts"
                item-title="accountName"
                label="الحساب المحاسبي"
                :rules="billRules.accountTreeGuid"
              />

              <v-select
                :model-value="selectedCurrency?.id ?? null"
                v-bind="currencies.options"
                :items="currencyOptions"
                item-title="currencyName"
                label="العملة"
                :rules="billRules.currencyGuid"
                @update:model-value="selectCurrency"
              />

              <v-text-field
                v-model.number="data.currencyEqualValue"
                label="سعر الصرف"
                type="number"
                step="any"
                :disabled="selectedCurrency?.isMain || undefined"
                :rules="billRules.currencyEqualValue"
              />

              <v-text-field
                v-model="data.date"
                class="pos-date"
                label="التاريخ والوقت"
                type="datetime-local"
                :rules="billRules.date"
              />

              <v-text-field
                v-model="data.notes"
                label="الملاحظات"
                :rules="billRules.notes"
                class="pos-notes"
              />
            </section>
          </div>
        </v-defaults-provider>

        <v-card-actions class="insert-actions">
          <div class="bill-total" aria-live="polite" aria-atomic="true">
            <span>إجمالي الفاتورة</span>
            <strong>
              <bdi>{{ total.toLocaleString('en-US') }}</bdi>
              <small>{{ selectedCurrency?.currencySymbol }}</small>
            </strong>
          </div>
          <v-btn
            type="button"
            class="insert-button"
            variant="outlined"
            :disabled="saving"
            @click="open = false"
          >
            إلغاء
          </v-btn>
          <v-btn
            type="submit"
            class="insert-button"
            color="primary"
            variant="flat"
            prepend-icon="mdi-check"
            :loading="saving"
          >
            {{ mode === 'edit' ? 'حفظ التعديلات' : 'حفظ الفاتورة' }}
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-form>
  </v-dialog>
</template>

<style scoped src="../shared/entityDialog.css"></style>

<style scoped>
.pos-dialog :deep(.v-overlay__content) {
  width: 96vw;
  max-width: 96vw;
  height: 94dvh;
  max-height: 96dvh;
  margin: 0;
}

.insert-card {
  --gap: clamp(0.875rem, 1.4vw, 1.375rem);
  --border: 1px solid rgb(var(--v-theme-outline));
  --muted: rgb(var(--v-theme-surface-muted));
  --tint: rgb(var(--v-theme-surface-tint));
  --primary: rgb(var(--v-theme-primary));
  overflow: hidden;
  font-variant-numeric: tabular-nums;
}

.insert-header {
  display: grid;
  grid-template-columns: 1fr minmax(18rem, 40%) 1fr;
  flex: none;
  padding-block: 0.875rem;
}

.pos-title, .cart h3, .product-price, .stock, .bill-total {
  display: flex;
  align-items: center;
  gap: 0.625rem;
}

.pos-title h2, .cart h3 {
  margin: 0;
}

.insert-header > .v-btn {
  justify-self: end;
}

.insert-card :deep(.v-field) {
  border-radius: 0.625rem;
}

.pos-search :deep(.v-field) {
  border: var(--border);
  border-radius: 0.875rem;
}

.pos-search :deep(input::placeholder) {
  color: rgb(var(--v-theme-secondary));
  opacity: 1;
}

.pos-search :deep(.v-field--focused) {
  border-color: var(--primary);
  box-shadow: 0 0 0 3px rgba(var(--v-theme-primary), 0.1);
}

.pos-workspace {
  display: grid;
  grid-template-columns: minmax(0, 1fr);
  grid-template-rows: minmax(0, 1fr) auto;
  flex: 1;
  min-height: 0;
}

.pos-content {
  display: grid;
  grid-template-columns: 1.15fr 1fr;
  gap: var(--gap);
  padding: var(--gap) var(--inset);
  background: var(--muted);
  overflow: hidden;
}

.catalog, .cart {
  display: flex;
  flex-direction: column;
  min-width: 0;
  min-height: 0;
}

.catalog {
  gap: 0.875rem;
}

.categories {
  flex: none;
}

.categories :deep(.v-slide-group__content) {
  gap: 0.5rem;
}

.categories :deep(.v-slide-group__next), .categories :deep(.v-slide-group__prev) {
  min-width: 2rem;
  flex-basis: 2rem;
}

.categories .v-tab {
  border-radius: 0.75rem;
  background: rgb(var(--v-theme-surface));
  border: var(--border);
  color: rgb(var(--v-theme-secondary));
  font-weight: 600;
  min-width: 0;
}

.categories .v-tab:last-child {
  margin-inline-end: 0.25rem;
}

.categories .v-tab[aria-selected="true"] {
  color: rgb(var(--v-theme-on-primary));
  background: var(--primary);
  border-color: var(--primary);
}

.product-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(min(10.75rem, 100%), 1fr));
  gap: 0.75rem;
  align-content: start;
  overflow-y: auto;
  scrollbar-width: thin;
  padding: 3px;
  margin: -3px;
}

.product, .cart {
  border: var(--border);
  border-radius: 1rem;
  background: rgb(var(--v-theme-surface));
  box-shadow: 0 3px 8px rgba(var(--v-theme-shadow), 0.035);
}

.product {
  display: flex;
  flex-direction: column;
  padding: 0.875rem 1rem;
  text-align: start;
  overflow-wrap: anywhere;
  transition: border-color 150ms, box-shadow 150ms;
}

.product:is(:hover, :focus-visible) {
  border-color: var(--primary);
  box-shadow: 0 0 0 2px rgba(var(--v-theme-primary), 0.12);
}

.stock {
  margin-block: 0.25rem 0.625rem;
  font-size: 0.8125rem;
  color: rgb(var(--v-theme-secondary));
  gap: 0.375rem;
}

.stock.out-of-stock {
  color: rgb(var(--v-theme-error));
}

.product-price {
  margin-top: auto;
  justify-content: space-between;
  width: 100%;
  color: var(--primary);
  font-size: 1.0625rem;
  font-weight: 700;
}

.product-price small, .bill-total small {
  white-space: nowrap;
  margin-inline-start: 0.25rem;
  font-size: 0.8125rem;
  font-weight: 500;
}

.product-price .v-icon {
  font-size: 1.25rem;
  width: 2rem;
  height: 2rem;
  border-radius: 0.625rem;
  background: var(--tint);
}

.product:is(:hover, :focus-visible) .product-price .v-icon {
  background: var(--primary);
  color: rgb(var(--v-theme-on-primary));
}

.cart {
  container-type: inline-size;
  overflow: hidden;
}

.cart h3 {
  padding: 0.9375rem 1.125rem;
  font-size: 1.0625rem;
  border-bottom: var(--border);
}

.line-count {
  padding-inline: 0.5rem;
  font-size: 0.875rem;
  border-radius: 0.5rem;
  background: var(--tint);
  color: var(--primary);
}

.empty-state {
  flex: 1;
  display: grid;
  align-content: center;
  justify-items: center;
  gap: 0.375rem;
  text-align: center;
  padding: 1rem;
  font-size: 0.875rem;
  color: rgb(var(--v-theme-secondary));
}

.empty-state svg {
  width: min(9rem, 20vh);
  color: var(--primary);
}

.empty-state strong {
  font-size: 1.125rem;
  color: rgb(var(--v-theme-on-surface));
}

.cart-table {
  border-radius: 0;
  min-height: 0;
}

.cart-table th, .cart-table td {
  padding: 0.625rem 0.375rem;
  text-align: center;
  overflow-wrap: anywhere;
}

.cart-table th {
  font-size: 0.8125rem;
  font-weight: 600;
  background: var(--tint);
  color: rgb(var(--v-theme-secondary));
  height: 2.625rem;
}

.cart-table th:first-child, .cart-table .line-name {
  text-align: start;
  padding-inline-start: 1rem;
}

.line-name, .line-total {
  font-weight: 600;
}

.line-qty {
  width: 8.25rem;
}

.line-price {
  width: 7.25rem;
}

.line-remove {
  width: 3.25rem;
}

.stepper :deep(.v-field) {
  min-width: 6.75rem;
  padding-inline: 0.125rem;
  background: var(--muted);
}

.stepper :deep(.v-field__prepend-inner),
.stepper :deep(.v-field__append-inner) {
  padding-inline: 0;
}

.stepper :deep(input) {
  font-weight: 700;
}

.cart-table :deep(input) {
  padding-inline: 0.125rem;
  font-size: 0.9375rem;
  text-align: center;
  appearance: textfield;
}

.cart-table :deep(input::-webkit-inner-spin-button) {
  appearance: none;
}

.pos-info {
  display: grid;
  grid-template-columns: 0.85fr 1.4fr 1.1fr 0.85fr minmax(17.5rem, 1fr) 1.45fr;
  align-items: start;
  gap: 1rem 0.75rem;
  padding: 1.25rem var(--inset) 1.125rem;
  border-top: var(--border);
}

.pos-info.is-edit {
  grid-template-columns: 0.85fr 0.85fr 1.35fr 1.1fr 0.8fr minmax(17.5rem, 1fr) 1.3fr;
}

.insert-actions {
  flex: none;
}

.bill-total {
  margin-inline-end: auto;
  color: rgb(var(--v-theme-secondary));
  font-weight: 600;
  gap: 1rem;
}

.bill-total strong {
  font-size: 1.625rem;
  color: var(--primary);
  line-height: 1.4;
  overflow-wrap: anywhere;
}

@container (max-width: 31rem) {
  .cart-table thead {
    display: none;
  }

  .cart-table tr {
    display: grid;
    grid-template-columns: minmax(6.75rem, 1.15fr) minmax(5rem, 1fr) minmax(0, 0.8fr);
    grid-template-areas: "name name remove" "qty price total";
    align-items: center;
    gap: 0.5rem;
    padding: 0.625rem 0.875rem;
    border-bottom: var(--border);
  }

  .cart-table tr > td, .cart-table .line-name {
    padding: 0;
    border: 0;
    height: auto;
    width: auto;
  }

  .line-name { grid-area: name; }
  .line-qty { grid-area: qty; }
  .line-price { grid-area: price; }
  .line-total { grid-area: total; }
  .line-remove { grid-area: remove; justify-self: end; }
}

@media (max-width: 1179px) {
  .pos-workspace .pos-info {
    grid-template-columns: repeat(4, minmax(0, 1fr));
  }

  .pos-date, .pos-notes, .pos-info:not(.is-edit) .pos-account {
    grid-column: span 2;
  }
}

@media (min-width: 960px) and (max-height: 660px) {
  .pos-workspace {
    grid-template-rows: minmax(18rem, 1fr) auto;
    overflow-y: auto;
  }
}

@media (max-width: 959px) {
  .pos-workspace {
    grid-template-rows: auto auto;
    overflow-y: auto;
    align-content: start;
  }

  .pos-content {
    grid-template-columns: minmax(0, 1fr);
    overflow: visible;
  }

  .catalog {
    max-height: 46dvh;
  }

  .cart-table {
    max-height: 45dvh;
  }

  .empty-state svg {
    width: 5rem;
  }

  .insert-header {
    grid-template-columns: 1fr auto;
    gap: 0.625rem;
  }

  .pos-search {
    grid-row: 2;
    grid-column: 1 / -1;
  }
}

@media (max-width: 720px) {
  .pos-dialog :deep(.v-overlay__content) {
    width: 100vw;
    max-width: 100vw;
    height: 100dvh;
    max-height: 100dvh;
  }

  .insert-card {
    --inset: 0.875rem;
    border-radius: 0;
  }

  .insert-header, .insert-actions {
    padding-block: 0.625rem;
  }

  .insert-header h2 {
    font-size: 1rem;
  }

  .product-grid, .pos-workspace .pos-info {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    column-gap: 0.625rem;
  }

  .product {
    padding: 0.625rem;
    font-size: 0.875rem;
  }

  .product-price {
    gap: 0.25rem;
    font-size: 0.9375rem;
  }

  .pos-info:not(.is-edit) .pos-account {
    grid-column: auto;
  }

  .is-edit .pos-account, .pos-date, .pos-notes {
    grid-column: 1 / -1;
  }

  .insert-actions {
    gap: 0.5rem;
  }

  .bill-total {
    flex-direction: column;
    align-items: start;
    gap: 0;
    font-size: 0.8125rem;
  }

  .bill-total strong {
    font-size: 1.1875rem;
  }

  .insert-button {
    min-width: 0;
    padding-inline: 0.75rem;
  }
}

@media (max-width: 380px) {
  .product-price .v-icon {
    width: 1.5rem;
    height: 1.5rem;
  }

  .insert-button :deep(.v-btn__prepend) {
    display: none;
  }

  .insert-button {
    padding-inline: 0.5rem;
  }
}
</style>
