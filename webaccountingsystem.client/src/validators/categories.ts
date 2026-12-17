import type { RuleGroup } from './aliases'

export const categoryRules = {
  name: ['$required', ['$pattern', /\S/], ['$maxLength', 200]],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
