<script setup lang="ts">
import { computed } from 'vue'

import type { SolicitorAddedWithinCounts } from '@/utils/solicitorAddedWithin'

const props = defineProps<{
  counts: SolicitorAddedWithinCounts
}>()

const total = computed(
  () => props.counts.withinDay + props.counts.withinMonth + props.counts.overMonth,
)

const chartStyle = computed(() => {
  const withinDayEnd = (props.counts.withinDay / total.value) * 100
  const withinMonthEnd = ((props.counts.withinDay + props.counts.withinMonth) / total.value) * 100

  return {
    background: `conic-gradient(
      var(--colour-teal) 0% ${withinDayEnd}%,
      var(--colour-orange) ${withinDayEnd}% ${withinMonthEnd}%,
      var(--colour-navy) ${withinMonthEnd}% 100%
    )`,
  }
})

const chartSummary = computed(
  () =>
    `${props.counts.withinDay} added within 24 hours, ` +
    `${props.counts.withinMonth} added between 24 hours and 30 days, ` +
    `${props.counts.overMonth} added over 30 days ago.`,
)
</script>

<template>
  <figure class="added-within-chart">
    <h2>Solicitors by date added</h2>

    <div class="added-within-chart-content">
      <div
        class="added-within-chart-pie"
        :style="chartStyle"
        role="img"
        :aria-label="chartSummary"
      ></div>

      <ul class="added-within-chart-legend">
        <li>
          <span class="legend-swatch within-day" aria-hidden="true"></span>
          <span>Within 24 hours</span>
          <strong>{{ counts.withinDay }}</strong>
        </li>
        <li>
          <span class="legend-swatch within-month" aria-hidden="true"></span>
          <span>Between 24 hours and 30 days</span>
          <strong>{{ counts.withinMonth }}</strong>
        </li>
        <li>
          <span class="legend-swatch over-month" aria-hidden="true"></span>
          <span>Over 30 days ago</span>
          <strong>{{ counts.overMonth }}</strong>
        </li>
      </ul>
    </div>
  </figure>
</template>

<style scoped>
.added-within-chart {
  margin: 1.5rem 0;
  padding: clamp(1rem, 3vw, 1.5rem);
  border-radius: var(--radius-panel);
  background: var(--colour-panel);
}

.added-within-chart-content {
  display: flex;
  gap: clamp(1.5rem, 4vw, 3rem);
  align-items: center;
}

.added-within-chart-pie {
  width: min(15rem, 40vw);
  flex: 0 0 auto;
  aspect-ratio: 1;
  border-radius: 50%;
  box-shadow: inset 0 0 0 1px rgb(0 0 0 / 10%);
}

.added-within-chart-legend {
  display: grid;
  width: min(100%, 34rem);
  gap: 0.75rem;
  margin: 0;
  padding: 0;
  list-style: none;
}

.added-within-chart-legend li {
  display: grid;
  grid-template-columns: 1rem minmax(0, 1fr) auto;
  gap: 0.625rem;
  align-items: center;
}

.legend-swatch {
  width: 1rem;
  height: 1rem;
  border-radius: 0.2rem;
}

.within-day {
  background: var(--colour-teal);
}

.within-month {
  background: var(--colour-orange);
}

.over-month {
  background: var(--colour-navy);
}

@media (max-width: 40rem) {
  .added-within-chart-content {
    flex-direction: column;
    align-items: stretch;
  }

  .added-within-chart-pie {
    width: min(100%, 13rem);
    align-self: center;
  }
}
</style>
