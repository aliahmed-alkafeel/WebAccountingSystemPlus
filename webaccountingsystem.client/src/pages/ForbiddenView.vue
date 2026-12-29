<template>
  <div class="d-flex flex-column align-center justify-center h-100 ga-4">
    <h1 class="text-h1 font-weight-bold">403</h1>
    <h2>غير مصرح بالوصول</h2>
    <p>ليس لديك الصلاحية اللازمة للوصول إلى هذه الصفحة.</p>

    <v-btn color="primary" :to="{ name: 'home' }" exact>
      العودة إلى الرئيسية
    </v-btn>
  </div>
</template>
