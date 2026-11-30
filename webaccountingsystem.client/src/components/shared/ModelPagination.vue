<template>
  <div class="fill-height">
    <v-pagination
      v-model="page"
      :length="160"
      :total-visible="6"

      next-icon="mdi-menu-right"
      prev-icon="mdi-menu-left"
    ></v-pagination>
  </div>
</template>

<script setup>
  import { ref } from 'vue'

  const page = ref(1)
</script>
