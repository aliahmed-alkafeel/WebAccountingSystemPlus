import { maxInt, pagedFilterRules, payloadRules, type Rules } from './shared'

export const createVoucherRules = {
  ...payloadRules,
  voucherType: [
    ['$required', 'نوع السند مطلوب.'],
    ['$maxLength', 20, 'لا يمكن أن يتجاوز نوع السند 20 حرفاً.'],
    ['$oneOf', ['سند قبض', 'سند صرف'], 'نوع السند غير صالح.'],
  ],
  accountTreeGuid: [
    ['$required', 'معرّف الحساب مطلوب.'],
    ['$optionalGuid', 'معرّف الحساب غير صالح.'],
  ],
  currencyGuid: [['$requiredGuid', 'معرّف العملة مطلوب.']],
  amount: [
    ['$required', 'مبلغ السند مطلوب.'],
    ['$integerRange', [1, maxInt], 'يجب أن يكون مبلغ السند عدداً صحيحاً بين 1 و2147483647.'],
  ],
} satisfies Rules

export const voucherRules = {
  ...createVoucherRules,
  accountTreeGuid: [['$requiredGuid', 'معرّف الحساب مطلوب.']],
  voucherNumber: [
    ['$required', 'رقم السند مطلوب.'],
    ['$maxLength', 50, 'لا يمكن أن يتجاوز رقم السند 50 حرفاً.'],
  ],
  currencyEqualValue: [
    ['$positive', 'يجب أن يكون سعر الصرف أكبر من صفر.'],
    ['$decimal', [12, 6], 'يجب ألا يتجاوز سعر الصرف 12 رقماً قبل الفاصلة و6 أرقام بعدها.'],
  ],
  date: [['$requiredDate', 'تاريخ السند']],
} satisfies Rules

export const updateVoucherRules = {
  ...voucherRules,
  id: [['$requiredGuid', 'معرّف السند مطلوب.']],
  accountTreeGuid: createVoucherRules.accountTreeGuid,
} satisfies Rules

export const voucherFilterRules = {
  ...pagedFilterRules,
  toDate: (form) => [
    ['$dateFrom', form.fromDate, 'يجب أن يكون تاريخ النهاية في نفس يوم تاريخ البداية أو بعده.'],
  ],
  minAmount: [['$optionalIntegerRange', [0, maxInt], 'يجب أن يكون الحد الأدنى للمبلغ عدداً صحيحاً بين 0 و2147483647.']],
} satisfies Rules
