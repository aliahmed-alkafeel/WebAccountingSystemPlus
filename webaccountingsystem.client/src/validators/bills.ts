import type { RuleGroup } from './aliases'

export const billRules = {
  billType: ['$required'],
  date: ['$required'],
  accountTreeGuid: ['$required', '$notEmptyGuid'],
  currencyGuid: ['$required', '$notEmptyGuid'],
  currencyEqualValue: ['$required', '$number', '$positive'],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup

export const billItemRules = {
  itemGuid: ['$required', '$notEmptyGuid'],
  qty: ['$required', '$integer', '$positive'],
  price: ['$required', '$number', '$nonnegative'],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
