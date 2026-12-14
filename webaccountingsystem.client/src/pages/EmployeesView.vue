<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { useDate } from 'vuetify'
import { createEmployeeRules as rules } from '@/validators/employees'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'

const list = useTemplateRef('list')
const groups = useEntityOptions('/api/groups')
const employee = ref({
  firstName: '',
  lastName: '',
  userName: '',
  email: '',
  phoneNumber: '',
  password: '',
  groupGuid: null as string | null,
  employeeStartingDate: useDate().toISO(new Date()),
  employeeEndingDate: '',
  notes: '',
})

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'groupName', label: 'اسم المجموعة' },
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّال', falseLabel: 'غير فعّال' },
]

const columns: Column[] = [
  { key: 'firstName', title: 'الاسم الأول', width: 9 },
  { key: 'lastName', title: 'اسم العائلة', width: 9 },
  { key: 'username', title: 'اسم المستخدم', width: 10, sortable: false },
  { key: 'group.groupName', title: 'المجموعة', width: 11 },
  { key: 'phoneNumber', title: 'رقم الهاتف', width: 12, sortable: false },
  { key: 'email', title: 'البريد الإلكتروني', width: 15, sortable: false },
  {
    key: 'employeeStartingDate', title: 'تاريخ المباشرة', width: 11, sortable: false,
    value: row => formatDate(row.employeeStartingDate),
  },
  {
    key: 'employeeEndingDate', title: 'تاريخ انتهاء الخدمة', width: 11, sortable: false,
    value: row => formatDate(row.employeeEndingDate),
  },
  {
    key: 'isActive', title: 'الحالة', sortable: false,
    value: row => row.employeeEndingDate == null ? 'على رأس العمل' : 'منتهية خدمته',
  },
]
</script>

<template>
  <section>
    <AppHeader title="الموظفون">
      <InsertEntity
        type="موظف"
        endpoint="/api/employees"
        :data="{ ...employee, employeeEndingDate: employee.employeeEndingDate || null }"
        @open="groups.load"
        @saved="list?.reload()"
      >
        <v-text-field v-model="employee.firstName" label="الاسم الأول" :rules="rules.firstName" />
        <v-text-field v-model="employee.lastName" label="اسم العائلة" :rules="rules.lastName" />
        <v-autocomplete
          v-model="employee.groupGuid"
          v-bind="groups.options"
          item-title="groupName"
          label="المجموعة"
          :rules="rules.groupGuid"
        />
        <v-text-field v-model="employee.userName" label="اسم المستخدم" :rules="rules.userName" />
        <v-text-field
          v-model="employee.password"
          label="كلمة المرور"
          type="password"
          autocomplete="new-password"
          :rules="rules.password"
        />
        <v-text-field v-model="employee.email" label="البريد الإلكتروني" type="email" :rules="rules.email" />
        <v-text-field v-model="employee.phoneNumber" label="رقم الهاتف" type="tel" :rules="rules.phoneNumber" />
        <v-text-field
          v-model="employee.employeeStartingDate"
          label="تاريخ المباشرة"
          type="date"
          :rules="rules.employeeStartingDate"
        />
        <v-text-field
          v-model="employee.employeeEndingDate"
          label="تاريخ انتهاء الخدمة"
          type="date"
          :rules="rules.employeeEndingDate(employee)"
        />
        <v-textarea v-model="employee.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="اسم الموظف أو اسم المستخدم" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/employees/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
