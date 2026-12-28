<script setup lang="ts">
import { computed, ref } from 'vue'
import { firstPage, visiblePages } from '@/router/sidebarPages'

const props = defineProps<{ mobile: boolean }>()
const drawer = defineModel<boolean>({ required: true })
const rail = ref(false)
const collapsed = computed(() => !props.mobile && rail.value)

function closeOnMobile() {
  if (props.mobile) drawer.value = false
}
</script>

<template>
  <v-navigation-drawer
    id="app-sidebar"
    v-model="drawer"
    aria-label="القائمة الرئيسية"
    color="navigation"
    location="right"
    mobile-breakpoint="md"
    :permanent="!mobile"
    :rail="collapsed">
    <template #prepend>
      <div
        v-if="!mobile"
        class="d-flex ga-2 px-2 py-4"
        :class="collapsed ? 'flex-column align-center' : 'align-center justify-space-between'">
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
    </v-list>
  </v-navigation-drawer>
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
  margin-inline-end: 0;
}
</style>
