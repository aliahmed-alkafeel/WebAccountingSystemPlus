import type { VTextField } from 'vuetify/components'

type InputRules = VTextField['$props']['rules']
export type RuleGroup = Record<string, InputRules | ((...args: never[]) => InputRules)>

export const validationAliases = {
  positive: () => (value: unknown) => {
    const number = Number(value)
    return (Number.isFinite(number) && number > 0) || 'يجب أن تكون القيمة أكبر من صفر.'
  },

  nonnegative: () => (value: unknown) => {
    const number = Number(value)
    return (Number.isFinite(number) && number >= 0) || 'يجب أن تكون القيمة صفراً أو أكبر.'
  },

  notEmptyGuid: () => (value: unknown) =>
    value !== '00000000-0000-0000-0000-000000000000' || 'يرجى اختيار قيمة صالحة.',

  atLeast: (min: unknown) => (value: unknown) =>
    min == null || value == null || value === '' || Number(value) >= Number(min) ||
    'يجب ألا يقل الحد الأقصى للسعر عن الحد الأدنى.',

  dateFrom: (start?: string, message = 'يجب ألا يسبق تاريخ النهاية تاريخ البداية.') => (end?: string) =>
    !start || !end || end >= start || message,
}
