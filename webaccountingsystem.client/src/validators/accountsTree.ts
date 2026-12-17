import type { RuleGroup } from './aliases'

export const accountRules = {
  accountCode: ['$required', ['$pattern', /\S/], ['$maxLength', 50]],
  accountName: ['$required', ['$pattern', /\S/], ['$maxLength', 200]],
  parentGuid: ['$notEmptyGuid'],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
