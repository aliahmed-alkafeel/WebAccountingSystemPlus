import { isAxiosError } from 'axios'

export function entityError(cause: unknown, fallback: string) {
  if (!isAxiosError(cause)) return fallback
  const { data, status } = cause.response ?? {}
  if (status === 403) return 'ليست لديك صلاحية تنفيذ هذه العملية.'
  if (status === 404) return 'السجل المطلوب غير موجود.'

  const messages = Object.values(data?.errors ?? {}).flat().join(' ')
  const message = messages || data?.message || data?.Message
  return typeof message === 'string' && /[\u0600-\u06ff]/.test(message) ? message : fallback
}
