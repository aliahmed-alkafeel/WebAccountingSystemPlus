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
  <v-main class="bg-grey-lighten-4">
    <v-container class="d-flex align-center justify-center fill-height pa-4">
      <v-card class="pa-6" width="100%" max-width="420" variant="outlined">
        <h1 class="text-h5 mb-6">تسجيل الدخول</h1>
        <form @submit.prevent="login">
          <v-alert v-if="error" class="mb-4" type="error" variant="tonal">{{ error }}</v-alert>
          <v-text-field
            v-model="username"
            label="اسم المستخدم"
            name="username"
            autocomplete="username"
            variant="outlined"
            required
          />
          <v-text-field
            v-model="password"
            label="كلمة المرور"
            name="password"
            type="password"
            autocomplete="current-password"
            variant="outlined"
            required
          />
          <v-checkbox v-model="rememberMe" label="تذكّرني" density="compact" hide-details />
          <v-btn
            class="mt-4"
            type="submit"
            block
            color="indigo"
            :disabled="!username.trim() || !password"
            :loading="submitting"
          >
            دخول
          </v-btn>
        </form>
      </v-card>
    </v-container>
  </v-main>
</template>
