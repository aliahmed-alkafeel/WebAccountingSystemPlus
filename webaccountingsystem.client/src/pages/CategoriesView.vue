<script setup lang="ts">
import axios from 'axios'
import { onMounted, ref } from 'vue'
import CategoryRow from '../components/CategoryRow.vue'

interface Category {
  id: string
  name: string
}

const categories = ref<Category[]>([])
const error = ref('')

onMounted(async () => {
  try {
const { data } = await axios.get<Category[]>('/api/categories', {
  headers: { Accept: 'application/json' },
})

categories.value = data
  } catch {
    error.value = 'تعذّر تحميل الأصناف'
  }
})</script>

<template>
  <h1>الأصناف</h1>

  <p v-if="error">{{ error }}</p>

  <ul v-else>
    <CategoryRow v-for="category in categories"
                 :key="category.id"
                 :name="category.name" />
  </ul>
</template>
