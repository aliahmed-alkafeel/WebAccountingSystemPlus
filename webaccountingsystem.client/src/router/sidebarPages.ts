import { computed } from 'vue'
import type { RouteRecordRaw } from 'vue-router'
import { hasPermission } from '@/services/permissionService'

export const sidebarPages = [
  {
    path: 'reports',
    name: 'reports',
    meta: { title: 'التقارير', icon: 'mdi-chart-box-outline', permission: 'عرض التقارير' },
    component: () => import('../pages/ReportsView.vue'),
  },
  {
    path: 'categories',
    name: 'categories',
    meta: { title: 'الأصناف', icon: 'mdi-shape-outline', permission: 'عرض الأصناف' },
    component: () => import('../pages/CategoriesView.vue'),
  },
  {
    path: 'items',
    name: 'items',
    meta: { title: 'المواد', icon: 'mdi-package-variant-closed', permission: 'عرض المواد' },
    component: () => import('../pages/ItemsView.vue'),
  },
  {
    path: 'currencies',
    name: 'currencies',
    meta: { title: 'العملات', icon: 'mdi-currency-usd', permission: 'عرض العملات' },
    component: () => import('../pages/CurrenciesView.vue'),
  },
  {
    path: 'accounts',
    name: 'accounts',
    meta: { title: 'شجرة الحسابات', icon: 'mdi-file-tree-outline', permission: 'عرض شجرة الحسابات' },
    component: () => import('../pages/AccountsView.vue'),
  },
  {
    path: 'bills',
    name: 'bills',
    meta: { title: 'الفواتير', icon: 'mdi-receipt-text-outline', permission: 'عرض الفواتير' },
    component: () => import('../pages/BillsView.vue'),
  },
  {
    path: 'bills/details',
    name: 'bill-details',
    meta: { title: 'تفاصيل الفواتير', icon: 'mdi-text-box-search-outline', permission: 'عرض الفواتير' },
    component: () => import('../pages/BillDetailsView.vue'),
  },
  {
    path: 'vouchers',
    name: 'vouchers',
    meta: { title: 'السندات', icon: 'mdi-file-document-outline', permission: 'عرض السندات' },
    component: () => import('../pages/VouchersView.vue'),
  },
  {
    path: 'employees',
    name: 'employees',
    meta: { title: 'الموظفون', icon: 'mdi-account-tie-outline', permission: 'عرض الموظفين' },
    component: () => import('../pages/EmployeesView.vue'),
  },
  {
    path: 'groups',
    name: 'groups',
    meta: { title: 'المجموعات', icon: 'mdi-account-group-outline', permission: 'عرض المجموعات' },
    component: () => import('../pages/GroupsView.vue'),
  },
] satisfies RouteRecordRaw[]

export const visiblePages = computed(() =>
  sidebarPages.filter(page => hasPermission(page.meta.permission)),
)

export const firstPage = computed(() => visiblePages.value[0]?.name ?? 'home')
