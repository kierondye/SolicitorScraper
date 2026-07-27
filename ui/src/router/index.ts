import { createRouter, createWebHistory } from 'vue-router'

import SolicitorsView from '@/views/SolicitorsView.vue'
import LocationsView from '@/views/LocationsView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'solicitors',
      component: SolicitorsView,
    },
    {
      path: '/locations',
      name: 'locations',
      component: LocationsView,
    },
  ],
})

export default router