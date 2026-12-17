import type { RuleGroup } from './aliases'

export const groupRules = {
  groupName: ['$required', ['$pattern', /\S/]],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
