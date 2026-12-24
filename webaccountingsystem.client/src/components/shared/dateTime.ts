export function toLocalDateTimeInput(date: Date) {
  const localDateTime = new Date(date.getTime() - date.getTimezoneOffset() * 60_000)
  return localDateTime.toISOString().slice(0, 16)
}
