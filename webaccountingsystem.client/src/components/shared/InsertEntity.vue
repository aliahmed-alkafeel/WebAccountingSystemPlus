<script setup lang="ts">
const props = defineProps<{type:string}>();
</script>

<template>
  <v-btn
    color="primary"
    variant="flat"
    rounded="lg"
    prepend-icon="mdi-plus"
    class="font-weight-bold"
  >
    إضافة {{ props.type }}
  </v-btn>
</template>
