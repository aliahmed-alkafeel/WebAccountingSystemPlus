import type { RuleGroup } from './aliases'

export const currencyRules = {
  currencyName: ['$required', ['$pattern', /\S/], ['$maxLength', 50]],
  currencySymbol: ['$required', ['$pattern', /\S/], ['$maxLength', 10]],
  currencyEqual: (isMain: boolean) => isMain ? [] : ['$required', '$number', '$positive'],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
