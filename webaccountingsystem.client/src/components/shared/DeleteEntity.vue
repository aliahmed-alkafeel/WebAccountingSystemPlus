<script setup lang="ts">
import { ref } from 'vue'
import { toast } from 'vue3-toastify'
import api from '@/services/api'
import ConfirmDialog from './ConfirmDialog.vue'
import { entityError } from './entityError'

const open = defineModel<boolean>({ required: true })
const props = defineProps<{ endpoint: string; type: string; name?: string }>()
const emit = defineEmits<{ deleted: [] }>()
const deleting = ref(false)

async function remove() {
  if (deleting.value) return
  deleting.value = true
  try {
    await api.delete(props.endpoint)
    open.value = false
    toast.success('تم الحذف بنجاح.')
    emit('deleted')
  } catch (cause) {
    toast.error(entityError(cause, 'تعذّر الحذف. حاول مرة أخرى.'))
  } finally {
    deleting.value = false
  }
}
</script>

<template>
  <ConfirmDialog
    v-model="open"
    :title="`حذف ${type}`"
    icon="mdi-delete-outline"
    confirm-text="حذف"
    :loading="deleting"
    @confirm="remove"
  >
    هل تريد تأكيد حذف {{ type }}<strong v-if="name"> «{{ name }}»</strong>؟
  </ConfirmDialog>
</template>
