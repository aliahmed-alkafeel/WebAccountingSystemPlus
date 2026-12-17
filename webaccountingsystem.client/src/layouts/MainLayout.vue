<script setup lang="ts">
import { useRoute } from 'vue-router'
import { hasPermission } from '@/services/permissionService'
import AppNavbar from '../components/shared/AppNavbar.vue'

const route = useRoute()
</script>

<template>
  <AppNavbar>
    <RouterView v-if="hasPermission(route.meta.permission)" />
    <v-alert v-else type="info" variant="tonal">
      {{ route.name === 'home' ? 'لا توجد صفحات متاحة لصلاحيات حسابك.' : 'ليست لديك صلاحية عرض هذه الصفحة.' }}
    </v-alert>
  </AppNavbar>
</template>
