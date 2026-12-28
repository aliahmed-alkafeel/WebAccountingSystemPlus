<script setup lang="ts">
import { ref } from 'vue'
import { useDisplay } from 'vuetify'
import { useRoute } from 'vue-router'
import { hasPermission } from '@/services/permissionService'
import AppSidebar from '../components/shared/AppSidebar.vue'
import AppNavbar from '../components/shared/AppNavbar.vue'

const route = useRoute()
const { mobile } = useDisplay({ mobileBreakpoint: 'md' })
const drawer = ref(!mobile.value)
</script>

<template>
  <AppSidebar v-model="drawer" :mobile="mobile" />
  <AppNavbar v-model="drawer" :mobile="mobile" />

  <v-main class="workspace">
    <v-container class="workspace-content" fluid>
      <RouterView v-if="hasPermission(route.meta.permission)" />
      <v-alert v-else type="info" variant="tonal">
        {{ route.name === 'home' ? 'لا توجد صفحات متاحة لصلاحيات حسابك.' : 'ليست لديك صلاحية عرض هذه الصفحة.' }}
      </v-alert>
    </v-container>
  </v-main>
</template>

<style scoped>
.workspace {
  min-width: 0;
  background: rgb(var(--v-theme-background));
}

.workspace-content {
  --workspace-padding: clamp(0.625rem, 2vw, 1.5rem);
  padding: var(--workspace-padding);
}
</style>
