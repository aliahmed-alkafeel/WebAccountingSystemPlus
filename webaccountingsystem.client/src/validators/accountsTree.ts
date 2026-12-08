import { pagedFilterRules, payloadRules, type Rules } from './shared'

export const accountsTreeRules = {
  ...payloadRules,
  accountCode: [
    ['$required', 'رمز الحساب مطلوب.'],
    ['$maxLength', 50, 'لا يمكن أن يتجاوز رمز الحساب 50 حرفاً.'],
  ],
  accountName: [
    ['$required', 'اسم الحساب مطلوب.'],
    ['$maxLength', 200, 'لا يمكن أن يتجاوز اسم الحساب 200 حرفاً.'],
  ],
  parentGuid: [['$optionalGuid', 'معرّف الحساب الأب غير صالح.']],
} satisfies Rules

export const createAccountsTreeRules = accountsTreeRules

export const updateAccountsTreeRules = {
  ...accountsTreeRules,
  id: [['$requiredGuid', 'معرّف الحساب مطلوب.']],
  parentGuid: (form) => [
    ...accountsTreeRules.parentGuid,
    ['$differentGuid', form.id, 'لا يمكن أن يكون الحساب أباً لنفسه.'],
  ],
} satisfies Rules

export const accountsTreeFilterRules = pagedFilterRules
