<script setup lang="ts">
defineProps<{ type?: string; canAdd?: boolean }>()
const emit = defineEmits<{ add: [] }>()
</script>

<template>
  <Teleport defer to="#app-navbar-actions">
    <slot>
      <v-btn
        v-if="type && canAdd"
        class="navbar-action"
        color="primary"
        variant="flat"
        :aria-label="`إضافة ${type}`"
        :title="`إضافة ${type}`"
        @click="emit('add')">
        <v-icon icon="mdi-plus" size="20" />
        <span class="navbar-action-label">إضافة {{ type }}</span>
      </v-btn>
    </slot>
  </Teleport>
</template>
