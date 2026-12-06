export function formatDate(value: unknown) {
  return typeof value === 'string' && value ? value.slice(0, 10) : '—'
}

export function formatStatus(value: unknown) {
  if (value === true) return 'فعّال'
  if (value === false) return 'غير فعّال'
  return '—'
}
