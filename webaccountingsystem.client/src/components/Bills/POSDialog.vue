<script setup lang="ts">
import { ref, watch } from 'vue'
import { toast } from 'vue3-toastify'
import { entityError } from '../shared/entityError'
import type { SubmitEventPromise } from 'vuetify'
import api from '@/services/api'

const open = defineModel<boolean>({ required: true })

const props = defineProps<{
  mode: 'insert' | 'edit'
  type: string
  title?: string
  endpoint: string
  data: object
}>()

const emit = defineEmits<{
  open: []
  saved: []
}>()

const field = {
  color: 'primary',
  density: 'comfortable',
  variant: 'outlined',
  hideDetails: 'auto'
}

const defaults = {
  VTextField: field,
  VTextarea: field,
  VSelect: field,
  VAutocomplete: field,
  VCheckbox: {
    color: 'primary',
    density: 'compact'
  },
}

const saving = ref(false)

watch(open, active => {
  if (active) emit('open')
})

async function save(event: SubmitEventPromise) {
  if (saving.value) return

  saving.value = true

  try {
    if (!(await event).valid) return

    if (props.mode === 'edit')
      await api.put(props.endpoint, props.data)
    else
      await api.post(props.endpoint, props.data)

    toast.success(
      props.mode === 'edit'
        ? 'تم التعديل بنجاح.'
        : 'تمت الإضافة بنجاح.'
    )

    emit('saved')
  } catch (cause) {
    toast.error(
      entityError(cause, 'تعذّر الحفظ. حاول مرة أخرى.')
    )
  } finally {
    saving.value = false
  }
}
</script>
<template>
  <v-dialog v-model="open" fullscreen persistent>

    <v-form
      :disabled="saving"
      @submit.prevent="save"
      class="pos-form"
    >

      <v-card class="insert-card pos-card">

        <!-- عنوان النافذة -->
        <header class="insert-header">

          <v-avatar color="primary" rounded="lg" size="44">
            <v-icon
              :icon="mode === 'edit' ? 'mdi-pencil-outline' : 'mdi-file-plus-outline'"
              size="25"
            />
          </v-avatar>

          <h2>
            {{ title ?? `${mode === 'edit' ? 'تعديل' : 'إضافة'} ${type}` }}
          </h2>

          <v-btn
            type="button"
            icon="mdi-close"
            aria-label="إغلاق"
            variant="text"
            color="secondary"
            size="small"
            :disabled="saving"
            @click="open = false"
          />

        </header>

        <!-- محتوى نقطة البيع -->
        <v-card-text class="pos-fields">

          <v-defaults-provider :defaults="defaults">

            <v-row>

              <!-- البحث عن المنتجات -->
              <v-col cols="12" md="5">

                <v-card variant="outlined" class="pa-4">
                  البحث عن المنتجات
                </v-card>

              </v-col>

              <!-- سلة المنتجات -->
              <v-col cols="12" md="7">

                <v-card variant="outlined" class="pa-4">
                  سلة المنتجات
                </v-card>

              </v-col>

            </v-row>

            <v-divider class="my-4" />

            <!-- معلومات الفاتورة -->
            <v-card variant="outlined" class="pa-4">
              معلومات الفاتورة
            </v-card>

          </v-defaults-provider>

        </v-card-text>

        <!-- الإجمالي وأزرار التحكم -->
        <v-card-actions class="insert-actions pos-actions">

          <span class="text-h5 font-weight-bold text-primary">
            الإجمالي: 0
          </span>

          <v-spacer />

          <v-btn
            type="button"
            class="insert-button"
            variant="outlined"
            :disabled="saving"
            @click="open = false"
          >
            إغلاق
          </v-btn>

          <v-btn
            type="submit"
            class="insert-button"
            color="primary"
            variant="flat"
            prepend-icon="mdi-check"
            :loading="saving"
            disabled
          >
            حفظ
          </v-btn>

        </v-card-actions>

      </v-card>

    </v-form>

  </v-dialog>
</template>
