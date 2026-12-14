<script setup lang="ts">
import { ref } from 'vue'
import { isAxiosError } from 'axios'
import type { SubmitEventPromise } from 'vuetify'
import api from '@/services/api'

const props = defineProps<{
  type: string
  title?: string
  endpoint: string
  data: object
}>()

const emit = defineEmits<{ open: []; saved: [] }>()
const field = { color: 'primary', density: 'compact', variant: 'outlined' }
const saving = ref(false)
const saved = ref(false)
const error = ref('')

function onOpen(active: boolean) {
  if (!active) return
  saved.value = false
  error.value = ''
  emit('open')
}

async function save(event: SubmitEventPromise) {
  if (saving.value) return
  saving.value = true
  saved.value = false
  error.value = ''
  try {
    if (!(await event).valid) return
    await api.post(props.endpoint, props.data)
    saved.value = true
    emit('saved')
  } catch (cause) {
    const errors = isAxiosError(cause) ? cause.response?.data?.errors : undefined
    error.value = errors ? Object.values(errors).flat().join(' ') : 'تعذّر الحفظ. حاول مرة أخرى.'
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <v-dialog max-width="500" persistent scrollable @update:model-value="onOpen">
    <template #activator="{ props: activatorProps }">
      <v-btn
        v-bind="activatorProps"
        color="primary"
        variant="flat"
        rounded="lg"
        prepend-icon="mdi-plus"
        class="font-weight-bold"
      >
        إضافة {{ type }}
      </v-btn>
    </template>

    <template #default="{ isActive }">
      <v-form :disabled="saving" @submit.prevent="save" @input="saved = false">
        <v-card :title="title ?? `إضافة ${type}`">
          <v-card-text>
            <v-defaults-provider
              :defaults="{ VTextField: field, VTextarea: field, VSelect: field, VAutocomplete: field }"
            >
              <slot />
            </v-defaults-provider>
            <v-alert v-if="error" type="error" variant="tonal">{{ error }}</v-alert>
            <v-alert v-else-if="saved" type="success" variant="tonal">تم الحفظ بنجاح.</v-alert>
          </v-card-text>
          <v-card-actions>
            <v-btn type="button" :disabled="saving" @click="isActive.value = false">إغلاق</v-btn>
            <v-btn type="submit" color="primary" :loading="saving">حفظ</v-btn>
          </v-card-actions>
        </v-card>
      </v-form>
    </template>
  </v-dialog>
</template>
