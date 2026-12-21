import { computed } from 'vue'
import { jwtDecode } from 'jwt-decode'
import { getAccessToken } from './tokenService'

type TokenClaims = {
  sub: string
  name: string
  fullName?: string
  group: string
  role?: string | string[]
  exp: number
}

export const claims = computed(() => {
  const token = getAccessToken()
  if (!token) return null
  try {
    return jwtDecode<TokenClaims>(token)
  } catch {
    return null
  }
})

export const permissions = computed(() => {
  const roles = claims.value?.role
  if (!roles) return []
  return Array.isArray(roles) ? roles : [roles]
})

export function hasPermission(permission: unknown): boolean {
  if (Array.isArray(permission)) return permission.some(name => permissions.value.includes(name))
  return typeof permission === 'string' && permissions.value.includes(permission)
}
