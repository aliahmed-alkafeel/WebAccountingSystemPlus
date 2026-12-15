<script setup lang="ts">
import { ref, watch } from 'vue'
import api from '@/services/api'
import { entityError } from './entityError'

const open = defineModel<boolean>({ required: true })
const props = defineProps<{ endpoint: string; type: string; name?: string }>()
const emit = defineEmits<{ deleted: [] }>()
const deleting = ref(false)
const error = ref('')

watch(open, () => { error.value = '' })

async function remove() {
  if (deleting.value) return
  deleting.value = true
  error.value = ''
  try {
    await api.delete(props.endpoint)
    open.value = false
    emit('deleted')
  } catch (cause) {
    error.value = entityError(cause, 'تعذّر الحذف. حاول مرة أخرى.')
  } finally {
    deleting.value = false
  }
}
</script>

<template>
  <v-dialog v-model="open" max-width="440">
    <v-card class="insert-card">
      <header class="insert-header">
        <v-avatar color="error" variant="tonal" rounded="lg" size="44">
          <v-icon icon="mdi-delete-outline" size="25" />
        </v-avatar>
        <h2>حذف {{ type }}</h2>
      </header>
      <v-card-text>
        هل تريد تأكيد حذف {{ type }}<strong v-if="name"> «{{ name }}»</strong>؟
        <v-alert v-if="error" class="mt-4" type="error" variant="tonal" rounded="lg" density="compact">
          {{ error }}
        </v-alert>
      </v-card-text>
      <v-card-actions class="insert-actions">
        <v-btn class="insert-button" variant="outlined" :disabled="deleting" @click="open = false">
          إلغاء
        </v-btn>
        <v-btn class="insert-button" variant="flat" color="error" :loading="deleting" @click="remove">
          حذف
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped src="./entityDialog.css"></style>
