<script setup lang="ts">
import axios from 'axios'
import { onMounted, onUnmounted, ref, shallowRef } from 'vue'
import { useRoute } from 'vue-router'

const props = defineProps<{
  title: string
  endpoint: string
  columns: { key: string; title: string }[]
}>()

const route = useRoute()
const rows = shallowRef<Record<string, unknown>[]>([])
const loading = ref(true)
const error = ref('')
const needsLogin = ref(false)
const dateFormat = new Intl.DateTimeFormat('ar-IQ', { dateStyle: 'medium' })
let request: AbortController | undefined

async function load() {
  const controller = new AbortController()
  request = controller
  loading.value = true
  error.value = ''
  needsLogin.value = false

  try {
    const { data } = await axios.get<Record<string, unknown>[]>(props.endpoint, {
      headers: { Accept: 'application/json' },
      signal: controller.signal,
    })
    if (!Array.isArray(data)) throw new Error('Expected a list response')
    rows.value = data
  } catch (cause) {
    if (controller.signal.aborted) return
    needsLogin.value = axios.isAxiosError(cause) && cause.response?.status === 401
    error.value = needsLogin.value ? 'سجّل الدخول لعرض هذه البيانات.' : 'تعذّر تحميل البيانات.'
  } finally {
    loading.value = false
  }
}

function formatDate(value: unknown) {
  if (typeof value !== 'string') return ''
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? value : dateFormat.format(date)
}

onMounted(load)
onUnmounted(() => request?.abort())
</script>

<template>
  <section>
    <h1 class="text-h5 mb-4">{{ title }}</h1>

    <v-alert v-if="error" type="error" variant="tonal">
      {{ error }}
      <template #append>
        <v-btn
          v-if="needsLogin"
          :to="{ name: 'login', query: { returnTo: String(route.name) } }"
          variant="text"
        >
          تسجيل الدخول
        </v-btn>
        <v-btn v-else variant="text" @click="load">إعادة المحاولة</v-btn>
      </template>
    </v-alert>

    <v-card v-else variant="outlined">
      <v-data-table
        :headers="columns"
        :items="rows"
        :loading="loading"
        item-value="id"
        loading-text="جارٍ تحميل البيانات..."
        no-data-text="لا توجد سجلات."
      >
        <template #item.date="{ value }">
          {{ formatDate(value) }}
        </template>
      </v-data-table>
    </v-card>
  </section>
</template>
