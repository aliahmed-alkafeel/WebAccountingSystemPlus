<script setup lang="ts">
const open = defineModel<boolean>({ required: true })
defineProps<{
  title: string
  icon: string
  confirmText: string
  loading: boolean
}>()
const emit = defineEmits<{ confirm: [] }>()
</script>

<template>
  <v-dialog v-model="open" max-width="440" :aria-label="title">
    <v-card class="insert-card">
      <header class="insert-header">
        <v-avatar color="error" variant="tonal" rounded="lg" size="44">
          <v-icon :icon="icon" size="25" />
        </v-avatar>
        <h2>{{ title }}</h2>
      </header>
      <v-card-text><slot /></v-card-text>
      <v-card-actions class="insert-actions">
        <v-btn class="insert-button" variant="outlined" :disabled="loading" @click="open = false">
          إلغاء
        </v-btn>
        <v-btn class="insert-button" variant="flat" color="error" :loading="loading" @click="emit('confirm')">
          {{ confirmText }}
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<style scoped src="./entityDialog.css"></style>
