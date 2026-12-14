import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '../layouts/MainLayout.vue'
import axios from 'axios'
import { getAccessToken } from '@/services/tokenService'
import { refreshToken } from '@/services/authService'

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
      component: MainLayout,
      children: [
        { path: '', redirect: { name: 'categories' } ,   meta: { requiresAuth: true } },
        {
          path: 'categories',
          name: 'categories',
          component: () => import('../pages/CategoriesView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'items',
          name: 'items',
          component: () => import('../pages/ItemsView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'currencies',
          name: 'currencies',
          component: () => import('../pages/CurrenciesView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'accounts',
          name: 'accounts',
          component: () => import('../pages/AccountsView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'bills',
          name: 'bills',
          component: () => import('../pages/BillsView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'vouchers',
          name: 'vouchers',
          component: () => import('../pages/VouchersView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'employees',
          name: 'employees',
          component: () => import('../pages/EmployeesView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'groups',
          name: 'groups',
          component: () => import('../pages/GroupsView.vue'),
          meta: { requiresAuth: true },
        },
      ],
    },
  ],
})

router.beforeEach(async to =>{
  if(!to.meta.requiresAuth) return true
  if(getAccessToken()) return true
  try{
    await refreshToken()
    return true
  }
  catch(error){
        if (
      axios.isAxiosError(error) &&
      error.response?.status === 401
    ) {
      return '/login'
    }

    throw error
  }
})

router.beforeEach((to) => {
  if (to.name === 'login' && getAccessToken()) {
    return { name: 'categories' }
  }
  return true
})
export default router
