import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '../layouts/MainLayout.vue'
import axios from 'axios'
import { clearAccessToken, getAccessToken } from '@/services/tokenService'
import { refreshToken } from '@/services/authService'
import { claims, hasPermission } from '@/services/permissionService'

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
      children: [
        {
          path: 'reports',
          name: 'reports',
          meta: { permission: ['عرض الفواتير', 'عرض السندات'] },
          component: () => import('../pages/ReportsView.vue'),
        },
        {
          path: 'categories',
          name: 'categories',
          meta: { permission: 'عرض الأصناف' },
          component: () => import('../pages/CategoriesView.vue'),
        },
        {
          path: 'items',
          name: 'items',
          meta: { permission: 'عرض المواد' },
          component: () => import('../pages/ItemsView.vue'),
        },
        {
          path: 'currencies',
          name: 'currencies',
          meta: { permission: 'عرض العملات' },
          component: () => import('../pages/CurrenciesView.vue'),
        },
        {
          path: 'accounts',
          name: 'accounts',
          meta: { permission: 'عرض شجرة الحسابات' },
          component: () => import('../pages/AccountsView.vue'),
        },
        {
          path: 'bills',
          name: 'bills',
          meta: { permission: 'عرض الفواتير' },
          component: () => import('../pages/BillsView.vue'),
        },
        {
          path: 'vouchers',
          name: 'vouchers',
          meta: { permission: 'عرض السندات' },
          component: () => import('../pages/VouchersView.vue'),
        },
        {
          path: 'employees',
          name: 'employees',
          meta: { permission: 'عرض الموظفين' },
          component: () => import('../pages/EmployeesView.vue'),
        },
        {
          path: 'groups',
          name: 'groups',
          meta: { permission: 'عرض المجموعات' },
          component: () => import('../pages/GroupsView.vue'),
        },
      ],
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

  const firstPage = router.getRoutes().find(route => hasPermission(route.meta.permission))
  if (firstPage) return firstPage.path
  return to.name === 'home' ? true : { name: 'home' }
})
export default router
