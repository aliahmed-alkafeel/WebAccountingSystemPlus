<script setup lang="ts">
import { computed, reactive, ref, useTemplateRef } from 'vue'
import PageActions from '../components/shared/PageActions.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { useDate } from 'vuetify'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Column, type Row } from '../components/shared/EntityList.vue'
import { formatDate } from '../components/shared/entityListFormat'
import { employeeRules } from '@/validators/employees'

const list = useTemplateRef('list')
const groups = useEntityOptions('/api/groups', 'عرض المجموعات')
const dates = useDate()
const form = reactive(useEntityForm('/api/employees', () => ({
  firstName: '',
  lastName: '',
  userName: '',
  email: '',
  phoneNumber: '',
  password: '',
  groupGuid: null as string | null,
  employeeStartingDate: dates.toISO(new Date()),
  employeeEndingDate: '',
  notes: '',
})))

function editEmployee(row: Row) {
  const group = row.group as { id: string } | null
  form.edit({
    ...row,
    groupGuid: group?.id ?? null,
    password: '',
    employeeStartingDate: String(row.employeeStartingDate).slice(0, 10),
    employeeEndingDate: String(row.employeeEndingDate ?? '').slice(0, 10),
  })
}

const employeePayload = computed(() => ({
  ...form.data,
  password: form.data.password || undefined,
  employeeEndingDate: form.data.employeeEndingDate || null,
}))

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'groupName', label: 'اسم المجموعة' },
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّال', falseLabel: 'غير فعّال' },
]

const columns: Column[] = [
  { key: 'firstName', title: 'الاسم الأول', width: 8 },
  { key: 'lastName', title: 'اسم العائلة', width: 8 },
  { key: 'userName', title: 'اسم المستخدم', width: 10 },
  { key: 'group.groupName', title: 'المجموعة', width: 9 },
  { key: 'phoneNumber', title: 'رقم الهاتف', width: 12 },
  { key: 'email', title: 'البريد الإلكتروني', width: 17 },
  {
    key: 'employeeStartingDate', title: 'تاريخ المباشرة', width: 12,
    value: row => formatDate(row.employeeStartingDate),
  },
  {
    key: 'employeeEndingDate', title: 'تاريخ انتهاء الخدمة', width: 12,
    value: row => formatDate(row.employeeEndingDate),
  },
  {
    key: 'isActive', title: 'الحالة', width: 12,
    value: row => row.employeeEndingDate == null ? 'على رأس العمل' : 'منتهية خدمته',
  },
]
</script>

<template>
  <section>
    <PageActions type="موظف" :can-add="hasPermission('إدارة الموظفين')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة الموظفين')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="موظف"
      :endpoint="form.endpoint"
      :data="employeePayload"
      @open="groups.load"
      @inserted="form.reset"
      @saved="list?.reload()"
    >
      <v-text-field
        v-model="form.data.firstName"
        label="الاسم الأول"
        :rules="employeeRules.firstName"
      />
      <v-text-field
        v-model="form.data.lastName"
        label="اسم العائلة"
        :rules="employeeRules.lastName"
      />
      <v-autocomplete
        v-model="form.data.groupGuid"
        v-bind="groups.options"
        item-title="groupName"
        label="المجموعة"
        :rules="employeeRules.groupGuid"
      />
      <v-text-field
        v-model="form.data.userName"
        label="اسم المستخدم"
        :rules="employeeRules.userName"
      />
      <v-text-field
        v-model="form.data.password"
        :label="form.mode === 'edit' ? 'كلمة مرور جديدة (اختياري)' : 'كلمة المرور'"
        type="password"
        autocomplete="new-password"
        :rules="employeeRules.password(form.mode, form.data.password)"
      />
      <v-text-field
        v-model="form.data.email"
        label="البريد الإلكتروني"
        type="email"
        :rules="employeeRules.email"
      />
      <v-text-field
        v-model="form.data.phoneNumber"
        label="رقم الهاتف"
        type="tel"
        :rules="employeeRules.phoneNumber"
      />
      <v-text-field
        class="half"
        v-model="form.data.employeeStartingDate"
        label="تاريخ المباشرة"
        type="date"
        :rules="employeeRules.employeeStartingDate"
      />
      <v-text-field
        class="half"
        v-model="form.data.employeeEndingDate"
        label="تاريخ انتهاء الخدمة"
        type="date"
        :rules="employeeRules.employeeEndingDate(form.data.employeeStartingDate)"
      />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="employeeRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة الموظفين')"
      v-model="form.deleteOpen"
      type="موظف"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم الموظف أو اسم المستخدم" :filters="filters" @apply="query = $event" />
    <EntityList
      :form="form"
      :can-manage="hasPermission('إدارة الموظفين')"
      ref="list" endpoint="/api/employees/GetPaged" :columns="columns" :query="query"
      @edit="editEmployee"
      @delete="row => form.confirmDelete(row.id, row.userName)"
    >
      <template #[`item.isActive`]="{ item, value }">
        <v-chip :color="item.employeeEndingDate == null ? 'success' : 'error'" size="small" variant="tonal">
          {{ value }}
        </v-chip>
      </template>
    </EntityList>
  </section>
</template>
