<script setup lang="ts">
import { onMounted, ref } from 'vue'

import { getLocations } from '@/services/locationsApi'
import type { Location } from '@/types/Location'

import { getSolicitors } from '@/services/solicitorsApi'
import type { Solicitor } from '@/types/Solicitor'

const locations = ref<Location[]>([])
const selectedLocationIds = ref<string[]>([])

const maximumSelectedLocations = 5

function isLocationDisabled(id: string) {
  return (
    selectedLocationIds.value.length >=
      maximumSelectedLocations &&
    !selectedLocationIds.value.includes(id)
  )
}

function solicitorKey(solicitor: Solicitor, index: number) {
  return `${solicitor.locationId}-${index}`
}

const solicitors = ref<Solicitor[]>([])
const lastSearchedLocationIds = ref<string[] | null>(null)
const isSearching = ref(false)
const solicitorError = ref('')

async function searchSolicitors() {
  isSearching.value = true
  solicitorError.value = ''

  try {
    solicitors.value = await getSolicitors(
      selectedLocationIds.value,
    )

    lastSearchedLocationIds.value = [
      ...selectedLocationIds.value,
    ]
  } catch {
    solicitorError.value =
      'The solicitors could not be loaded. Please try again.'
  } finally {
    isSearching.value = false
  }
}

const locationError = ref('')

onMounted(async () => {
  try {
    locations.value = await getLocations()
  } catch {
    locationError.value =
      'The locations could not be loaded.'
  }
})
</script>

<template>
  <section>
    <p
      v-if="locationError"
      role="alert"
    >
      {{ locationError }}
    </p>

    <div class="location-options">
      <label
        v-for="location in locations"
        :key="location.id"
      >
        <input
          v-model="selectedLocationIds"
          type="checkbox"
          :value="location.id"
          :disabled="isLocationDisabled(location.id)"
        />

        {{ location.name }}
      </label>
    </div>

    <p>
      {{ selectedLocationIds.length }} of
      {{ maximumSelectedLocations }} locations selected
    </p>

    <button
      type="button"
      :disabled="
          selectedLocationIds.length === 0 || isSearching
      "
      @click="searchSolicitors"
    >
      {{ isSearching ? 'Searching…' : 'Search solicitors' }}
    </button>

    <table v-if="solicitors.length > 0" class="results-table">
      <thead>
          <tr>
          <th scope="col">Location</th>
          <th scope="col">Name</th>
          <th scope="col">Phone number</th>
        </tr>
      </thead>

      <tbody>
        <template
          v-for="(solicitor, index) in solicitors"
          :key="solicitorKey(solicitor, index)"
        >
          <tr>
            <td>{{ solicitor.locationName }}</td>
            <td>{{ solicitor.name }}</td>
            <td>{{ solicitor.phoneNumber }}</td>
          </tr>
        </template>
      </tbody>
    </table>

</section>
</template>