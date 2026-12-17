import type { RuleGroup } from './aliases'

export const filterRules = {
  search: [['$pattern', /\S/, 'لا يمكن أن يقتصر البحث على مسافات.']],
  billType: [['$maxLength', 10]],
  voucherType: [['$maxLength', 20]],
  minAmount: ['$integer'],
  minPrice: ['$number', '$nonnegative'],
  maxPrice: (minPrice: unknown) => ['$number', '$nonnegative', ['$atLeast', minPrice]],
  toDate: (fromDate: unknown) => [['$dateFrom', fromDate]],
} satisfies RuleGroup
