import { pagedFilterRules, payloadRules, type Rules } from './shared'

export const categoryRules = {
  ...payloadRules,
  name: [
    ['$required', 'اسم التصنيف مطلوب.'],
    ['$maxLength', 200, 'لا يمكن أن يتجاوز اسم التصنيف 200 حرفاً.'],
  ],
} satisfies Rules

export const createCategoryRules = categoryRules

export const updateCategoryRules = {
  ...categoryRules,
} satisfies Rules

export const categoryFilterRules = pagedFilterRules
