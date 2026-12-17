<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Row } from '../components/EntityList.vue'
import { groupRules } from '@/validators/groups'

const list = useTemplateRef('list')
type GroupLink = { id: string; role: { id: string } }
const form = reactive(useEntityForm('/api/groups', () => ({
  groupName: '',
  groupRoles: [] as { id: string; roleGuid: string }[],
  notes: '',
})))

function editGroup(row: Row) {
  const groupRoles = (row.groupRoles as GroupLink[]).map(link => ({
    id: link.id,
    roleGuid: link.role.id,
  }))
  form.edit({ ...row, groupRoles })
}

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
    <AppHeader title="المجموعات" type="مجموعة" :can-add="hasPermission('إدارة المجموعات')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة المجموعات')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="مجموعة"
      :endpoint="form.endpoint"
      :data="form.data"
      @saved="list?.reload()"
    >
      <v-text-field v-model="form.data.groupName" label="اسم المجموعة" :rules="groupRules.groupName" />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="groupRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة المجموعات')"
      v-model="form.deleteOpen"
      type="مجموعة"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم المجموعة" :filters="filters" @apply="query = $event" />
    <EntityList
      :can-manage="hasPermission('إدارة المجموعات')"
      ref="list" endpoint="/api/groups/GetPaged" :columns="columns" :query="query"
      @edit="editGroup"
      @delete="row => form.confirmDelete(row.id, row.groupName)"
    />
  </section>
</template>
