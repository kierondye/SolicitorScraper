import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import './assets/main.css'
import '@fontsource/lato/400.css'
import '@fontsource/lato/700.css'
import './assets/main.css'

const app = createApp(App)

app.use(router)

app.mount('#app')
