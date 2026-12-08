import { pagedFilterRules, payloadRules, type Rules } from './shared'

export const employeeRules = {
  ...payloadRules,
  groupGuid: [['$requiredGuid', 'معرّف المجموعة مطلوب.']],
  firstName: [
    ['$required', 'الاسم الأول مطلوب.'],
    ['$maxLength', 100, 'لا يمكن أن يتجاوز الاسم الأول 100 حرف.'],
  ],
  lastName: [
    ['$required', 'الاسم الأخير مطلوب.'],
    ['$maxLength', 100, 'لا يمكن أن يتجاوز الاسم الأخير 100 حرف.'],
  ],
  email: [
    ['$required', 'البريد الإلكتروني مطلوب.'],
    ['$maxLength', 256, 'لا يمكن أن يتجاوز البريد الإلكتروني 256 حرفاً.'],
    ['$email', 'تنسيق البريد الإلكتروني غير صحيح.'],
  ],
  userName: [
    ['$required', 'اسم المستخدم مطلوب.'],
    ['$maxLength', 256, 'لا يمكن أن يتجاوز اسم المستخدم 256 حرفاً.'],
    ['$pattern', /^[a-zA-Z0-9._@+-]+$/, 'يُسمح في اسم المستخدم بالأحرف اللاتينية والأرقام والرموز . و _ و @ و + و - فقط.'],
  ],
  phoneNumber: [
    ['$required', 'رقم الهاتف مطلوب.'],
    ['$pattern', /^\+?[\p{Nd}() -]*\p{Nd}[\p{Nd}() -]*$/u, 'تنسيق رقم الهاتف غير صحيح.'],
  ],
  employeeStartingDate: [['$requiredDate', 'تاريخ بدء العمل']],
  employeeEndingDate: (form) => [
    ['$dateFrom', form.employeeStartingDate, 'يجب أن يكون تاريخ انتهاء العمل في نفس يوم بدء العمل أو بعده.'],
  ],
} satisfies Rules

export const createEmployeeRules = {
  ...employeeRules,
  password: [
    ['$required', 'كلمة المرور مطلوبة.'],
    ['$minLength', 6, 'يجب ألا تقل كلمة المرور عن 6 أحرف.'],
    ['$pattern', /[0-9]/, 'يجب أن تحتوي كلمة المرور على رقم واحد على الأقل من 0 إلى 9.'],
  ],
} satisfies Rules

export const updateEmployeeRules = {
  ...employeeRules,
  id: [['$requiredGuid', 'معرّف الموظف مطلوب.']],
} satisfies Rules

export const employeeFilterRules = pagedFilterRules
