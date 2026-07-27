<script setup lang="ts">
import { onMounted, ref } from 'vue'

import { getLocations } from '@/services/locationsApi'
import type { Location } from '@/types/Location'

const locations = ref<Location[]>([])
const selectedLocationIds = ref<string[]>([])

const maximumSelectedLocations = 5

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
    >
      Search solicitors
    </button>

  </section>
</template>