import type { RuleGroup } from './aliases'

export const itemRules = {
  barcode: ['$required', ['$pattern', /\S/], ['$maxLength', 200]],
  name: ['$required', ['$pattern', /\S/], ['$maxLength', 200]],
  categoryGuid: ['$required', '$notEmptyGuid'],
  price: ['$required', '$number', '$nonnegative'],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
