<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { createGroupRules as rules } from '@/validators/groups'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList from '../components/EntityList.vue'

const list = useTemplateRef('list')
const group = ref({ groupName: '', groupRoles: [], notes: '' })

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'roleName', label: 'اسم الصلاحية' },
]

const columns = [
  { key: 'groupName', title: 'اسم المجموعة', width: 25 },
  { key: 'rolesText', title: 'الصلاحيات', width: 50, sortable: false },
  { key: 'notes', title: 'الملاحظات' },
]
</script>

<template>
  <section>
    <AppHeader title="المجموعات">
      <InsertEntity
        type="مجموعة"
        endpoint="/api/groups"
        :data="group"
        @saved="list?.reload()"
      >
        <v-text-field v-model="group.groupName" label="اسم المجموعة" :rules="rules.groupName" />
        <v-textarea v-model="group.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="اسم المجموعة" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/groups/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
