import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import './assets/typography.css'
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { createVuetify } from 'vuetify'

import { ar } from 'vuetify/locale'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import App from './App.vue'
import router from './router/router'

const vuetify = createVuetify({ components, directives,  locale: {
    locale: 'ar',
    messages: { ar },
    }
  })
const app = createApp(App)
app.use(createPinia())
app.use(vuetify)
app.use(router)
app.mount('#app')
