<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import api from '@/services/api'
import { logout } from '@/services/authService'
import { claims, hasPermission, permissions } from '@/services/permissionService'
import { useRoute, useRouter } from 'vue-router'
import { toast } from 'vue3-toastify'
import ConfirmDialog from './ConfirmDialog.vue'

defineProps<{ mobile: boolean }>()
const drawer = defineModel<boolean>({ required: true })
const router = useRouter()
const route = useRoute()
const profileOpen = ref(false)
const logoutOpen = ref(false)
const loggingOut = ref(false)
const employeeName = ref('')
const fullName = computed(() => claims.value?.fullName || employeeName.value)
const initials = computed(() => claims.value?.name.slice(0, 2).toUpperCase() ?? '')
const pageTitle = computed(() => typeof route.meta.title === 'string' ? route.meta.title : 'المحاسب')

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

function confirmLogout() {
  profileOpen.value = false
  logoutOpen.value = true
}
</script>

<template>
  <v-app-bar class="app-navbar" theme="light" color="navigation" height="68" elevation="0" :order="1">
    <div class="navbar-content">
      <div class="navbar-heading">
        <v-btn
          v-if="mobile"
          class="navbar-toggle"
          icon="mdi-menu"
          variant="tonal"
          color="primary"
          aria-label="فتح أو إغلاق قائمة التنقل"
          aria-controls="app-sidebar"
          :aria-expanded="drawer"
          @click="drawer = !drawer"
        />
        <h1 class="navbar-title">{{ pageTitle }}</h1>
      </div>

      <div class="navbar-tools">
        <div id="app-navbar-actions" class="navbar-actions" />
        <v-menu
          v-if="claims"
          v-model="profileOpen"
          location="bottom end"
          :offset="10"
          :close-on-content-click="false">
          <template #activator="{ props }">
            <v-btn
              v-bind="props"
              class="navbar-profile"
              variant="text"
              aria-label="حساب المستخدم"
              title="حساب المستخدم"
            >
              <v-avatar color="primary" size="34" dir="ltr" class="font-weight-bold">{{ initials }}</v-avatar>
              <v-icon class="navbar-profile-chevron" icon="mdi-chevron-down" size="17" />
            </v-btn>
          </template>

          <v-card class="profile-menu" variant="flat" rounded="xl">
            <div class="profile-heading">
              <v-avatar color="primary" size="44" dir="ltr" class="font-weight-bold" aria-hidden="true">
                {{ initials }}
              </v-avatar>
              <div class="profile-identity">
                <div class="font-weight-bold"><bdi>{{ fullName || claims.name }}</bdi></div>
                <div v-if="fullName" class="text-secondary text-body-medium">
                  <bdi>{{ claims.name }}</bdi>
                </div>
                <v-chip v-if="claims.group" class="mt-2" color="primary" size="small" variant="outlined">
                  {{ claims.group }}
                </v-chip>
              </div>
            </div>

            <div class="profile-permissions">
              <h2 class="text-body-medium font-weight-bold mb-2">الصلاحيات</h2>
              <ul v-if="permissions.length" class="profile-permission-list" aria-label="الصلاحيات" tabindex="0">
                <li v-for="permission in permissions" :key="permission">{{ permission }}</li>
              </ul>
              <p v-else class="text-body-medium text-secondary">لا توجد صلاحيات.</p>
            </div>

            <v-divider />
            <div class="profile-footer">
              <v-btn
                block
                color="error"
                variant="tonal"
                rounded="lg"
                prepend-icon="mdi-logout"
                @click="confirmLogout"
              >
                تسجيل الخروج
              </v-btn>
            </div>
          </v-card>
        </v-menu>
      </div>
    </div>
  </v-app-bar>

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
</template>

<style scoped>
.app-navbar {
  border-block-end: 1px solid rgb(var(--v-theme-outline));
}

.navbar-content, .navbar-heading, .navbar-tools, .navbar-actions {
  display: flex;
  align-items: center;
}

.navbar-content {
  width: 100%;
  padding-inline: clamp(0.625rem, 2vw, 1.5rem);
  justify-content: space-between;
  gap: 0.75rem;
}

.navbar-heading {
  gap: 0.75rem;
  min-width: 0;
}

.navbar-toggle {
  flex: none;
  inline-size: 2.375rem;
  block-size: 2.375rem;
  border-radius: 0.75rem;
}

.navbar-title {
  color: rgb(var(--v-theme-on-navigation));
  font-size: clamp(1rem, 1.7vw, 1.375rem);
  font-weight: 700;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.navbar-tools {
  flex: none;
  gap: 0.5rem;
}

.navbar-actions:empty {
  display: none;
}

.navbar-tools :deep(.navbar-action) {
  min-inline-size: 2.5rem;
  block-size: 2.5rem;
  padding-inline: 0.875rem;
  border-radius: 0.75rem;
  font-weight: 700;
  letter-spacing: normal;
}

.navbar-tools :deep(.navbar-action .v-btn__content) {
  gap: 0.375rem;
}

.navbar-profile {
  min-inline-size: 0;
  block-size: 2.5rem;
  padding-inline: 0.1875rem 0.375rem;
  border: 1px solid rgb(var(--v-theme-outline));
  border-radius: 0.875rem;
  color: rgb(var(--v-theme-secondary));
}

.navbar-profile[aria-expanded="true"] {
  color: rgb(var(--v-theme-primary));
}

.navbar-profile[aria-expanded="true"] .navbar-profile-chevron {
  transform: rotate(180deg);
}

.navbar-profile :deep(.v-btn__content) {
  gap: 0.3125rem;
}

.profile-menu {
  inline-size: min(22rem, calc(100vw - 1.5rem));
  border: 1px solid rgb(var(--v-theme-outline));
  box-shadow: 0 14px 40px rgba(var(--v-theme-shadow), 0.16);
  overflow-wrap: anywhere;
}

.profile-heading {
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  padding: 1rem;
  background: linear-gradient(120deg, rgb(var(--v-theme-surface)), rgb(var(--v-theme-surface-tint)));
  border-block-end: 1px solid rgb(var(--v-theme-outline));
}

.profile-heading .v-avatar {
  flex: none;
}

.profile-identity {
  min-width: 0;
}

.profile-identity .v-chip {
  max-inline-size: 100%;
}

.profile-identity :deep(.v-chip__content) {
  overflow: hidden;
  text-overflow: ellipsis;
  display: block;
}

.profile-permissions {
  padding: 0.875rem 1rem;
}

.profile-permission-list {
  display: flex;
  flex-wrap: wrap;
  gap: 0.375rem;
  padding: 0;
  max-block-size: min(34dvh, 12rem);
  overflow: auto;
  scrollbar-width: thin;
  list-style: none;
}

.profile-permission-list li {
  padding: 0.25rem 0.625rem;
  border-radius: 1rem;
  background: rgb(var(--v-theme-surface-tint));
  color: rgb(var(--v-theme-primary));
  font-size: 0.8125rem;
}

.profile-footer {
  padding: 0.625rem 0.875rem;
  background: rgb(var(--v-theme-surface-muted));
}

@media (max-width: 540px) {
  .navbar-heading, .navbar-tools {
    gap: 0.375rem;
  }

  .navbar-tools :deep(.navbar-action) {
    inline-size: 2.5rem;
    padding-inline: 0;
  }

  .navbar-tools :deep(.navbar-action-label), .navbar-profile-chevron {
    display: none;
  }

  .navbar-profile {
    padding-inline: 0.1875rem;
  }
}
</style>
