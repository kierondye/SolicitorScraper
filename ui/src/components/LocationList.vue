<script setup lang="ts">
import type { Location } from '@/types/Location'

const props = withDefaults(
  defineProps<{
    locations: Location[]
    removingLocationId?: string | null
  }>(),
  {
    removingLocationId: null,
  },
)

const emit = defineEmits<{
  remove: [id: string]
}>()

function isRemoving(id: string) {
  return props.removingLocationId === id
}
</script>

<template>
  <section aria-labelledby="locations-heading">
    <h2 id="locations-heading">Locations</h2>

    <p v-if="locations.length === 0">
      No locations have been added.
    </p>

    <ul v-else>
      <li
        v-for="location in props.locations"
        :key="location.id"
      >
        <span>{{ location.name }}</span>

        <button
          type="button"
          :disabled="isRemoving(location.id)"
          :aria-label="
            isRemoving(location.id)
              ? `Removing ${location.name}`
              : `Remove ${location.name}`
          "
          @click="emit('remove', location.id)"
        >
          {{ isRemoving(location.id) ? 'Removing…' : 'Remove' }}
        </button>
      </li>
    </ul>
  </section>
</template>