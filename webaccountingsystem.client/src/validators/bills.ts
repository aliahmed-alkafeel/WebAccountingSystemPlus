import { billItemRules } from './billItems'
import { maxInt, pagedFilterRules, payloadRules, type Rules } from './shared'

export const createBillRules = {
  ...payloadRules,
  billType: [
    ['$required', 'نوع الفاتورة مطلوب.'],
    ['$maxLength', 10, 'لا يمكن أن يتجاوز نوع الفاتورة 10 أحرف.'],
    ['$oneOf', ['شراء', 'بيع'], 'نوع الفاتورة غير صالح.'],
  ],
  accountTreeGuid: [['$requiredGuid', 'معرّف الحساب مطلوب.']],
  currencyGuid: [['$requiredGuid', 'معرّف العملة مطلوب.']],
  date: [['$requiredDate', 'تاريخ الفاتورة']],
  billItems: [
    ['$collection', {
      rules: billItemRules,
      itemMessage: 'بيانات بنود الفاتورة مطلوبة لكل عنصر.',
    }, 'قائمة بنود الفاتورة مطلوبة.'],
  ],
} satisfies Rules

export const billRules = {
  ...createBillRules,
  billNumber: [['$integerRange', [1, maxInt], 'يجب أن يكون رقم الفاتورة أكبر من صفر.']],
  currencyEqualValue: [
    ['$positive', 'يجب أن يكون سعر الصرف أكبر من صفر.'],
    ['$decimal', [12, 6], 'يجب ألا يتجاوز سعر الصرف 12 رقماً قبل الفاصلة و6 أرقام بعدها.'],
  ],
} satisfies Rules

export const updateBillRules = {
  ...billRules,
  id: [['$requiredGuid', 'معرّف الفاتورة مطلوب.']],
  billItems: [
    ...billRules.billItems,
    ['$uniqueSavedIds', 'لا يمكن تكرار معرّف بند محفوظ في الفاتورة.'],
  ],
} satisfies Rules

export const billFilterRules = {
  ...pagedFilterRules,
  toDate: (form) => [
    ['$dateFrom', form.fromDate, 'يجب أن يكون تاريخ النهاية في نفس يوم تاريخ البداية أو بعده.'],
  ],
} satisfies Rules
