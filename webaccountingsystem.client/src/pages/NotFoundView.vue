<template>
  <div class="d-flex flex-column align-center justify-center h-screen ga-4">
    <h1 class="text-h1 font-weight-bold">404</h1>
    <h2>الصفحة غير موجودة</h2>
    <p>الصفحة التي تحاول الوصول إليها غير موجودة.</p>

    <v-btn color="primary" :to="{ name: 'home' }">
      العودة إلى الرئيسية
    </v-btn>
  </div>
</template>
