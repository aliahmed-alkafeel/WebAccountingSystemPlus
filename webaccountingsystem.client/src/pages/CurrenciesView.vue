<script setup lang="ts">
import { reactive, ref, useTemplateRef } from 'vue'
import AppHeader from '../components/shared/AppHeader.vue'
import EntityForm from '../components/shared/EntityForm.vue'
import DeleteEntity from '../components/shared/DeleteEntity.vue'
import { useEntityForm } from '@/composables/useEntityForm'
import { hasPermission } from '@/services/permissionService'
import EntityFilters, { type ListFilter, type ListQuery } from '../components/shared/EntityFilters.vue'
import EntityList, { type Column } from '../components/shared/EntityList.vue'
import { formatStatus } from '../components/shared/entityListFormat'
import { currencyRules } from '@/validators/currencies'

const list = useTemplateRef('list')
const form = reactive(useEntityForm('/api/currencies', () => ({
  currencyName: '',
  currencySymbol: '',
  currencyEqual: 1,
  isMain: false,
  isActive: true,
  notes: '',
})))

const query = ref<ListQuery>({})
const filters: ListFilter[] = [
  { key: 'isActive', label: 'الحالة', type: 'boolean', trueLabel: 'فعّالة', falseLabel: 'غير فعّالة' },
  { key: 'isMain', label: 'نوع العملة', type: 'boolean', trueLabel: 'رئيسية', falseLabel: 'ثانوية' },
]

const columns: Column[] = [
  { key: 'currencyName', title: 'العملة', width: 23 },
  { key: 'currencySymbol', title: 'الرمز', width: 12 },
  { key: 'currencyEqual', title: 'سعر الصرف', width: 16 },
  {
    key: 'isMain', title: 'نوع العملة', width: 16, sortable: false,
    value: row => row.isMain ? 'أساسية' : 'ثانوية',
  },
  {
    key: 'isActive', title: 'الحالة', width: 14, sortable: false,
    value: row => formatStatus(row.isActive),
  },
  { key: 'notes', title: 'الملاحظات', sortable: false },
]
</script>

<template>
  <section>
    <AppHeader type="عملة" :can-add="hasPermission('إدارة العملات')" @add="form.insert()" />
    <EntityForm
      v-if="hasPermission('إدارة العملات')"
      v-model="form.formOpen"
      :mode="form.mode"
      type="عملة"
      :endpoint="form.endpoint"
      :data="form.data"
      @inserted="form.reset"
      @saved="list?.reload()"
    >
      <v-text-field
        class="half"
        v-model="form.data.currencyName"
        label="اسم العملة"
        :rules="currencyRules.currencyName"
      />
      <v-text-field
        class="half"
        v-model="form.data.currencySymbol"
        label="رمز العملة"
        :rules="currencyRules.currencySymbol"
      />
      <v-checkbox
        class="half"
        v-model="form.data.isMain"
        label="عملة رئيسية"
        hide-details
        @update:model-value="main => { if (main) form.data.currencyEqual = 1 }"
      />
      <v-checkbox class="half" v-model="form.data.isActive" label="فعّالة" hide-details />
      <v-text-field
        v-model.number="form.data.currencyEqual"
        label="سعر الصرف"
        type="number"
        step="0.000001"
        :readonly="form.data.isMain"
        :rules="currencyRules.currencyEqual(form.data.isMain)"
      />
      <v-textarea v-model="form.data.notes" label="الملاحظات" rows="2" :rules="currencyRules.notes" />
    </EntityForm>
    <DeleteEntity
      v-if="hasPermission('إدارة العملات')"
      v-model="form.deleteOpen"
      type="عملة"
      :endpoint="form.endpoint"
      :name="form.recordName"
      @deleted="list?.reload()"
    />
    <EntityFilters search-label="اسم العملة أو رمزها" :filters="filters" @apply="query = $event" />
    <EntityList
      :form="form"
      :can-manage="hasPermission('إدارة العملات')"
      ref="list" endpoint="/api/currencies/GetPaged" :columns="columns" :query="query"
      @edit="form.edit"
      @delete="row => form.confirmDelete(row.id, row.currencyName)"
    >
      <template #[`item.isMain`]="{ item, value }">
        <v-chip :color="item.isMain ? 'primary' : 'info'" size="small" variant="tonal">
          {{ value }}
        </v-chip>
      </template>
    </EntityList>
  </section>
</template>
