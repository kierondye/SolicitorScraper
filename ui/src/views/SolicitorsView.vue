<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

import SolicitorAddedWithinChart from '@/components/SolicitorAddedWithinChart.vue'

import { getLocations } from '@/services/locationsApi'
import { getSolicitors } from '@/services/solicitorsApi'
import type { Location } from '@/types/Location'
import type { Solicitor } from '@/types/Solicitor'
import { countSolicitorsAddedWithin, elapsedMilliseconds } from '@/utils/solicitorAddedWithin'
import { stringify } from 'csv-stringify/browser/esm/sync'

const solicitors = ref<Solicitor[]>([])
const searchCompletedAt = ref<number | null>(null)
const locations = ref<Location[]>([])
const selectedLocationIds = ref<string[]>([])

type AddedWithin = 'any' | 'day' | 'month'

const millisecondsPerDay = 24 * 60 * 60 * 1000
const addedWithinDurations: Record<Exclude<AddedWithin, 'any'>, number> = {
  day: millisecondsPerDay,
  month: 30 * millisecondsPerDay,
}

function formatDateAdded(dateAdded: string, now: number) {
  const elapsedDays = Math.floor(elapsedMilliseconds(dateAdded, now) / millisecondsPerDay)

  if (elapsedDays === 0) {
    return 'Today'
  }

  return elapsedDays === 1 ? '1 day ago' : `${elapsedDays} days ago`
}

function wasAddedWithin(dateAdded: string, addedWithin: AddedWithin, now: number) {
  if (addedWithin === 'any') {
    return true
  }

  return elapsedMilliseconds(dateAdded, now) <= addedWithinDurations[addedWithin]
}

const lastSearchedLocationIds = ref<string[] | null>(null)

const expandedSolicitorKey = ref<string | null>(null)

function solicitorKey(solicitor: Solicitor, index: number) {
  return `${solicitor.locationId}-${index}`
}

function toggleSolicitorDetails(solicitor: Solicitor, index: number) {
  const key = solicitorKey(solicitor, index)

  expandedSolicitorKey.value = expandedSolicitorKey.value === key ? null : key
}

const resultsAreOutdated = computed(() => {
  const searchedIds = lastSearchedLocationIds.value

  if (searchedIds === null) {
    return false
  }

  return (
    searchedIds.length !== selectedLocationIds.value.length ||
    selectedLocationIds.value.some((id) => !searchedIds.includes(id))
  )
})

const maximumSelectedLocations = 5

const isSearching = ref(false)
const solicitorError = ref('')
const locationError = ref('')

function isLocationDisabled(id: string) {
  return (
    isSearching.value ||
    (selectedLocationIds.value.length >= maximumSelectedLocations &&
      !selectedLocationIds.value.includes(id))
  )
}

async function searchSolicitors() {
  isSearching.value = true
  solicitorError.value = ''

  try {
    const response = await getSolicitors(selectedLocationIds.value)
    solicitors.value = response.solicitors
    searchCompletedAt.value = Date.now()

    lastSearchedLocationIds.value = [...selectedLocationIds.value]
  } catch {
    solicitorError.value = 'The solicitors could not be loaded. Please try again.'
  } finally {
    isSearching.value = false
  }
}

async function exportSolicitors() {
  const now = resultsAsOf.value
  const headers = [
    [
      'Location',
      'Name',
      'Phone number',
      'Added',
      'Address',
      'Website',
      'Email',
      'Description',
      'More information',
      'Quality marks',
    ],
  ]

  const rows = headers.concat(
    filteredSolicitors.value.map((s) => [
      s.locationName,
      s.name,
      s.phoneNumber,
      formatDateAdded(s.dateAdded, now),
      s.address,
      s.websiteUrl,
      s.email,
      s.description,
      s.moreInfoUrl,
      s.qualityMarks,
    ]),
  )

  const csv = stringify(rows)

  const blob = new Blob([csv], { type: 'text/csv' })
  const url = window.URL.createObjectURL(blob)

  const link = document.createElement('a')
  link.href = url
  link.download = 'solicitors.csv'
  link.click()

  window.URL.revokeObjectURL(url)
}

const solicitorFilter = ref('')
const addedWithinFilter = ref<AddedWithin>('any')

const resultsAsOf = computed(() => searchCompletedAt.value ?? Date.now())

const solicitorAddedWithinCounts = computed(() =>
  countSolicitorsAddedWithin(solicitors.value, resultsAsOf.value),
)

const filteredSolicitors = computed(() => {
  const query = solicitorFilter.value.trim().toLowerCase()
  const now = resultsAsOf.value

  return solicitors.value.filter((solicitor) => {
    if (!wasAddedWithin(solicitor.dateAdded, addedWithinFilter.value, now)) {
      return false
    }

    if (!query) {
      return true
    }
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

    return searchableValues.some((value) => value.toLowerCase().includes(query))
  })
})

function resolveSolicitorsUrl(url: string) {
  return new URL(url, 'https://www.solicitors.com/').toString()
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
    locationError.value = 'The locations could not be loaded.'
  }
})
</script>

<template>
  <section>
    <p v-if="locationError" role="alert">
      {{ locationError }}
    </p>

    <div class="location-options">
      <label v-for="location in locations" :key="location.id">
        <input
          v-model="selectedLocationIds"
          type="checkbox"
          :value="location.id"
          :disabled="isLocationDisabled(location.id)"
        />

        {{ location.name }}
      </label>
    </div>

    <p>{{ selectedLocationIds.length }} of {{ maximumSelectedLocations }} locations selected</p>

    <button
      type="button"
      :disabled="selectedLocationIds.length === 0 || isSearching"
      @click="searchSolicitors"
    >
      {{ isSearching ? 'Searching…' : 'Search solicitors' }}
    </button>

    <p v-if="solicitorError" role="alert">
      {{ solicitorError }}
    </p>

    <p v-if="resultsAreOutdated" role="status">
      Selection changed. Search again to update results.
    </p>

    <p
      v-if="lastSearchedLocationIds !== null && solicitors.length === 0 && !solicitorError"
      role="status"
    >
      No solicitors were found for the selected locations.
    </p>

    <button type="button" :disabled="solicitors.length === 0" @click="exportSolicitors">
      Export results...
    </button>

    <SolicitorAddedWithinChart v-if="solicitors.length > 0" :counts="solicitorAddedWithinCounts" />

    <div class="filter-results-control">
      <label for="solicitor-filter"> Filter results </label>

      <input id="solicitor-filter" v-model="solicitorFilter" type="search" />
    </div>

    <div class="added-within-control">
      <label for="added-within-filter"> Added within </label>

      <select id="added-within-filter" v-model="addedWithinFilter">
        <option value="any">Any time</option>
        <option value="day">Last 24 hours</option>
        <option value="month">Last 30 days</option>
      </select>
    </div>

    <p v-if="solicitors.length > 0 && filteredSolicitors.length === 0" role="status">
      No solicitors match your filter.
    </p>

    <table v-if="solicitors.length > 0" class="results-table">
      <colgroup>
        <col />
        <col />
        <col />
        <col class="added-column" />
        <col />
      </colgroup>

      <thead>
        <tr>
          <th scope="col">Location</th>
          <th scope="col">Name</th>
          <th scope="col">Phone number</th>
          <th scope="col" class="added-column">Added</th>
          <th scope="col">Details</th>
        </tr>
      </thead>

      <tbody>
        <template
          v-for="(solicitor, index) in filteredSolicitors"
          :key="solicitorKey(solicitor, index)"
        >
          <tr class="solicitor-row">
            <td>{{ solicitor.locationName }}</td>
            <td>{{ solicitor.name }}</td>
            <td>{{ solicitor.phoneNumber }}</td>
            <td class="added-column">
              {{ formatDateAdded(solicitor.dateAdded, resultsAsOf) }}
            </td>
            <td>
              <button
                type="button"
                :aria-expanded="expandedSolicitorKey === solicitorKey(solicitor, index)"
                :aria-label="
                  expandedSolicitorKey === solicitorKey(solicitor, index)
                    ? `Hide details for ${solicitor.name}`
                    : `Show details for ${solicitor.name}`
                "
                @click="toggleSolicitorDetails(solicitor, index)"
              >
                Details
              </button>
            </td>
          </tr>

          <tr class="added-row">
            <td colspan="5">
              <em class="added-value">
                <strong>Added:</strong>
                {{ formatDateAdded(solicitor.dateAdded, resultsAsOf) }}
              </em>
            </td>
          </tr>

          <tr
            v-if="expandedSolicitorKey === solicitorKey(solicitor, index)"
            class="solicitor-details-row"
          >
            <td colspan="5" class="solicitor-details">
              <dl>
                <dt>Address</dt>
                <dd>{{ solicitor.address }}</dd>

                <dt>Website</dt>
                <dd>
                  <a :href="solicitor.websiteUrl" target="_blank" rel="noopener noreferrer">
                    Visit website
                  </a>
                </dd>

                <dt>Email</dt>
                <dd>
                  <a :href="resolveEmailUrl(solicitor.email)"> Email </a>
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

.filter-results-control,
.added-within-control {
  display: inline-flex;
  flex-wrap: wrap;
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

.added-row {
  display: none;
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
  .results-table {
    --phone-shell-padding: clamp(1rem, 3vw, 3rem);

    display: block;
    width: calc(100% + var(--phone-shell-padding) + var(--phone-shell-padding));
    margin-inline: calc(0rem - var(--phone-shell-padding));
  }

  .results-table colgroup {
    display: none;
  }

  .results-table thead,
  .results-table tbody {
    display: block;
    width: 100%;
  }

  .results-table thead > tr,
  .results-table .solicitor-row {
    display: grid;
    grid-template-columns: repeat(4, minmax(0, 1fr));
    width: 100%;
  }

  th.added-column,
  td.added-column {
    display: none;
  }

  .results-table tbody > .solicitor-row {
    border-bottom: 0;
  }

  .added-row,
  .solicitor-details-row,
  .added-row > td,
  .solicitor-details {
    display: block;
    width: 100%;
  }

  .added-value {
    font-style: italic;
    font-synthesis: style;
  }

  .solicitor-details dl {
    display: block;
  }

  .solicitor-details dd {
    margin-block-end: 0.75rem;
  }
}
</style>
