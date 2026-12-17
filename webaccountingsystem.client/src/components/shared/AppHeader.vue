<script setup lang="ts">
defineProps<{ title: string; type?: string; canAdd?: boolean }>()
const emit = defineEmits<{ add: [] }>()
</script>

<template>
  <header class="d-flex flex-wrap align-center justify-space-between ga-3 mb-4">
    <h1 class="text-h5">{{ title }}</h1>
    <slot>
      <v-btn
        v-if="type && canAdd"
        class="insert-button"
        color="primary"
        variant="flat"
        prepend-icon="mdi-plus"
        @click="emit('add')">
        إضافة {{ type }}
      </v-btn>
    </slot>
  </header>
</template>

<style scoped src="./entityDialog.css"></style>
