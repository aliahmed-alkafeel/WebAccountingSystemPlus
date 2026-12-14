import axios from 'axios'

import type { InternalAxiosRequestConfig } from 'axios'

import {
  getAccessToken,
  clearAccessToken
} from './tokenService'

import { refreshToken } from './authService'

type RetryConfig = InternalAxiosRequestConfig & {
  _retry?: boolean
}

const api = axios.create()

api.interceptors.request.use(config => {
  const token = getAccessToken()

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  } else {
    config.headers.delete('Authorization')
  }
  return config
})

api.interceptors.response.use(
  response => response,

  async error => {
    const originalRequest = error.config as RetryConfig | undefined

    if (
      error.response?.status !== 401 ||
      !originalRequest ||
      originalRequest._retry
    ) {
      return Promise.reject(error)
    }

    originalRequest._retry = true

    try {
      await refreshToken()
    } catch (refreshError) {
      if (
        axios.isAxiosError(refreshError) &&
        refreshError.response?.status === 401
      ) {
        clearAccessToken()

        window.location.replace('/login')
      }

      return Promise.reject(refreshError)
    }
    return api(originalRequest)
  }
)

export default api
