type FieldRules = [name: string, option: unknown, message?: string][]

export type Rules = Record<string, FieldRules | ((form: Record<string, unknown>) => FieldRules)>

export const maxInt = 2_147_483_647

export const payloadRules = {
  notes: [['$maxLength', 500, 'لا يمكن أن تتجاوز الملاحظات 500 حرف.']],
} satisfies Rules

export const pagedFilterRules = {
  page: [['$integerRange', [1, maxInt], 'يجب أن يكون رقم الصفحة أكبر من صفر.']],
  pageSize: [['$integerRange', [1, 1000], 'يجب أن يكون حجم الصفحة بين 1 و1000.']],
} satisfies Rules
