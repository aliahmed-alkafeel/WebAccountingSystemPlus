<script setup lang="ts">
defineProps<{ title: string }>()
</script>

<template>
  <header class="d-flex flex-wrap align-center justify-space-between ga-3 mb-4">
    <h1 class="text-h5">{{ title }}</h1>
    <slot />
  </header>
</template>
