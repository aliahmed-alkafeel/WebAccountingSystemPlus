import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '../layouts/MainLayout.vue'
import axios from 'axios'
import { clearAccessToken, getAccessToken } from '@/services/tokenService'
import { refreshToken } from '@/services/authService'
import { claims, hasPermission } from '@/services/permissionService'
import { firstPage, sidebarPages } from './sidebarPages'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/login',
      alias: '/sign-in',
      name: 'login',
      component: () => import('../pages/LoginView.vue'),
    },
    {
      path: '/',
      name: 'home',
      component: MainLayout,
      meta: { requiresAuth: true },
      children: sidebarPages,
    },
  ],
})

router.beforeEach(async to => {
  if (to.name === 'login' && getAccessToken()) return { name: 'home' }
  if (!to.meta.requiresAuth) return true

  if (!claims.value?.exp || claims.value.exp * 1000 <= Date.now()) {
    try {
      await refreshToken()
    } catch (error) {
      if (axios.isAxiosError(error) && error.response?.status === 401) {
        clearAccessToken()
        return { name: 'login' }
      }
      throw error
    }
  }

  if (hasPermission(to.meta.permission)) return true

  return to.name === firstPage.value ? true : { name: firstPage.value }
})
export default router
