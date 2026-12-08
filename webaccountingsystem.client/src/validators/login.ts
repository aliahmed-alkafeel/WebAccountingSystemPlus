import type { Rules } from './shared'

export const loginRules = {
  userName: [
    ['$required', 'اسم المستخدم مطلوب.'],
    ['$maxLength', 256, 'لا يمكن أن يتجاوز اسم المستخدم 256 حرفاً.'],
  ],
  password: [['$required', 'كلمة المرور مطلوبة.']],
} satisfies Rules
