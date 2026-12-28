<script setup lang="ts">
import { computed, reactive, ref, useTemplateRef } from 'vue'
import PageActions from '../components/shared/PageActions.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { hasPermission } from '@/services/permissionService'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Row } from '../components/shared/EntityList.vue'
import { groupRules } from '@/validators/groups'

type Role = { id: string; roleName: string }
type GroupLink = { id: string; role: Role }

function groupRoleNames(links: GroupLink[]) {
  return [...new Set(links.flatMap(({ role }) => role?.roleName ? [role.roleName] : []))]
}

const list = useTemplateRef('list')
const roles = useEntityOptions<Role>('/api/roles', 'إدارة المجموعات')
const roleRows = computed(() => {
  const rows: Record<string, Role[]> = {}
  for (const role of roles.options.items) {
    const page = role.roleName.replace(/^(عرض|إدارة) /, '')
    rows[page] ??= []
    if (role.roleName.startsWith('عرض ')) rows[page].unshift(role)
    else rows[page].push(role)
  }
  return rows
})

const form = reactive(useEntityForm('/api/groups', () => ({
  groupName: '',
  roleIds: [] as string[],
  existingRoles: [] as { id: string; roleGuid: string }[],
  notes: '',
})))

function editGroup(row: Row) {
  const existingRoles = (row.groupRoles as GroupLink[]).map(link => ({
    id: link.id,
    roleGuid: link.role.id,
  }))
  form.edit({
    id: row.id,
    groupName: row.groupName,
    notes: row.notes ?? '',
    existingRoles,
    roleIds: existingRoles.map(link => link.roleGuid),
  })
}

const groupPayload = computed(() => ({
  groupName: form.data.groupName,
  notes: form.data.notes,
  groupRoles: form.data.roleIds.map(roleGuid =>
    form.data.existingRoles.find(link => link.roleGuid === roleGuid) ?? { roleGuid }
  ),
}))

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'roleName', label: 'اسم الصلاحية' },
]

const columns = [
  { key: 'groupName', title: 'اسم المجموعة', width: 23 },
  { key: 'groupRoles', title: 'الصلاحيات', width: 54 },
  { key: 'notes', title: 'الملاحظات', width: 23 },
]
</script>

<template>
  <section>
    <PageActions type="مجموعة" :can-add="hasPermission('إدارة المجموعات')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة المجموعات')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="مجموعة"
      :endpoint="form.endpoint"
      :data="groupPayload"
      @open="roles.load"
      @inserted="form.reset"
      @saved="list?.reload()"
    >
      <v-text-field v-model="form.data.groupName" label="اسم المجموعة" :rules="groupRules.groupName" />
      <v-progress-linear v-if="roles.options.loading" indeterminate color="primary" aria-label="تحميل الصلاحيات" />
      <v-alert v-else-if="roles.options.errorMessages" type="error" variant="tonal">
        {{ roles.options.errorMessages }}
      </v-alert>
      <fieldset v-else class="border-0 ma-0 pa-0">
        <legend class="font-weight-bold mb-1">الصلاحيات</legend>
        <div v-for="(row, page) in roleRows" :key="page" class="permission-options">
          <v-checkbox
            v-for="role in row"
            :key="role.id"
            v-model="form.data.roleIds"
            multiple
            :value="role.id"
            :label="role.roleName"
            color="primary"
            density="compact"
            hide-details
          />
        </div>
      </fieldset>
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
      :form="form"
      :can-manage="hasPermission('إدارة المجموعات')"
      ref="list" endpoint="/api/groups/GetPaged" :columns="columns" :query="query"
      @edit="editGroup"
      @delete="row => form.confirmDelete(row.id, row.groupName)"
    >
      <template #[`item.groupRoles`]="{ value }">
        <div class="d-flex flex-wrap ga-1">
          <v-chip
            v-for="name in groupRoleNames(value)"
            :key="name"
            color="primary"
            size="small"
            variant="tonal"
          >
            {{ name }}
          </v-chip>
        </div>
      </template>
    </EntityList>
  </section>
</template>

<style scoped>
@media (min-width: 600px) {
  .permission-options {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 0 1rem;
  }
}
</style>
