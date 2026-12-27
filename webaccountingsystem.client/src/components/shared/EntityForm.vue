<script setup lang="ts">
import { ref, watch } from 'vue'
import { toast } from 'vue3-toastify'
import { entityError } from './entityError'
import type { SubmitEventPromise } from 'vuetify'
import api from '@/services/api'

const open = defineModel<boolean>({ required: true })
const props = defineProps<{
  mode: 'insert' | 'edit'
  type: string
  title?: string
  endpoint: string
  data: object
}>()

const emit = defineEmits<{ open: []; saved: []; inserted: [] }>()
const field = { color: 'primary', density: 'comfortable', variant: 'outlined', hideDetails: 'auto' }
const defaults = {
  VTextField: field,
  VTextarea: field,
  VSelect: field,
  VAutocomplete: field,
  VSwitch: { color: 'primary', density: 'compact', inset: 'material', hideDetails: true },
}
const saving = ref(false)
const formKey = ref(0)

watch(open, active => {
  if (active) emit('open')
})

async function save(event: SubmitEventPromise) {
  if (saving.value) return
  saving.value = true
  try {
    if (!(await event).valid) return
    const editing = props.mode === 'edit'
    if (editing) {
      await api.put(props.endpoint, props.data)
      open.value = false
    } else {
      await api.post(props.endpoint, props.data)
    }
    toast.success(editing ? 'تم التعديل بنجاح.' : 'تمت الإضافة بنجاح.')
    emit('saved')
    if (!editing) {
      emit('inserted')
      formKey.value++
    }
  } catch (cause) {
    toast.error(entityError(cause, 'تعذّر الحفظ. حاول مرة أخرى.'))
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <v-dialog v-model="open" max-width="520" persistent scrollable>
    <v-form :key="formKey" :disabled="saving" @submit.prevent="save">
      <v-card class="insert-card">
        <header class="insert-header">
          <v-avatar color="primary" rounded="lg" size="44">
            <v-icon :icon="mode === 'edit' ? 'mdi-pencil-outline' : 'mdi-file-plus-outline'" size="25" />
          </v-avatar>
          <h2>{{ title ?? `${mode === 'edit' ? 'تعديل' : 'إضافة'} ${type}` }}</h2>
          <v-btn
            type="button"
            icon="mdi-close"
            aria-label="إغلاق"
            variant="text"
            color="secondary"
            size="small"
            :disabled="saving"
            @click="open = false" />
        </header>

        <v-card-text class="insert-fields">
          <v-defaults-provider :defaults="defaults">
            <slot />
          </v-defaults-provider>
        </v-card-text>

        <v-card-actions class="insert-actions">
          <v-btn
            type="button"
            class="insert-button"
            variant="outlined"
            :disabled="saving"
            @click="open = false">
            إغلاق
          </v-btn>
          <v-btn
            type="submit"
            class="insert-button"
            color="primary"
            variant="flat"
            prepend-icon="mdi-check"
            :loading="saving">
            حفظ
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-form>
  </v-dialog>
</template>

<style scoped src="./entityDialog.css"></style>
<style scoped>
.insert-fields {
  display: grid;
  grid-template-columns: minmax(0, 1fr);
  align-items: start;
  gap: 1.125rem 1rem;
  padding: var(--inset);
  scrollbar-width: thin;
}

@media (min-width: 600px) {
  .insert-fields {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .insert-fields :deep(> :not(.half)) {
    grid-column: 1 / -1;
  }

  .insert-fields :deep(> .v-switch.half) {
    align-self: center;
  }
}

.insert-fields :deep(.v-field) {
  border-radius: 0.6875rem;
}

.insert-fields :deep(.v-field--focused:not(.v-field--error)) {
  box-shadow: 0 0 0 3px rgba(var(--v-theme-primary), 0.1);
}
</style>
