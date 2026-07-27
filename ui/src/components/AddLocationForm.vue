<script setup lang="ts">
import { ref } from 'vue'

const locationName = defineModel<string>({
  default: '',
})
const validationError = ref('')

const emit = defineEmits<{
  submit: [name: string]
}>()

const props = withDefaults(
  defineProps<{
    isSubmitting?: boolean
    errorMessage?: string
  }>(),
  {
    isSubmitting: false,
    errorMessage: '',
  },
)

function submitLocation() {
  const name = locationName.value.trim()

  if (!name) {
    validationError.value = 'Enter a location name'
    return
  }

  validationError.value = ''
  emit('submit', name)
}

function clearValidationError() {
  validationError.value = ''
}
</script>

<template>
  <form @submit.prevent="submitLocation">
    <label for="location-name">Location name</label>

    <input
      id="location-name"
      v-model="locationName"
      name="locationName"
      type="text"
      :disabled="props.isSubmitting"
      :aria-invalid="Boolean(validationError)"
      aria-describedby="location-name-error"
      @input="clearValidationError"
    />

    <p v-if="validationError" id="location-name-error" role="alert">
      {{ validationError }}
    </p>

    <p
      v-else-if="props.errorMessage"
      role="alert"
      >
      {{ props.errorMessage }}
    </p>

    <button
      type="submit"
      :disabled="props.isSubmitting"
    >
      {{ props.isSubmitting ? 'Adding…' : 'Add location' }}
    </button>
  </form>
</template>