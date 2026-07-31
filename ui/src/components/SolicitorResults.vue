<script setup lang="ts">
import { computed, ref } from 'vue'

import SolicitorAddedWithinChart from '@/components/SolicitorAddedWithinChart.vue'
import { downloadSolicitorsCsv } from '@/services/solicitorCsv'
import type { Solicitor } from '@/types/Solicitor'
import { countSolicitorsAddedWithin, elapsedMilliseconds } from '@/utils/solicitorAddedWithin'

type AddedWithin = 'any' | 'day' | 'month'

const millisecondsPerDay = 24 * 60 * 60 * 1000
const addedWithinDurations: Record<Exclude<AddedWithin, 'any'>, number> = {
  day: millisecondsPerDay,
  month: 30 * millisecondsPerDay,
}

const props = defineProps<{
  solicitors: Solicitor[]
  hasSearched: boolean
  resultsAreOutdated: boolean
  resultsAsOf: number
}>()

const filter = ref('')
const addedWithinFilter = ref<AddedWithin>('any')
const expandedSolicitorKey = ref<string | null>(null)

const searchableFields = [
  'name',
  'address',
  'phoneNumber',
  'websiteUrl',
  'email',
  'description',
  'moreInfoUrl',
  'qualityMarks',
  'locationName',
] as const satisfies readonly (keyof Solicitor)[]

const filteredSolicitors = computed(() => {
  const query = filter.value.trim().toLowerCase()

  return props.solicitors.filter((solicitor) => {
    if (
      addedWithinFilter.value !== 'any' &&
      elapsedMilliseconds(solicitor.dateAdded, props.resultsAsOf) >
        addedWithinDurations[addedWithinFilter.value]
    ) {
      return false
    }

    return (
      !query || searchableFields.some((field) => solicitor[field].toLowerCase().includes(query))
    )
  })
})

const addedWithinCounts = computed(() =>
  countSolicitorsAddedWithin(props.solicitors, props.resultsAsOf),
)

function formatDateAdded(dateAdded: string) {
  const elapsedDays = Math.floor(
    elapsedMilliseconds(dateAdded, props.resultsAsOf) / millisecondsPerDay,
  )
  if (elapsedDays === 0) return 'Today'
  return elapsedDays === 1 ? '1 day ago' : `${elapsedDays} days ago`
}

function toggleDetails(solicitor: Solicitor) {
  expandedSolicitorKey.value = expandedSolicitorKey.value === solicitor.id ? null : solicitor.id
}

function resolveSolicitorsUrl(url: string) {
  return new URL(url, 'https://www.solicitors.com/').toString()
}

function resolveEmailUrl(email: string) {
  return email.includes('@') ? `mailto:${email}` : resolveSolicitorsUrl(email)
}
</script>

<template>
  <p v-if="resultsAreOutdated" role="status">Selection changed. Search again to update results.</p>

  <p v-if="hasSearched && solicitors.length === 0" role="status">
    No solicitors were found for the selected locations.
  </p>

  <button
    data-test="export-solicitors"
    type="button"
    :disabled="solicitors.length === 0"
    @click="downloadSolicitorsCsv(solicitors, formatDateAdded)"
  >
    Export results...
  </button>

  <SolicitorAddedWithinChart v-if="solicitors.length > 0" :counts="addedWithinCounts" />

  <div class="filter-results-control">
    <label for="solicitor-filter">Filter results</label>
    <input id="solicitor-filter" v-model="filter" type="search" />
  </div>

  <div class="added-within-control">
    <label for="added-within-filter">Added within</label>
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
      <template v-for="solicitor in filteredSolicitors" :key="solicitor.id">
        <tr class="solicitor-row">
          <td>{{ solicitor.locationName }}</td>
          <td>{{ solicitor.name }}</td>
          <td>{{ solicitor.phoneNumber }}</td>
          <td class="added-column">{{ formatDateAdded(solicitor.dateAdded) }}</td>
          <td>
            <button
              type="button"
              :aria-expanded="expandedSolicitorKey === solicitor.id"
              :aria-label="
                expandedSolicitorKey === solicitor.id
                  ? `Hide details for ${solicitor.name}`
                  : `Show details for ${solicitor.name}`
              "
              @click="toggleDetails(solicitor)"
            >
              Details
            </button>
          </td>
        </tr>

        <tr class="added-row">
          <td colspan="5">
            <em class="added-value"
              ><strong>Added:</strong> {{ formatDateAdded(solicitor.dateAdded) }}</em
            >
          </td>
        </tr>

        <tr v-if="expandedSolicitorKey === solicitor.id" class="solicitor-details-row">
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
              <dd><a :href="resolveEmailUrl(solicitor.email)">Email</a></dd>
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
</template>

<style scoped>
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
