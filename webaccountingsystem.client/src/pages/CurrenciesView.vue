<script setup lang="ts">
import ModelLayout from '../components/shared/ModelLayout.vue'

const columns = [
  { key: 'currencyName', title: 'العملة' },
  { key: 'currencySymbol', title: 'الرمز' },
  { key: 'currencyEqual', title: 'سعر الصرف' },
]
</script>

<template>
  <ModelLayout />
</template>
