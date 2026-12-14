<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import InsertEntity from '../components/shared/InsertEntity.vue'
import { useEntityOptions } from '@/composables/useEntityOptions'
import { createAccountsTreeRules as rules } from '@/validators/accountsTree'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/EntityFilters.vue'
import EntityList, { type Column } from '../components/EntityList.vue'
import { formatStatus } from '../components/entityListFormat'

const list = useTemplateRef('list')
const parents = useEntityOptions('/api/accounts')
const account = ref({
  accountCode: '',
  accountName: '',
  parentGuid: null as string | null,
  isActive: true,
  notes: '',
})

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّال', falseLabel: 'غير فعّال' },
  { key: 'isLeaf', label: 'نوع العقدة', type: 'boolean', trueLabel: 'حساب فرعي', falseLabel: 'حساب رئيسي' },
]

const columns: Column[] = [
  { key: 'accountCode', title: 'رمز الحساب', width: 15 },
  { key: 'accountName', title: 'اسم الحساب', width: 24 },
  { key: 'parent.accountName', title: 'الحساب الأب', width: 20, sortable: false },
  {
    key: 'isLeaf', title: 'نوع الحساب', width: 14, sortable: false,
    value: row => row.isLeaf ? 'فرعي' : 'رئيسي',
  },
  {
    key: 'isActive', title: 'الحالة', width: 12, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader title="شجرة الحسابات">
      <InsertEntity
        type="حساب"
        endpoint="/api/accounts"
        :data="account"
        @open="parents.load"
        @saved="list?.reload()"
      >
        <v-text-field v-model="account.accountCode" label="رمز الحساب" :rules="rules.accountCode" />
        <v-text-field v-model="account.accountName" label="اسم الحساب" :rules="rules.accountName" />
        <v-autocomplete
          v-model="account.parentGuid"
          v-bind="parents.options"
          item-title="accountName"
          label="الحساب الأب"
          clearable
          :rules="rules.parentGuid"
        />
        <v-checkbox v-model="account.isActive" label="فعّال" hide-details />
        <v-textarea v-model="account.notes" label="الملاحظات" rows="2" :rules="rules.notes" />
      </InsertEntity>
    </AppHeader>
    <EntityFilters search-label="رمز الحساب أو اسمه" :filters="filters" @apply="query = $event" />
    <EntityList ref="list" endpoint="/api/accounts/GetPaged" :columns="columns" :query="query" />
  </section>
</template>
