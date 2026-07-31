<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

import SolicitorResults from '@/components/SolicitorResults.vue'
import SolicitorSearchForm from '@/components/SolicitorSearchForm.vue'
import { getLocations } from '@/services/locationsApi'
import { getSolicitors } from '@/services/solicitorsApi'
import type { Location } from '@/types/Location'
import type { Solicitor } from '@/types/Solicitor'

const locations = ref<Location[]>([])
const selectedLocationIds = ref<string[]>([])
const solicitors = ref<Solicitor[]>([])
const searchCompletedAt = ref<number | null>(null)
const lastSearchedLocationIds = ref<string[] | null>(null)
const isSearching = ref(false)
const solicitorError = ref('')
const locationError = ref('')

const resultsAreOutdated = computed(() => {
  const searchedIds = lastSearchedLocationIds.value
  if (searchedIds === null) return false

  return (
    searchedIds.length !== selectedLocationIds.value.length ||
    selectedLocationIds.value.some((id) => !searchedIds.includes(id))
  )
})

async function searchSolicitors(locationIds: string[]) {
  isSearching.value = true
  solicitorError.value = ''

  try {
    const response = await getSolicitors(locationIds)
    solicitors.value = response.solicitors
    searchCompletedAt.value = Date.now()
    lastSearchedLocationIds.value = [...locationIds]
  } catch {
    solicitorError.value = 'The solicitors could not be loaded. Please try again.'
  } finally {
    isSearching.value = false
  }
}

onMounted(async () => {
  try {
    locations.value = await getLocations()
  } catch {
    locationError.value = 'The locations could not be loaded.'
  }
})
</script>

<template>
  <section>
    <p v-if="locationError" role="alert">{{ locationError }}</p>

    <SolicitorSearchForm
      v-model="selectedLocationIds"
      :locations="locations"
      :is-searching="isSearching"
      @search="searchSolicitors"
    />

    <p v-if="solicitorError" role="alert">{{ solicitorError }}</p>

    <SolicitorResults
      :solicitors="solicitors"
      :has-searched="lastSearchedLocationIds !== null"
      :results-are-outdated="resultsAreOutdated"
      :results-as-of="searchCompletedAt ?? Date.now()"
    />
  </section>
</template>
