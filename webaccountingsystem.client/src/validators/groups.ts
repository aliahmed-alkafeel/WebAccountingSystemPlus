import { groupRoleRules } from './groupRoles'
import { pagedFilterRules, payloadRules, type Rules } from './shared'

export const groupRules = {
  ...payloadRules,
  groupName: [['$required', 'اسم المجموعة مطلوب.']],
  groupRoles: [
    ['$collection', {
      rules: groupRoleRules,
      itemMessage: 'بيانات أدوار المجموعة مطلوبة لكل عنصر.',
    }, 'قائمة أدوار المجموعة مطلوبة.'],
  ],
} satisfies Rules

export const createGroupRules = groupRules

export const updateGroupRules = {
  ...groupRules,
  id: [['$requiredGuid', 'معرّف المجموعة مطلوب.']],
} satisfies Rules

export const groupFilterRules = pagedFilterRules
