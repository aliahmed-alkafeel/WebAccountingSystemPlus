import { maxInt, payloadRules, type Rules } from './shared'

export const billItemRules = {
  ...payloadRules,
  itemGuid: [['$requiredGuid', 'معرّف المادة مطلوب.']],
  qty: [['$integerRange', [1, maxInt], 'يجب أن تكون الكمية عدداً صحيحاً بين 1 و2147483647.']],
  price: [
    ['$required', 'سعر البند مطلوب.'],
    ['$nonnegative', 'لا يمكن أن يكون سعر البند سالباً.'],
    ['$decimal', [16, 2], 'يجب ألا يتجاوز سعر البند 16 رقماً قبل الفاصلة ورقمين بعدها.'],
  ],
} satisfies Rules

export const createBillItemRules = {
  ...billItemRules,
  billGuid: [['$requiredGuid', 'معرّف الفاتورة مطلوب.']],
} satisfies Rules

export const updateBillItemRules = {
  ...createBillItemRules,
  id: [['$requiredGuid', 'معرّف بند الفاتورة مطلوب.']],
} satisfies Rules
