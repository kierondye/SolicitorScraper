<script setup lang="ts">
import { onMounted, ref } from 'vue'

import LocationList from '@/components/LocationList.vue'
import { getLocations } from '@/services/locationsApi'
import type { Location } from '@/types/Location'

const locations = ref<Location[]>([])
const isLoading = ref(true)
const errorMessage = ref<string | null>(null)

onMounted(async () => {
  try {
    locations.value = await getLocations()
  } catch {
    errorMessage.value = 'The locations could not be loaded.'
  } finally {
    isLoading.value = false
  }
})
</script>

<template>
  <main>
    <h1>Solicitor Scraper</h1>

    <p v-if="isLoading">
      Loading locations…
    </p>

    <p
      v-else-if="errorMessage"
      role="alert"
    >
      {{ errorMessage }}
    </p>

    <LocationList
      v-else
      :locations="locations"
    />
  </main>
</template>