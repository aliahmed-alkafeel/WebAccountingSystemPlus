<script setup lang="ts">
import { computed, ref } from 'vue'
import { useDisplay } from 'vuetify'
import { logout } from '../../services/authService'
import { hasPermission } from '@/services/permissionService'
import { useRouter } from 'vue-router'
import { toast } from 'vue3-toastify'

const router = useRouter()
const { mobile } = useDisplay({ mobileBreakpoint: 'md' })
const drawer = ref(!mobile.value)
const rail = ref(false)
const collapsed = computed(() => !mobile.value && rail.value)
async function handleLogout(){
  try{

    await logout()
    await router.replace({ name: 'login' })
        toast.success('تم تسجيل الخروج بنجاح.')

  }
  catch {
    toast.error('تعذّر تسجيل الخروج. يرجى المحاولة مرة أخرى.')
}
}
const items = [
  { title: 'الأصناف', icon: 'mdi-shape-outline', to: { name: 'categories' } },
  { title: 'المواد', icon: 'mdi-package-variant-closed', to: { name: 'items' } },
  { title: 'العملات', icon: 'mdi-currency-usd', to: { name: 'currencies' } },
  { title: 'شجرة الحسابات', icon: 'mdi-file-tree-outline', to: { name: 'accounts' } },
  { title: 'الفواتير', icon: 'mdi-receipt-text-outline', to: { name: 'bills' } },
  { title: 'السندات', icon: 'mdi-file-document-outline', to: { name: 'vouchers' } },
  { title: 'الموظفون', icon: 'mdi-account-tie-outline', to: { name: 'employees' } },
  { title: 'المجموعات', icon: 'mdi-account-group-outline', to: { name: 'groups' } },
  { title: 'تسجيل الخروج', icon: 'mdi-logout', onClick: handleLogout},
]
const visibleItems = computed(() =>
  items.filter(item => !item.to || hasPermission(router.resolve(item.to).meta.permission)),
)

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
    <v-app-bar-title v-if="mobile">
      <span class="sidebar-brand">
        <span class="sidebar-mark" aria-hidden="true">
          <v-icon icon="mdi-finance" size="24" />
        </span>
        <span class="sidebar-title">المحاسب</span>
      </span>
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
        <div class="sidebar-brand">
          <span class="sidebar-mark" aria-hidden="true">
            <v-icon icon="mdi-finance" size="24" />
          </span>
          <span v-if="!collapsed" class="sidebar-title">المحاسب</span>
        </div>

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
        v-for="item in visibleItems"
        :key="item.title"
        class="sidebar-link"
        color="accent"
        :prepend-icon="item.icon"
        :title="collapsed ? undefined : item.title"
        :aria-label="item.title"
        :to="item.to"
        @click="closeOnMobile; item.onClick?.()"
      />
    </v-list>
  </v-navigation-drawer>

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

.workspace {
  min-width: 0;
  background: rgb(var(--v-theme-background));
}

.workspace-content {
  padding: clamp(0.875rem, 2.6vw, 2rem);
}

.workspace :deep(h1.text-h5) {
  color: rgb(var(--v-theme-on-background));
  font-size: clamp(1.375rem, 2.5vw, 1.875rem) !important;
  font-weight: 700 !important;
}
</style>
