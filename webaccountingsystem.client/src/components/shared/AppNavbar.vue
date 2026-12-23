<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useDisplay } from 'vuetify'
import api from '@/services/api'
import { logout } from '../../services/authService'
import { claims, hasPermission } from '@/services/permissionService'
import { useRouter } from 'vue-router'
import { firstPage, visiblePages } from '@/router/sidebarPages'
import { toast } from 'vue3-toastify'
import ConfirmDialog from './ConfirmDialog.vue'

const router = useRouter()
const { mobile } = useDisplay({ mobileBreakpoint: 'md' })
const drawer = ref(!mobile.value)
const rail = ref(false)
const collapsed = computed(() => !mobile.value && rail.value)
const logoutOpen = ref(false)
const loggingOut = ref(false)
const employeeName = ref('')
const fullName = computed(() => claims.value?.fullName || employeeName.value)

onMounted(async () => {
  const user = claims.value
  if (!user?.sub || user.fullName || !hasPermission('عرض الموظفين')) return

  const employee = await api.get<{ fullName: string }>(`/api/employees/${user.sub}`).catch(() => null)
  employeeName.value = employee?.data.fullName ?? ''
})

async function handleLogout() {
  if (loggingOut.value) return
  loggingOut.value = true
  try {
    await logout()
    logoutOpen.value = false
    await router.replace({ name: 'login' })
    toast.success('تم تسجيل الخروج بنجاح.')
  } catch {
    toast.error('تعذّر تسجيل الخروج. يرجى المحاولة مرة أخرى.')
  } finally {
    loggingOut.value = false
  }
}

function closeOnMobile() {
  if (mobile.value) drawer.value = false
}
</script>

<template>
  <v-app-bar v-if="mobile" color="navigation" density="compact" elevation="0">
    <v-app-bar-nav-icon
      aria-label="فتح أو إغلاق قائمة التنقل"
      aria-controls="app-sidebar"
      :aria-expanded="drawer"
      @click="drawer = !drawer"
    />
    <v-app-bar-title>
      <RouterLink class="sidebar-brand" :to="{ name: firstPage }" aria-label="المحاسب، الصفحة الرئيسية" @click="closeOnMobile">
        <span class="sidebar-mark" aria-hidden="true">
          <v-icon icon="mdi-finance" size="24" />
        </span>
        <span class="sidebar-title">المحاسب</span>
      </RouterLink>
    </v-app-bar-title>
  </v-app-bar>

  <v-navigation-drawer
    id="app-sidebar"
    v-model="drawer"
    aria-label="القائمة الرئيسية"
    color="navigation"
    location="right"
    mobile-breakpoint="md"
    :permanent="!mobile"
    :rail="collapsed"
  >
    <template #prepend>
      <div
        v-if="!mobile"
        class="d-flex ga-2 px-2 py-3"
        :class="collapsed ? 'flex-column align-center' : 'align-center justify-space-between'"
      >
        <RouterLink class="sidebar-brand" :to="{ name: firstPage }" aria-label="المحاسب، الصفحة الرئيسية">
          <span class="sidebar-mark" aria-hidden="true">
            <v-icon icon="mdi-finance" size="24" />
          </span>
          <span v-if="!collapsed" class="sidebar-title">المحاسب</span>
        </RouterLink>

        <v-btn
          icon="mdi-menu"
          :aria-label="collapsed ? 'توسيع القائمة' : 'طي القائمة'"
          variant="text"
          size="2.25rem"
          @click="rail = !rail"
        />
      </div>
      <v-divider class="mx-3" />
    </template>

    <v-list
      class="sidebar-menu"
      :class="{ 'sidebar-menu--rail': collapsed }"
      bg-color="transparent"
      density="compact"
    >
      <v-list-item
        v-for="page in visiblePages"
        :key="page.name"
        class="sidebar-link"
        color="accent"
        :prepend-icon="page.meta.icon"
        :title="collapsed ? undefined : page.meta.title"
        :aria-label="page.meta.title"
        :to="{ name: page.name }"
        @click="closeOnMobile"
      />
      <v-list-item
        class="sidebar-link"
        color="accent"
        prepend-icon="mdi-logout"
        :title="collapsed ? undefined : 'تسجيل الخروج'"
        aria-label="تسجيل الخروج"
        @click="closeOnMobile(); logoutOpen = true"
      />
    </v-list>

    <template v-if="claims?.name" #append>
      <div class="d-flex align-center ga-3 mb-3 py-3" :class="collapsed ? 'justify-center' : 'sidebar-profile mx-3 px-3'">
        <v-avatar color="primary" class="sidebar-avatar font-weight-bold" dir="ltr" :title="fullName">
          {{ claims.name.slice(0, 2).toUpperCase() }}
        </v-avatar>
        <div v-if="!collapsed" class="overflow-hidden">
          <div class="text-truncate font-weight-bold" :title="fullName">{{ fullName }}</div>
          <div class="text-truncate text-body-medium text-secondary" :title="claims.group">
            {{ claims.group }}
          </div>
        </div>
      </div>
    </template>
  </v-navigation-drawer>

  <ConfirmDialog
    v-model="logoutOpen"
    max-width="520"
    title="تسجيل الخروج"
    icon="mdi-logout"
    confirm-text="تسجيل الخروج"
    :loading="loggingOut"
    :persistent="loggingOut"
    @confirm="handleLogout">
    هل تريد تسجيل الخروج من حسابك؟
  </ConfirmDialog>

  <v-main class="workspace">
    <v-container class="workspace-content" fluid>
      <slot />
    </v-container>
  </v-main>
</template>

<style scoped>
.sidebar-brand {
  display: inline-flex;
  align-items: center;
  gap: 0.625rem;
  vertical-align: middle;
  color: inherit;
  text-decoration: none;
  border-radius: 0.625rem;
}

.sidebar-brand:hover {
  color: rgb(var(--v-theme-accent));
}

.sidebar-brand:focus-visible {
  outline: 2px solid rgb(var(--v-theme-accent));
  outline-offset: 2px;
}

.sidebar-mark {
  display: inline-grid;
  place-items: center;
  flex: none;
  width: 2.25rem;
  height: 2.25rem;
  border: 1px solid rgba(var(--v-theme-accent), 0.24);
  border-radius: 0.625rem;
  background: linear-gradient(
    145deg,
    rgb(var(--v-theme-navigation-active)),
    rgb(var(--v-theme-navigation))
  );
  color: rgb(var(--v-theme-accent));
  box-shadow: inset 0 1px 0 rgba(var(--v-theme-surface), 0.5),
    0 2px 6px rgba(var(--v-theme-shadow), 0.14);
}

#app-sidebar {
  border-color: rgb(var(--v-theme-outline));
}

.sidebar-title {
  font-size: 1.375rem;
  font-weight: 700;
  line-height: 1.6;
}

.sidebar-menu {
  --v-list-prepend-gap: 12px;
  padding: 0.75rem 0.375rem;
}

.sidebar-menu--rail {
  --v-list-prepend-gap: 0px;
}

.sidebar-menu--rail .sidebar-link {
  display: flex;
  justify-content: center;
  padding-inline: 0;
}

.sidebar-link {
  min-height: 2.75rem;
  margin-block-end: 0.25rem;
  border-radius: 0.625rem;
}

.sidebar-link.v-list-item--active {
  background-color: rgb(var(--v-theme-navigation-active));
}

.sidebar-link :deep(.v-list-item-title) {
  font-size: 0.9375rem;
  font-weight: 500;
  letter-spacing: normal;
  line-height: 1.5;
}

  .sidebar-link :deep(.v-list-item__prepend > .v-icon) {
    margin-inline-end: 0; /* إلغاء الهامش الافتراضي */
  }

.sidebar-profile {
  background: rgba(var(--v-theme-accent), 0.07);
  border: 1px solid rgba(var(--v-theme-accent), 0.12);
  border-radius: 0.875rem;
}

.sidebar-avatar {
/*  box-shadow: 0 0 0 3px rgb(var(--v-theme-navigation)), 0 3px 9px rgba(var(--v-theme-shadow), 0.2);*/
}

.workspace {
  min-width: 0;
  background: rgb(var(--v-theme-background));
}

.workspace-content {
  --workspace-padding: clamp(0.625rem, 2vw, 1.5rem);
  padding: var(--workspace-padding);
}

.workspace :deep(h1.text-h5) {
  color: rgb(var(--v-theme-on-background));
  font-size: clamp(1.375rem, 2.5vw, 1.875rem) !important;
  font-weight: 700 !important;
}
</style>
