<script setup lang="ts">
import { defineProps } from 'vue'
defineProps<{ name: string }>()
</script>

<template>
  <li>{{ name }}</li>
</template>
