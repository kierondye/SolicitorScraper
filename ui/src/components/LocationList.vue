<script setup lang="ts">
import type { Location } from '@/types/Location'

defineProps<{
  locations: Location[]
}>()
</script>

<template>
  <section aria-labelledby="locations-heading">
    <h2 id="locations-heading">Locations</h2>

    <p v-if="locations.length === 0">
      No locations have been added.
    </p>

    <ul v-else>
      <li
        v-for="location in locations"
        :key="location.id"
      >
        {{ location.name }}
      </li>
    </ul>
  </section>
</template>