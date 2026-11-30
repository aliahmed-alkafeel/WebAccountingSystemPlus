<script setup>

  import ModelPagination from './ModelPagination.vue'
  const desserts = [
    {
      name: 'Frozen Yogurt',
      calories: 159,
    },
    {
      name: 'Ice cream sandwich',
      calories: 237,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Eclair',
      calories: 262,
    },
    {
      name: 'Cupcake',
      calories: 305,
    },
   
  ]
</script>
<template>
  <v-table style="height: 85vh"
           fixed-header>
    <thead>
      <tr>
        <th class="text-left">
          Name
        </th>
        <th class="text-left">
          Calories
        </th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in desserts"
          :key="item.name">
        <td>{{ item.name }}</td>
        <td>{{ item.calories }}</td>
      </tr>
      <ModelPagination />
    </tbody>
  </v-table>
</template>
