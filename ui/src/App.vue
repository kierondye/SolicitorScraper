<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'

import LocationList from '@/components/LocationList.vue'
import AddLocationForm from '@/components/AddLocationForm.vue'
import {
  createLocation,
  deleteLocation,
  getLocations,
} from '@/services/locationsApi'
import type { Location } from '@/types/Location'

const locations = ref<Location[]>([])
const isLoading = ref(true)
const errorMessage = ref<string | null>(null)
const isAddingLocation = ref(false)
const addLocationError = ref('')
const newLocationName = ref('')
watch(newLocationName, () => {
  addLocationError.value = ''
})

onMounted(async () => {
  try {
    locations.value = await getLocations()
  } catch {
    errorMessage.value = 'The locations could not be loaded.'
  } finally {
    isLoading.value = false
  }
})

async function handleAddLocation(name: string) {
  if (isAddingLocation.value) {
    return
  }

  isAddingLocation.value = true
  addLocationError.value = ''

  try {
    const createdLocation = await createLocation(name)

    locations.value.push(createdLocation)
    newLocationName.value = ''
  } catch {
    addLocationError.value =
      'Could not add the location. Please try again.'
  } finally {
    isAddingLocation.value = false
  }
}

async function handleRemoveLocation(id: string) {
  await deleteLocation(id)

  locations.value = locations.value.filter(
    (location) => location.id !== id,
  )
}
</script>

<template>
  <main class="app-shell">
    <h1>Solicitor Scraper</h1>

    <AddLocationForm
      v-model="newLocationName"
      :is-submitting="isAddingLocation"
      :error-message="addLocationError"
      @submit="handleAddLocation"
    />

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
      :locations="locations"
      @remove="handleRemoveLocation"
    />
  </main>
</template>

<style scoped>
.app-shell {
  box-sizing: border-box;
  width: 100%;
  max-width: 72rem;
  margin-inline: auto;
  padding: clamp(1rem, 3vw, 3rem);
}
</style>