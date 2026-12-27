<script setup lang="ts">
import { ref } from 'vue'
import type { SubmitEventPromise } from 'vuetify'
import type { VTextField } from 'vuetify/components'
import EntitySearch from './EntitySearch.vue'
import { filterRules } from '@/validators/filters'

export type ListFilter = {
  key: string
  label: string
  type?: 'text' | 'number' | 'date' | 'boolean'
  trueLabel?: string
  falseLabel?: string
  rules?: VTextField['$props']['rules']
}

export type ListQuery = Record<string, string | number | boolean>

const props = defineProps<{
  searchLabel?: string
  filters: ListFilter[]
}>()

const emit = defineEmits<{ apply: [query: ListQuery] }>()
const search = ref<string | null>(null)
const filterValues = ref<Record<string, string | number | boolean | null>>({})
const hasAppliedFilters = ref(false)

async function applyFilters(event: SubmitEventPromise) {
  if (!(await event).valid) return

  const query: ListQuery = {}
  const searchValue = search.value?.trim()
  if (props.searchLabel && searchValue) query.search = searchValue

  for (const { key } of props.filters) {
    const input = filterValues.value[key]
    const value = typeof input === 'string' ? input.trim() : input
    if (value != null && value !== '') query[key] = value
  }
  hasAppliedFilters.value = Object.keys(query).length > 0
  emit('apply', query)
}

function clearFilters() {
  search.value = null
  filterValues.value = {}
  hasAppliedFilters.value = false
  emit('apply', {})
}
</script>

<template>
  <v-form v-if="searchLabel || filters.length" class="entity-filters mb-4" @submit.prevent="applyFilters">
    <v-row align="center" density="comfortable">
      <v-col v-if="searchLabel" cols="12" sm="4" md="3">
        <EntitySearch v-model="search" :label="searchLabel" />
      </v-col>
      <v-col v-for="filter in filters" :key="filter.key" cols="12" sm="4" md="2">
        <v-select v-if="filter.type === 'boolean'"
                  v-model="filterValues[filter.key]"
                  :label="filter.label"
                  color="primary"
                  :items="[
            { title: filter.trueLabel ?? 'نعم', value: true },
            { title: filter.falseLabel ?? 'لا', value: false },
          ]"
                  density="compact"
                  variant="outlined"
                  clearable
                  hide-details />
        <v-text-field v-else
                      v-model="filterValues[filter.key]"
                      :label="filter.label"
                      color="primary"
                      :type="filter.type ?? 'text'"
                      :validation-value="filterValues[filter.key] ?? ''"
                      :rules="filter.key === 'toDate'
            ? filterRules.toDate(filterValues.fromDate)
            : filter.key === 'maxPrice'
              ? filterRules.maxPrice(filterValues.minPrice)
              : filter.rules"
                      :step="filter.type === 'number' ? 'any' : undefined"
                      density="compact"
                      variant="outlined"
                      clearable
                      hide-details="auto" />
      </v-col>
      <v-col cols="12" md="auto" class="d-flex align-center ga-2">
        <v-btn type="submit"
               color="primary"
               rounded="lg"
               variant="flat">
          بحث
        </v-btn>

        <v-btn v-if="hasAppliedFilters"
               type="button"
               icon="mdi-filter-remove"
               variant="text"
               color="secondary"
               title="مسح الفلاتر"
               aria-label="مسح الفلاتر"
               @click="clearFilters" />
      </v-col>
    </v-row>
  </v-form>
</template>

<style scoped>
.entity-filters {
  padding: clamp(0.75rem, 1.8vw, 1.125rem);
  border: 1px solid rgb(var(--v-theme-outline));
  border-radius: 1rem;
  background: rgb(var(--v-theme-surface-muted));
}

.entity-filters :deep(.v-field) {
  border-radius: 0.625rem;
  background: rgb(var(--v-theme-surface));
}
</style>
