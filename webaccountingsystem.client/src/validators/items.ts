import { pagedFilterRules, payloadRules, type Rules } from './shared'

const itemFields = {
  ...payloadRules,
  categoryGuid: [['$requiredGuid', 'معرّف التصنيف مطلوب.']],
  name: [
    ['$required', 'اسم المادة مطلوب.'],
    ['$maxLength', 200, 'لا يمكن أن يتجاوز اسم المادة 200 حرفاً.'],
  ],
  price: [
    ['$required', 'سعر المادة مطلوب.'],
    ['$nonnegative', 'لا يمكن أن يكون سعر المادة سالباً.'],
    ['$decimal', [16, 2], 'يجب ألا يتجاوز سعر المادة 16 رقماً قبل الفاصلة ورقمين بعدها.'],
  ],
} satisfies Rules

export const itemRules = {
  ...itemFields,
  code: [['$required', 'رمز المادة مطلوب.']],
} satisfies Rules

export const createItemRules = itemFields

export const updateItemRules = {
  ...createItemRules,
  id: [['$requiredGuid', 'معرّف المادة مطلوب.']],
} satisfies Rules

export const itemFilterRules = {
  ...pagedFilterRules,
  categoryId: [['$optionalGuid', 'معرّف التصنيف غير صالح.']],
  minPrice: [['$nonnegative', 'لا يمكن أن يكون الحد الأدنى للسعر سالباً.']],
  maxPrice: (form) => [
    ['$nonnegative', 'لا يمكن أن يكون الحد الأقصى للسعر سالباً.'],
    ['$atLeast', form.minPrice, 'يجب ألا يقل الحد الأقصى للسعر عن الحد الأدنى.'],
  ],
} satisfies Rules

export const itemsPageRules = {
  items: [['$object', 'صفحة المواد مطلوبة.']],
  filter: [['$nested', itemFilterRules, 'فلاتر المواد مطلوبة.']],
} satisfies Rules
