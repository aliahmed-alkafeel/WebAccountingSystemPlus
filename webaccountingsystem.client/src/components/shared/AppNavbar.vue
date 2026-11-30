<script setup lang="ts">
import { ref } from 'vue'
import { useDisplay } from 'vuetify'

const { mobile } = useDisplay({ mobileBreakpoint: 'md' })
const drawer = ref(!mobile.value)
const rail = ref(false)
const wider = ref(false)

const items = [
  { title: 'الأصناف', icon: 'mdi-shape-outline', to: { name: 'categories' } },
  { title: 'المواد', icon: 'mdi-package-variant-closed', to: { name: 'items' } },
  { title: 'العملات', icon: 'mdi-currency-usd', to: { name: 'currencies' } },
  { title: 'شجرة الحسابات', icon: 'mdi-file-tree-outline', to: { name: 'accounts' } },
  { title: 'الفواتير', icon: 'mdi-receipt-text-outline', to: { name: 'bills' } },
  { title: 'السندات', icon: 'mdi-file-document-outline', to: { name: 'vouchers' } },
  { title: 'الموظفون', icon: 'mdi-account-tie-outline', to: { name: 'employees' } },
  { title: 'المجموعات', icon: 'mdi-account-group-outline', to: { name: 'groups' } },
  { title: 'تسجيل الدخول', icon: 'mdi-login', to: { name: 'login' } },
]

function closeOnMobile() {
  if (mobile.value) drawer.value = false
}
</script>

<template>
  <v-app-bar v-if="mobile" class="sidebar-type" color="indigo" density="compact" elevation="0">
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
    class="sidebar-type"
    aria-label="القائمة الرئيسية"
    color="indigo"
    location="right"
    mobile-breakpoint="md"
    :permanent="!mobile"
    :rail="!mobile && rail"
    :rail-width="wider ? 80 : 56"

  >
  <template #prepend>
  <div
    v-if="!mobile"
    class="d-flex align-center ga-2 py-3"
    :class="rail ? 'justify-center' : 'justify-space-between px-3'"
  >
    <div v-if="!rail" class="sidebar-brand">
      <span class="sidebar-mark" aria-hidden="true">
        <v-icon icon="mdi-finance" size="24" />
      </span>
      <span class="sidebar-title">المحاسب</span>
    </div>

    <v-btn
      icon="mdi-menu"
      :aria-label="rail ? 'توسيع القائمة' : 'طي القائمة'"
      variant="text"
      size="large"
      @click="rail = !rail"
    />
  </div>
  <v-divider />
</template>

    <v-list bg-color="transparent" density="compact">
      <v-list-item
        v-for="item in items"
        :key="item.title"
        class="sidebar-link"
        color="white"
        :prepend-icon="item.icon"
        :title="item.title"
        :aria-label="item.title"
        :to="item.to"
        @click="closeOnMobile"
      />
    </v-list>
  </v-navigation-drawer>

  <v-main>
    <v-container fluid>
      <slot />
    </v-container>
  </v-main>
</template>

<style scoped>
.sidebar-type {
  font-family: Tahoma, 'Segoe UI', Arial, sans-serif;
}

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
  border: 1px solid rgb(255 255 255 / 32%);
  border-radius: 0.625rem;
  background: linear-gradient(145deg, rgb(255 255 255 / 22%), rgb(25 35 104 / 24%));
  color: #f5f6ff;
  box-shadow: inset 0 1px 0 rgb(255 255 255 / 14%), 0 2px 6px rgb(25 35 104 / 24%);
}

.sidebar-title {
  font-size: 1.375rem;
  font-weight: 700;
  line-height: 1.6;
}

  .sidebar-link.v-list-item--active {
    border-right: 4px solid #fff;
  }

  .sidebar-link :deep(.v-list-item-title) {
    font-size: 1rem; 
    font-weight: 500;
    letter-spacing: normal;
    line-height: 1.5;
  }

  .sidebar-link :deep(.v-list-item__prepend > .v-icon) {
    margin-inline-end: 0; /* إلغاء الهامش الافتراضي */
  }

  .sidebar-link :deep(.v-list-item__spacer) {
    width: 12px !important; /* هذا هو الفاصل الفعلي، الافتراضي 32px */
  }
</style>
