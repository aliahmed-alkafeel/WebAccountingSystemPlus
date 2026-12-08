import { payloadRules, type Rules } from './shared'

export const groupRoleRules = {
  roleGuid: [['$requiredGuid', 'معرّف الدور مطلوب.']],
} satisfies Rules

export const createGroupRoleRules = {
  ...payloadRules,
  ...groupRoleRules,
  groupGuid: [['$requiredGuid', 'معرّف المجموعة مطلوب.']],
} satisfies Rules

export const updateGroupRoleRules = {
  ...createGroupRoleRules,
  id: [['$requiredGuid', 'معرّف ارتباط المجموعة بالدور مطلوب.']],
} satisfies Rules
