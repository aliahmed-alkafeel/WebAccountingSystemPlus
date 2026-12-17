import type { RuleGroup } from './aliases'

export const employeeRules = {
  firstName: ['$required', ['$pattern', /\S/], ['$maxLength', 100]],
  lastName: ['$required', ['$pattern', /\S/], ['$maxLength', 100]],
  groupGuid: ['$required', '$notEmptyGuid'],
  userName: [
    '$required',
    ['$maxLength', 256],
    ['$pattern', /^[a-zA-Z0-9._@+-]+$/, 'يُسمح في اسم المستخدم بالأحرف اللاتينية والأرقام والرموز . و _ و @ و + و - فقط.'],
  ],
  password: (mode: 'insert' | 'edit', password: string) =>
    mode === 'edit' && !password ? [] : [
      '$required',
      ['$minLength', 6],
      ['$pattern', /[0-9]/, 'يجب أن تحتوي كلمة المرور على رقم واحد على الأقل من 0 إلى 9.'],
    ],
  email: ['$required', ['$maxLength', 256], '$email'],
  phoneNumber: [
    '$required',
    ['$pattern', /^\+?[\p{Nd}() -]*\p{Nd}[\p{Nd}() -]*$/u, 'تنسيق رقم الهاتف غير صحيح.'],
  ],
  employeeStartingDate: ['$required'],
  employeeEndingDate: (start: string) => [
    ['$dateFrom', start, 'يجب ألا يسبق تاريخ انتهاء العمل تاريخ المباشرة.'],
  ],
  notes: [['$maxLength', 500]],
} satisfies RuleGroup
