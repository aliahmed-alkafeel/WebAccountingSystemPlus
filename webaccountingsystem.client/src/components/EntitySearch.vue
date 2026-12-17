<script setup lang="ts">
import { filterRules } from '@/validators/filters'

defineProps<{ label: string }>()
const search = defineModel<string | null>({ required: true })
</script>

<template>
  <v-text-field
    v-model="search"
    :label="label"
    color="primary"
    prepend-inner-icon="mdi-magnify"
    density="compact"
    variant="outlined"
    clearable
    :rules="filterRules.search"
    hide-details="auto"
  />
</template>
