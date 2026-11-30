import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '../layouts/MainLayout.vue'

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
        { path: '', redirect: { name: 'categories' } },
        { path: 'categories', name: 'categories', component: () => import('../pages/CategoriesView.vue') },
        { path: 'items', name: 'items', component: () => import('../pages/ItemsView.vue') },
        { path: 'currencies', name: 'currencies', component: () => import('../pages/CurrenciesView.vue') },
        { path: 'accounts', name: 'accounts', component: () => import('../pages/AccountsView.vue') },
        { path: 'bills', name: 'bills', component: () => import('../pages/BillsView.vue') },
        { path: 'vouchers', name: 'vouchers', component: () => import('../pages/VouchersView.vue') },
        { path: 'employees', name: 'employees', component: () => import('../pages/EmployeesView.vue') },
        { path: 'groups', name: 'groups', component: () => import('../pages/GroupsView.vue') },
      ],
    },
  ],
})

export default router
