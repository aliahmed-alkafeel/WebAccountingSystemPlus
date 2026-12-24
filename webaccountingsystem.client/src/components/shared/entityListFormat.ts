export function formatDate(value: unknown) {
  return typeof value === 'string' && value
    ? new Date(value).toLocaleString('ar-IQ-u-nu-latn', {
        dateStyle: 'short',
        timeStyle: 'short',
        hour12: true
      })
    : '—'
}

export function formatStatus(value: unknown, activeLabel = 'فعّال') {
  if (value === true) return activeLabel
  if (value === false) return `غير ${activeLabel}`
  return '—'
}
