<script setup lang="ts">
import type { Location } from '@/types/Location'

const maximumSelectedLocations = 5

const props = defineProps<{
  locations: Location[]
  modelValue: string[]
  isSearching: boolean
}>()

const emit = defineEmits<{
  'update:modelValue': [locationIds: string[]]
  search: [locationIds: string[]]
}>()

function updateSelection(event: Event) {
  const input = event.target as HTMLInputElement
  const locationIds = input.checked
    ? [...props.modelValue, input.value]
    : props.modelValue.filter((id) => id !== input.value)

  emit('update:modelValue', locationIds)
}

function isLocationDisabled(id: string) {
  return (
    props.isSearching ||
    (props.modelValue.length >= maximumSelectedLocations && !props.modelValue.includes(id))
  )
}

function search() {
  emit('search', [...props.modelValue])
}
</script>

<template>
  <form @submit.prevent="search">
    <div class="location-options">
      <label v-for="location in locations" :key="location.id">
        <input
          type="checkbox"
          :value="location.id"
          :checked="modelValue.includes(location.id)"
          :disabled="isLocationDisabled(location.id)"
          @change="updateSelection"
        />

        {{ location.name }}
      </label>
    </div>

    <p>{{ modelValue.length }} of {{ maximumSelectedLocations }} locations selected</p>

    <button
      data-test="search-solicitors"
      type="submit"
      :disabled="modelValue.length === 0 || isSearching"
      @click.prevent="search"
    >
      {{ isSearching ? 'Searching…' : 'Search solicitors' }}
    </button>
  </form>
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
</style>
