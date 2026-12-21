<script setup lang="ts">
import { ref, watch } from 'vue'
import { useEntityOptions } from '@/composables/useEntityOptions'
const groups = new Map<string, ProductGroup>()
const open = defineModel<boolean>({ required: true })

type BillData = {
  accountTreeGuid: string | null
  currencyGuid: string | null
  currencyEqualValue: number
  date: string
  notes: string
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
  data: BillData
}>()

const emit = defineEmits<{ open: []; saved: [] }>()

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

const products = useEntityOptions<Product>(
  '/api/items',
  'عرض الأصناف'
)
const accounts = useEntityOptions(
  '/api/accounts',
  'عرض شجرة الحسابات'
)
const currencies = useEntityOptions<{
  id: string
  currencyEqual: number
}>('/api/currencies', 'عرض العملات')

function selectCurrency(id: string | null){
  props.data.currencyEqualValue = currencies.options.items.find(C.id === id)?.currencyEqual ?? 1
}
const groupedProducts = computed(() => {
  const groups = new Map<string, ProductGroup>()

  for (const product of products.options.items) {
    if (!product.isActive) continue

    const id = product.category?.id ?? 'uncategorized'

    const group: ProductGroup = groups.get(id) ?? {
      id,
      name: product.category?.name ?? 'بدون فئة',
      items: [],
    }

    group.items.push(product)
    groups.set(id, group)
  }

  return Array.from(groups.values())
})
watch(open, active => {
  if (active) {
    emit('open')
    accounts.load()
    currencies.load()
    products.load()
  }
})
</script>

<template>
  <v-dialog
    v-model="open"
    width="96vw"
    max-width="96vw"
    height="94vh"
    persistent
  >
    <v-form class="h-100" :disabled="saving" @submit.prevent>
      <v-card class="insert-card h-100">

        <!-- عنوان النافذة -->
        <header class="insert-header">

          <v-avatar color="primary" rounded="lg" size="44">
            <v-icon
              :icon="mode === 'edit' ? 'mdi-pencil-outline' : 'mdi-file-plus-outline'"
              size="25"
            />
          </v-avatar>

          <h2>
            {{ title ?? `${mode === 'edit' ? 'تعديل' : 'إضافة'} ${type}` }}
          </h2>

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

        <v-defaults-provider :defaults="defaults">

          <v-card-text class="pos-content">

            <!-- المنتجات والبحث -->
            <v-card variant="outlined" class="pos-panel">

              <v-card-text class="flex-grow-0">
                <v-text-field
                  label="البحث بالاسم أو الباركود"
                  prepend-inner-icon="mdi-magnify"
                />
              </v-card-text>

<v-card-text class="pos-scroll">

  <v-progress-linear
    v-if="products.options.loading"
    color="primary"
    indeterminate
  />

  <div
    v-for="group in groupedProducts"
    :key="group.id"
    class="mb-4"
  >

    <h3 class="mb-3">{{ group.name }}</h3>

    <v-row dense>

      <v-col
        v-for="product in group.items"
        :key="product.id"
        cols="6"
        lg="4"
      >

        <v-card variant="outlined" class="h-100">

          <v-card-text>
            <div class="font-weight-medium">
              {{ product.name }}
            </div>

            <div>
              السعر: {{ product.price }}
            </div>

            <div class="text-medium-emphasis">
              المخزون: {{ product.stockQuantity ?? 'غير متاح' }}
            </div>
          </v-card-text>

        </v-card>

      </v-col>

    </v-row>

  </div>

</v-card-text>

            </v-card>

            <!-- سلة الفاتورة -->
            <v-card variant="outlined" class="pos-panel">

              <v-card-title>سلة الفاتورة</v-card-title>

              <v-card-text class="pos-scroll">
                <!-- المنتجات المضافة إلى السلة -->
              </v-card-text>

            </v-card>

          </v-card-text>

          <v-divider />

          <!-- معلومات الفاتورة -->
   <v-card-text class="pos-info">

  <v-autocomplete
    v-model="data.accountTreeGuid"
    v-bind="accounts.options"
    item-title="accountName"
    label="الحساب المحاسبي"
  />

  <v-select
    v-model="data.currencyGuid"
    v-bind="currencies.options"
    item-title="currencyName"
    label="العملة"
    @update:model-value="selectCurrency"
  />

  <v-text-field
    v-model.number="data.currencyEqualValue"
    label="سعر الصرف"
    type="number"
  />

  <v-text-field
    v-model="data.date"
    label="التاريخ"
    type="date"
  />

  <v-text-field
    v-model="data.notes"
    label="الملاحظات"
    class="pos-notes"
  />

</v-card-text>
        </v-defaults-provider>

        <!-- الإجمالي والأزرار -->
        <v-card-actions class="insert-actions">

          <strong>الإجمالي: 0</strong>

          <v-spacer />

          <v-btn
            type="button"
            class="insert-button"
            variant="outlined"
            :disabled="saving"
            @click="open = false"
          >
            إغلاق
          </v-btn>

          <v-btn
            type="submit"
            class="insert-button"
            color="primary"
            variant="flat"
            prepend-icon="mdi-check"
            disabled
          >
            حفظ
          </v-btn>

        </v-card-actions>

      </v-card>
    </v-form>
  </v-dialog>
</template>

<style scoped src="../shared/entityDialog.css"></style>

<style scoped>
.insert-card {
  overflow: hidden;
}

.insert-header {
  flex-shrink: 0;
}

.pos-content,
.pos-info {
  display: grid;
  gap: 1rem;
}

.pos-content {
  grid-template-columns: repeat(2, minmax(0, 1fr));
  overflow: hidden;
}

.pos-panel {
  display: flex;
  flex-direction: column;
}

.pos-scroll {
  overflow-y: auto;
  scrollbar-width: thin;
}

.pos-info {
  grid-template-columns: repeat(5, minmax(0, 1fr));
  flex: none;
}

@media (max-width: 959px) {
  .pos-content {
    grid-template-columns: minmax(0, 1fr);
    grid-template-rows: repeat(2, minmax(0, 1fr));
  }

  .pos-info {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    max-height: 36vh;
    overflow-y: auto;
  }

  .pos-notes {
    grid-column: 1 / -1;
  }
}
</style>
