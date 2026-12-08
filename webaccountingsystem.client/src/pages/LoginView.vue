<script setup lang="ts">
import axios from 'axios'
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()
const username = ref('')
const password = ref('')
const rememberMe = ref(false)
const submitting = ref(false)
const error = ref('')

async function login() {
  if (submitting.value) return
  error.value = ''
  submitting.value = true

  try {
    await axios.post('/api/auth/login', {
      username: username.value.trim(),
      password: password.value,
      rememberMe: rememberMe.value,
    })

    const returnTo = route.query.returnTo
    const name =
      typeof returnTo === 'string' && returnTo !== 'login' && router.hasRoute(returnTo)
        ? returnTo
        : 'categories'
    await router.replace({ name })
  } catch (cause) {
    error.value =
      axios.isAxiosError(cause) && cause.response?.status === 401
        ? 'اسم المستخدم أو كلمة المرور غير صحيحة.'
        : 'تعذّر تسجيل الدخول. حاول مرة أخرى.'
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <v-main class="login-screen" dir="rtl">
    <v-card class="login-card" variant="outlined">
      <header class="login-brand">
        <span class="login-mark" aria-hidden="true">
          <v-icon icon="mdi-finance" size="24" />
        </span>
        <h1>المحاسب</h1>
        <p>حيث تُدار الحسابات، ويُنظَّم المخزون، وتُتابَع المبيعات</p>
      </header>

      <form class="login-form" aria-label="تسجيل الدخول" @submit.prevent="login">
        <v-alert v-if="error" type="error" variant="tonal" density="compact" rounded="lg">
          {{ error }}
        </v-alert>

        <div class="login-field">
          <label for="login-username">اسم المستخدم</label>
          <v-text-field
            id="login-username"
            v-model="username"
            name="username"
            autocomplete="username"
            color="primary"
            density="comfortable"
            variant="outlined"
            hide-details
            required
          />
        </div>

        <div class="login-field">
          <label for="login-password">كلمة المرور</label>
          <v-text-field
            id="login-password"
            v-model="password"
            name="password"
            type="password"
            autocomplete="current-password"
            color="primary"
            density="comfortable"
            variant="outlined"
            hide-details
            required
          />
        </div>

        <v-checkbox
          v-model="rememberMe"
          label="تذكّرني"
          color="primary"
          density="compact"
          hide-details
        />

        <v-btn
          class="login-submit"
          type="submit"
          block
          height="46"
          rounded="lg"
          variant="flat"
          :disabled="!username.trim() || !password"
          :loading="submitting"
        >
          تسجيل الدخول
        </v-btn>
      </form>
    </v-card>
  </v-main>
</template>

<style scoped>
.login-screen {
  display: grid;
  place-items: center;
  min-height: 100dvh;
  padding: 1rem;
  background:
    radial-gradient(ellipse at 72% 0%, rgba(var(--v-theme-accent), 0.10), transparent 62%),
    radial-gradient(ellipse at 10% 100%, rgba(var(--v-theme-primary), 0.05), transparent 56%),
    rgb(var(--v-theme-background));
}

.login-card {
  width: min(100%, 28.5rem);
  padding: clamp(1.375rem, 5vw, 2rem);
  border-color: rgb(var(--v-theme-outline));
  border-radius: 1rem;
  background: rgb(var(--v-theme-surface));
  color: rgb(var(--v-theme-on-surface));
  box-shadow: 0 10px 28px rgba(var(--v-theme-shadow), 0.08);
}

.login-brand {
  margin-block-end: 1.5rem;
  text-align: center;
}

.login-mark {
  display: inline-grid;
  place-items: center;
  inline-size: 2.625rem;
  block-size: 2.625rem;
  border-radius: 0.75rem;
  background: rgb(var(--v-theme-surface-tint));
  color: rgb(var(--v-theme-primary));
}

.login-brand h1 {
  margin-block: 0.5rem 0.25rem;
  font-size: 1.875rem;
  font-weight: 700;
}

.login-brand p {
  color: rgb(var(--v-theme-secondary));
  font-size: 0.875rem;
  line-height: 1.9;
  text-wrap: balance;
}

.login-form {
  display: grid;
  gap: 0.875rem;
}

.login-field {
  display: grid;
  gap: 0.375rem;
}

.login-field label {
  font-size: 0.875rem;
  font-weight: 600;
}

.login-field :deep(.v-field) {
  border-radius: 0.625rem;
}

.login-submit,
.login-submit:disabled {
  background: rgb(var(--v-theme-primary));
  color: rgb(var(--v-theme-on-primary));
  font-size: 1rem;
  font-weight: 700;
  letter-spacing: normal;
  opacity: 1;
}

.login-submit:disabled :deep(.v-btn__overlay) {
  opacity: 0;
}

.login-submit:disabled {
  background: rgb(var(--v-theme-surface-tint));
  color: rgb(var(--v-theme-secondary));
}
</style>
