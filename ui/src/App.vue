<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
</script>

<template>
  <main class="app-shell">
    <h1>Solicitor Scraper</h1>

    <nav aria-label="Main navigation">
      <RouterLink to="/">
        Find solicitors
      </RouterLink>

      <RouterLink to="/locations">
        Manage locations
      </RouterLink>
    </nav>

    <RouterView />
  </main>
</template>

<style scoped>
.app-shell {
  box-sizing: border-box;
  width: 100%;
  max-width: 72rem;
  margin-inline: auto;
  padding: clamp(1rem, 3vw, 3rem);
}
</style>