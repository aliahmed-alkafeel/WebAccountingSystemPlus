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


export function getAccessToken() {
  return localStorage.getItem('accessToken')
}

export function setAccessToken(token: string) {
  localStorage.setItem('accessToken', token)
}

export function clearAccessToken() {
  localStorage.removeItem('accessToken')
}

