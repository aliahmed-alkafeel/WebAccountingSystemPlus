import type { Rules } from './shared'

type Check = (value: unknown) => true | string
type Bounds = readonly [minimum: number, maximum: number]

const emptyGuid = '00000000-0000-0000-0000-000000000000'
const guidPattern = /^[\da-f]{8}-(?:[\da-f]{4}-){3}[\da-f]{12}$/i

function isBlank(value: unknown): boolean {
  return value == null || (typeof value === 'string' && value.trim() === '')
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !Array.isArray(value)
}

function isGuid(value: unknown): boolean {
  return typeof value === 'string' && value !== emptyGuid && guidPattern.test(value)
}

type Decimal = {
  sign: -1 | 0 | 1
  digits: string
  point: number
}

function decimal(value: unknown): Decimal | undefined {
  if (typeof value !== 'number' && typeof value !== 'string') return

  // Keep the input digits to avoid rounding money when checking its scale.
  const match = /^([+-]?)(?=\d|\.\d)(\d*)(?:\.(\d*))?(?:e([+-]?\d+))?$/i.exec(String(value).trim())
  if (!match) return

  const whole = match[2] ?? ''
  const raw = whole + (match[3] ?? '')
  const significant = raw.replace(/^0+/, '')
  const exponent = Number(match[4] ?? 0)
  if (!Number.isSafeInteger(exponent)) return
  if (!significant) return { sign: 0, digits: '0', point: 1 }

  return {
    sign: match[1] === '-' ? -1 : 1,
    digits: significant.replace(/0+$/, ''),
    point: whole.length + exponent - (raw.length - significant.length),
  }
}

function compare(left: Decimal, right: Decimal): number {
  if (left.sign !== right.sign) return left.sign - right.sign
  if (left.sign === 0) return 0
  if (left.point !== right.point) return left.sign * Math.sign(left.point - right.point)
  if (left.digits === right.digits) return 0
  return left.sign * (left.digits > right.digits ? 1 : -1)
}

function inRange(value: Decimal, bounds: Bounds): boolean {
  const minimum = decimal(bounds[0])
  const maximum = decimal(bounds[1])
  return minimum !== undefined && maximum !== undefined &&
    compare(value, minimum) >= 0 && compare(value, maximum) <= 0
}

function day(value: unknown): string | undefined {
  if (value instanceof Date && Number.isFinite(value.getTime())) {
    const year = String(value.getFullYear()).padStart(4, '0')
    const month = String(value.getMonth() + 1).padStart(2, '0')
    const date = String(value.getDate()).padStart(2, '0')
    return year + '-' + month + '-' + date
  }

  if (typeof value !== 'string' || !/^\d{4}-\d{2}-\d{2}(?:$|T)/.test(value)) return
  const date = value.slice(0, 10)
  const parsedDay = new Date(date + 'T00:00:00Z')
  if (Number.isFinite(Date.parse(value)) &&
      Number.isFinite(parsedDay.getTime()) &&
      parsedDay.toISOString().slice(0, 10) === date) return date
}

function validateNested(values: Record<string, unknown>, rules: Rules): true | string {
  for (const [field, definition] of Object.entries(rules)) {
    const fieldRules = typeof definition === 'function' ? definition(values) : definition
    for (const [alias, argument, message] of fieldRules) {
      const name = alias.slice(1) as keyof typeof validationAliases
      const builder = validationAliases[name] as (argument: unknown, message?: string) => Check
      const result = builder(argument, message)(values[field])
      if (result !== true) return result
    }
  }
  return true
}

export const validationAliases = {
  required: (message = 'هذا الحقل مطلوب.'): Check => (value) => !isBlank(value) || message,
  maxLength: (max: number, message = 'القيمة تتجاوز الطول المسموح به.'): Check => (value) =>
    value == null || (typeof value === 'string' && value.length <= max) || message,
  email: (message = 'تنسيق البريد الإلكتروني غير صحيح.'): Check => (value) => {
    if (isBlank(value)) return true
    if (typeof value !== 'string') return message

    // Match FluentValidation's default EmailAddress check.
    const at = value.indexOf('@')
    return (at > 0 && at < value.length - 1) || message
  },
  trimmedMaxLength: (max: number, message: string): Check => (value) =>
    isBlank(value) || (typeof value === 'string' && value.trim().length <= max) || message,
  requiredGuid: (message: string): Check => (value) => isGuid(value) || message,
  optionalGuid: (message: string): Check => (value) => isBlank(value) || isGuid(value) || message,
  differentGuid: (other: unknown, message: string): Check => (value) =>
    typeof value !== 'string' || isBlank(value) || typeof other !== 'string' ||
    other === emptyGuid || value.toLowerCase() !== other.toLowerCase() || message,
  oneOf: (options: readonly string[], message: string): Check => (value) =>
    isBlank(value) || (typeof value === 'string' && options.includes(value)) || message,
  positive: (message: string): Check => (value) => decimal(value)?.sign === 1 || message,
  nonnegative: (message: string): Check => (value) => {
    if (isBlank(value)) return true
    const number = decimal(value)
    return (number !== undefined && number.sign >= 0) || message
  },
  decimal: ([integerDigits, scale]: Bounds, message: string): Check => (value) => {
    if (isBlank(value)) return true
    const number = decimal(value)
    return (number !== undefined && number.point <= integerDigits &&
      number.digits.length - number.point <= scale) || message
  },
  integerRange: (bounds: Bounds, message: string): Check => (value) => {
    const number = decimal(value)
    return (number !== undefined && number.digits.length <= number.point &&
      inRange(number, bounds)) || message
  },
  optionalIntegerRange: (bounds: Bounds, message: string): Check => (value) =>
    isBlank(value) || validationAliases.integerRange(bounds, message)(value),
  atLeast: (other: unknown, message: string): Check => (value) => {
    const minimum = decimal(other)
    const actual = decimal(value)
    return !minimum || !actual || compare(actual, minimum) >= 0 || message
  },
  requiredDate: (label: string): Check => (value) => {
    if (isBlank(value)) return label + ' مطلوب.'
    const date = day(value)
    if (!date || date < '0001-01-01' || date > '9999-12-31') return label + ' غير صالح.'
    if (date !== '0001-01-01') return true

    const time = value instanceof Date
      ? value.getHours() + value.getMinutes() + value.getSeconds() + value.getMilliseconds()
      : Number(/[1-9]/.test(String(value).slice(11).split(/[Z+-]/)[0] ?? ''))
    return time > 0 || label + ' مطلوب.'
  },
  dateFrom: (start: unknown, message: string): Check => (value) => {
    if (isBlank(value)) return true
    const end = day(value)
    if (!end) return 'تاريخ النهاية غير صالح.'
    if (isBlank(start)) return true
    const beginning = day(start)
    return (beginning !== undefined && end >= beginning) || message
  },
  collection: ({ rules, itemMessage }: { rules: Rules; itemMessage: string }, message: string): Check =>
    (value) => {
      if (!Array.isArray(value)) return message
      for (const item of value) {
        if (!isRecord(item)) return itemMessage
        const result = validateNested(item, rules)
        if (result !== true) return result
      }
      return true
    },
  uniqueSavedIds: (message: string): Check => (value) => {
    if (!Array.isArray(value)) return true

    const ids = new Set<string>()
    for (const item of value) {
      if (!isRecord(item) || typeof item.id !== 'string' || isBlank(item.id) || item.id === emptyGuid) {
        continue
      }
      const id = item.id.toLowerCase()
      if (ids.has(id)) return message
      ids.add(id)
    }
    return true
  },
  object: (message: string): Check => (value) => isRecord(value) || message,
  nested: (rules: Rules, message: string): Check => (value) =>
    isRecord(value) ? validateNested(value, rules) : message,
}
