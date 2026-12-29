import { ref } from 'vue'

const accessToken = ref<string | null>(
  localStorage.getItem('accessToken')
)

export function getAccessToken() {

  return accessToken.value
}

export function setAccessToken(token: string) {
  localStorage.setItem('accessToken', token)
  accessToken.value = token
}

export function clearAccessToken() {
  localStorage.removeItem('accessToken')
  accessToken.value = null
}

// let accessToken: string | null = null

// export function setAccessToken(token: string) {
//   accessToken = token
// }

// export function getAccessToken() {
//   return accessToken
// }

// export function clearAccessToken() {
//   accessToken = null
// }
