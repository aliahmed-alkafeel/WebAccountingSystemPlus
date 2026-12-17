import type { RuleGroup } from './aliases'

export const loginRules = {
  username: ['$required', ['$maxLength', 256]],
  password: ['$required', ['$pattern', /\S/, 'كلمة المرور مطلوبة.']],
} satisfies RuleGroup
