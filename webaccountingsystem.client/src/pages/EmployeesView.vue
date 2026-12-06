<script setup lang="ts">
import { ref } from 'vue'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatDate } from '../components/entityListFormat'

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
    <h1 class="text-h5 mb-4">الموظفون</h1>
    <EntityFilters search-label="اسم الموظف أو اسم المستخدم" :filters="filters" @apply="query = $event" />
    <EntityList endpoint="/api/employees/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
