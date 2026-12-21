<script setup lang="ts">
import { useDisplay } from 'vuetify'

const page = defineModel<number>('page', { required: true })
const itemsPerPage = defineModel<number>('itemsPerPage', { required: true })

defineProps<{
  itemsLength: number
  pageCount: number
}>()

const { xs } = useDisplay()
</script>

<template>
  <div class="pagination-container">
    <div class="pagination">

      <div class="info">
        {{ itemsLength ? (page - 1) * itemsPerPage + 1 : 0 }}
        إلى {{ Math.min(page * itemsPerPage, itemsLength) }}
        من أصل {{ itemsLength }}
      </div>

      <v-pagination
        v-model="page"
        class="page-navigation"
        :length="pageCount"
        :total-visible="xs ? 3 : 5"
        :show-first-last-page="!xs"
        :density="xs ? 'compact' : 'comfortable'"
      />

      <div class="page-size">
        <span>عدد العناصر لكل صفحة:</span>

        <v-select
          v-model="itemsPerPage"
          :items="[10, 25, 50]"
          density="compact"
          variant="outlined"
          hide-details
          aria-label="عدد العناصر لكل صفحة"
        />
      </div>

    </div>
  </div>
</template>

<style scoped>
.pagination-container {
  container-type: inline-size;
}

.pagination {
  display: grid;
  grid-template-columns: 1fr auto 1fr;
  grid-template-areas: "info navigation size";
  align-items: center;
  gap: 12px;
  padding: 8px 16px;
  border-block-start: 1px solid rgb(var(--v-theme-outline));
}

.info {
  grid-area: info;
  justify-self: start;
}

.page-navigation {
  grid-area: navigation;
  justify-self: center;
}

.page-size {
  grid-area: size;
  justify-self: end;
  display: flex;
  align-items: center;
  gap: 8px;
}

.page-size .v-select {
  width: 85px;
}

.page-navigation :deep(.v-btn) {
  font-weight: 400;
  color: rgba(var(--v-theme-on-surface), 0.7) !important;
}

/* المساحات المتوسطة */
@container (max-width: 850px) {
  .pagination {
    grid-template-columns: 1fr 1fr;
    grid-template-areas:
    "navigation navigation"
      "info size";
  }
}

/* المساحات الصغيرة */
@container (max-width: 450px) {
  .pagination {
    grid-template-columns: 1fr;
    grid-template-areas:
    "navigation"
      "info"
      "size";
  }

  .info,
  .page-size {
    justify-self: center;
  }
}
</style>
