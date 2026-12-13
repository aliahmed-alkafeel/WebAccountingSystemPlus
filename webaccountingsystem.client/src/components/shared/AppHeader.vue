<script setup lang="ts">
import {InsertEntity} from './shared/InsertEntity.vue'} 
defineProps<{ title: string }>()
</script>

<template>
  <span>{{ title }}</span>
  <InsertEntity />
</template>
