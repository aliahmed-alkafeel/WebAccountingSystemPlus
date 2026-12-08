import { payloadRules, type Rules } from './shared'

export const roleRules = {
  ...payloadRules,
  roleName: [['$required', 'اسم الدور مطلوب.']],
} satisfies Rules

export const createRoleRules = roleRules

export const updateRoleRules = {
  ...roleRules,
  id: [['$requiredGuid', 'معرّف الدور مطلوب.']],
} satisfies Rules
