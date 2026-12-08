import { pagedFilterRules, payloadRules, type Rules } from './shared'

export const currencyRules = {
  ...payloadRules,
  currencyName: [
    ['$required', 'اسم العملة مطلوب.'],
    ['$maxLength', 50, 'لا يمكن أن يتجاوز اسم العملة 50 حرفاً.'],
  ],
  currencySymbol: [
    ['$required', 'رمز العملة مطلوب.'],
    ['$maxLength', 10, 'لا يمكن أن يتجاوز رمز العملة 10 أحرف.'],
  ],
  currencyEqual: [
    ['$positive', 'يجب أن يكون معامل تحويل العملة أكبر من صفر.'],
    ['$decimal', [12, 6], 'يجب ألا يتجاوز معامل تحويل العملة 12 رقماً قبل الفاصلة و6 أرقام بعدها.'],
  ],
} satisfies Rules

export const createCurrencyRules = {
  ...currencyRules,
  currencyEqual: (form) => form.isMain === true ? [] : currencyRules.currencyEqual,
} satisfies Rules

export const updateCurrencyRules = {
  ...createCurrencyRules,
  id: [['$requiredGuid', 'معرّف العملة مطلوب.']],
} satisfies Rules

export const currencyFilterRules = pagedFilterRules
