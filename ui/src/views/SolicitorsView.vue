<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

import { getLocations } from '@/services/locationsApi'
import { getSolicitors } from '@/services/solicitorsApi'
import type { Location } from '@/types/Location'
import type { Solicitor } from '@/types/Solicitor'
import { stringify } from 'csv-stringify/browser/esm/sync'

const solicitors = ref<Solicitor[]>([])
const locations = ref<Location[]>([])
const selectedLocationIds = ref<string[]>([])

const lastSearchedLocationIds = ref<string[] | null>(null)

const expandedSolicitorKey = ref<string | null>(null)

function solicitorKey(solicitor: Solicitor, index: number) {
  return `${solicitor.locationId}-${index}`
}

function toggleSolicitorDetails(
  solicitor: Solicitor,
  index: number,
) {
  const key = solicitorKey(solicitor, index)

  expandedSolicitorKey.value =
    expandedSolicitorKey.value === key ? null : key
}

const resultsAreOutdated = computed(() => {
  const searchedIds = lastSearchedLocationIds.value

  if (searchedIds === null) {
    return false
  }

  return (
    searchedIds.length !== selectedLocationIds.value.length ||
    selectedLocationIds.value.some(
      (id) => !searchedIds.includes(id),
    )
  )
})

const maximumSelectedLocations = 5

const isSearching = ref(false)
const solicitorError = ref('')
const locationError = ref('')

function isLocationDisabled(id: string) {
  return (
    isSearching.value ||
    (
      selectedLocationIds.value.length >=
        maximumSelectedLocations &&
      !selectedLocationIds.value.includes(id)
    )
  )
}

async function searchSolicitors() {
  isSearching.value = true
  solicitorError.value = ''

  try {
    const response = await getSolicitors(
      selectedLocationIds.value,
    )
    solicitors.value = response.solicitors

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

async function exportSolicitors() {
  const headers = [[
    "Location", "Name", "Phone number", 
    "Address", "Website", "Email", 
    "Description", "More information", 
    "Quality marks"]];
  
  const rows = headers.concat(solicitors.value.map(s => 
    [s.locationName,s.name,s.phoneNumber,s.address,s.websiteUrl,
    s.email,s.description,s.moreInfoUrl,s.qualityMarks]));

  const csv = stringify(rows);

  const blob = new Blob([csv], { type: 'text/csv' })
  const url = window.URL.createObjectURL(blob)

  const link = document.createElement('a')
  link.href = url
  link.download = 'solicitors.csv'
  link.click()

  window.URL.revokeObjectURL(url)
}

const solicitorFilter = ref('')

const filteredSolicitors = computed(() => {
  const query = solicitorFilter.value.trim().toLowerCase()

  if (!query) {
    return solicitors.value
  }

  return solicitors.value.filter((solicitor) => {
    const searchableValues = [
      solicitor.name,
      solicitor.address,
      solicitor.phoneNumber,
      solicitor.websiteUrl,
      solicitor.email,
      solicitor.description,
      solicitor.moreInfoUrl,
      solicitor.qualityMarks,
      solicitor.locationName,
    ]

    return searchableValues.some((value) =>
      value.toLowerCase().includes(query),
    )
  })
})

function resolveSolicitorsUrl(url: string) {
  return new URL(
    url,
    'https://www.solicitors.com/',
  ).toString()
}

function resolveEmailUrl(email: string) {
  if (email.includes('@')) {
    return `mailto:${email}`
  }

  return resolveSolicitorsUrl(email)
}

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

    <p
      v-if="solicitorError"
      role="alert"
    >
      {{ solicitorError }}
    </p>

    <p
      v-if="resultsAreOutdated"
      role="status"
    >
      Selection changed. Search again to update results.
    </p>

    <p
      v-if="
        lastSearchedLocationIds !== null &&
        solicitors.length === 0 &&
        !solicitorError
      "
      role="status"
    >
      No solicitors were found for the selected locations.
    </p>

    <button
      type="button"
      :disabled="
          solicitors.length === 0
      "
      @click="exportSolicitors"
    >
      Export results...
    </button>

    <label for="solicitor-filter">
      Filter results
    </label>

    <input
      id="solicitor-filter"
      v-model="solicitorFilter"
      type="search"
    />

    <p
      v-if="
        solicitors.length > 0 &&
        filteredSolicitors.length === 0
      "
      role="status"
    >
      No solicitors match your filter.
    </p>

    <table v-if="solicitors.length > 0" class="results-table">
      <thead>
          <tr>
          <th scope="col">Location</th>
          <th scope="col">Name</th>
          <th scope="col">Phone number</th>
          <th scope="col">Details</th>
        </tr>
      </thead>

      <tbody>
        <template
          v-for="(solicitor, index) in filteredSolicitors"
          :key="solicitorKey(solicitor, index)"
        >
          <tr>
            <td>{{ solicitor.locationName }}</td>
            <td>{{ solicitor.name }}</td>
            <td>{{ solicitor.phoneNumber }}</td>
            <td>
              <button
                type="button"
                :aria-expanded="
                  expandedSolicitorKey ===
                    solicitorKey(solicitor, index)
                "
                :aria-label="
                  expandedSolicitorKey ===
                    solicitorKey(solicitor, index)
                    ? `Hide details for ${solicitor.name}`
                    : `Show details for ${solicitor.name}`
                "
                @click="toggleSolicitorDetails(solicitor, index)"
              >
                Details
              </button>
            </td>
          </tr>

          <tr
            v-if="
              expandedSolicitorKey ===
                solicitorKey(solicitor, index)
            "
          >
            <td colspan="4" class="solicitor-details">
              <dl>
                <dt>Address</dt>
                <dd>{{ solicitor.address }}</dd>

                <dt>Website</dt>
                <dd>
                  <a
                    :href="solicitor.websiteUrl"
                    target="_blank"
                    rel="noopener noreferrer"
                  >
                    Visit website
                  </a>
                </dd>

                <dt>Email</dt>
                <dd>
                  <a :href="resolveEmailUrl(solicitor.email)">
                    Email
                  </a>
                </dd>

                <dt>Description</dt>
                <dd>{{ solicitor.description }}</dd>

                <dt>More information</dt>
                <dd>
                  <a
                    :href="resolveSolicitorsUrl(solicitor.moreInfoUrl)"
                    target="_blank"
                    rel="noopener noreferrer"
                  >
                    More information
                  </a>
                </dd>

                <dt>Quality marks</dt>
                <dd>{{ solicitor.qualityMarks }}</dd>
              </dl>
            </td>
          </tr>
        </template>
      </tbody>
    </table>
  </section>
</template>

<style scoped>
.location-options {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem 1rem;
}

.location-options label {
  display: inline-flex;
  gap: 0.375rem;
  align-items: center;
}

.results-table {
  width: 100%;
  margin-block-start: 1rem;
  border-collapse: collapse;
  table-layout: fixed;
}

.location-column {
  width: 20%;
}

.name-column {
  width: 40%;
}

.phone-column {
  width: 25%;
}

.details-column {
  width: 15%;
}

.results-table th,
.results-table td {
  padding: 0.625rem 0.75rem;
  overflow-wrap: anywhere;
  text-align: left;
  vertical-align: top;
}

.results-table th {
  color: var(--colour-navy);
  border-bottom: 2px solid var(--colour-teal);
}

.results-table tbody > tr {
  border-bottom: 1px solid var(--colour-border-light);
}

.solicitor-details {
  width: 100%;
  overflow-wrap: anywhere;
}

.solicitor-details dl {
  display: grid;
  grid-template-columns: 10rem minmax(0, 1fr);
  gap: 0.5rem 1rem;
  margin: 0;
}

.solicitor-details dt {
  font-weight: 700;
}

.solicitor-details dd {
  min-width: 0;
  margin: 0;
  overflow-wrap: anywhere;
}

@media (max-width: 40rem) {
  .solicitor-details dl {
    display: block;
  }

  .solicitor-details dd {
    margin-block-end: 0.75rem;
  }
}
</style>