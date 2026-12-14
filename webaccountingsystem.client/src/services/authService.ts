import axios from 'axios'

import {
  setAccessToken,
  clearAccessToken
} from './tokenService'

import type {LoginDto} from "../types/auth"


const authUrl = '/api/authentication/login'
const refreshPath = '/api/token/refresh'
const authApi = axios.create({
  withCredentials: true
})
let refreshPromise: Promise<string> | null = null

export async function login(loginModel:LoginDto) {
  const response = await authApi.post(authUrl, loginModel)
  setAccessToken(response.data.accessToken)
}

export function refreshToken() : Promise<string> {
  if(!refreshPromise){
    refreshPromise = authApi.post(refreshPath).then(Response => {
      const token = Response.data.accessToken
      setAccessToken(token)
      return token
    })
    .finally(() => refreshPromise = null)
  }
  return refreshPromise
}

export async function logout() {
  if (refreshPromise) {
    await refreshPromise.catch(() => {})
  }

  await authApi.post('/api/authentication/logout')

  clearAccessToken()
}
