import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import './assets/typography.css'
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { createRulesPlugin, createVuetify } from 'vuetify'
import { ar } from 'vuetify/locale'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import App from './App.vue'
import router from './router/router'
import { theme } from './theme'
import { validationAliases } from './validators/aliases'
import { aliases, mdi } from 'vuetify/iconsets/mdi'
import Vue3Toastify from 'vue3-toastify'
import 'vue3-toastify/dist/index.css'
import { toast } from 'vue3-toastify'
import '@/assets/toastify.css'
import "./assets/base.css"
const vuetify = createVuetify({
  icons:{
  defaultSet: 'mdi',
  aliases,
  sets:{mdi},
  },
  components,
  directives,
  theme,
  locale: {
    locale: 'ar',
    messages: { ar },
  },
})
const app = createApp(App)
app.use(createPinia())
app.use(vuetify)
app.use(router)
app.use(createRulesPlugin({ aliases: validationAliases }, vuetify.locale))
app.use(Vue3Toastify, {
  autoClose: 3000,
  position: 'bottom-center',
  rtl: true,
  transition: toast.TRANSITIONS.SLIDE,
  // theme: 'colored',
  limit: 3,
  pauseOnHover: true,
  closeOnClick: true,
  clearOnUrlChange: false,
})
app.mount('#app')
