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
  <form
    class="add-location-form"
    :aria-busy="props.isSubmitting"
    @submit.prevent="submitLocation"
  >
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

<style scoped>
.add-location-form {
  display: grid;
  gap: 0.75rem;
  width: 100%;
  max-width: 48rem;
}

.add-location-form label {
  font-weight: 600;
}

.add-location-form input,
.add-location-form button {
  box-sizing: border-box;
  min-height: 2.75rem;
  border-radius: 0.375rem;
  font: inherit;
}

.add-location-form input {
  min-width: 0;
  padding: 0.625rem 0.75rem;
  border: 1px solid #767676;
}

.add-location-form input[aria-invalid='true'] {
  border-color: #b42318;
}

.add-location-form button {
  padding: 0.625rem 1rem;
  border: 0;
  cursor: pointer;
}

.add-location-form button:disabled {
  cursor: not-allowed;
  opacity: 0.65;
}

.add-location-form [role='alert'] {
  margin: 0;
  color: #b42318;
}

/* On wider screens, put the input and button on one row. */
@media (min-width: 40rem) {
  .add-location-form {
    grid-template-columns: minmax(0, 1fr) auto;
    align-items: stretch;
  }

  .add-location-form label,
  .add-location-form [role='alert'] {
    grid-column: 1 / -1;
  }
}
</style>