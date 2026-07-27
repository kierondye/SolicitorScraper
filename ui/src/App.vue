<script setup lang="ts">
import { ref } from 'vue'
import LocationList from '@/components/LocationList.vue'
import type { Location } from '@/types/Location'

const locations = ref<Location[]>([
  {
    id: '1',
    name: 'Brighton',
  },
  {
    id: '2',
    name: 'Hove',
  },
])
</script>

<template>
  <main>
    <h1>Solicitor Scraper</h1>

    <LocationList :locations="locations" />
  </main>
</template>