import type { RuleGroup } from './aliases'

export const voucherRules = {
  voucherType: ['$required'],
  date: ['$required'],
  accountTreeGuid: ['$required', '$notEmptyGuid'],
  amount: ['$required', '$integer', '$positive'],
  currencyGuid: ['$required', '$notEmptyGuid'],
  currencyEqualValue: ['$required', '$number', '$positive'],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
