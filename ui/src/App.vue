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
  width: 100%;
  max-width: 90rem;
  margin-inline: auto;
  padding: clamp(1rem, 3vw, 3rem);
}

nav {
  display: flex;
  flex-wrap: wrap;
  gap: 0.75rem;
  margin-block: 2rem;
  padding-block-end: 1rem;
  border-bottom: 1px solid var(--colour-border-light);
}

nav a {
  padding: 0.5rem 1rem;
  border-radius: var(--radius-control);
  color: var(--colour-navy);
  font-weight: 700;
  text-decoration: none;
}

nav a:hover {
  background: #e6f4f8;
}

nav a.router-link-active {
  background: var(--colour-navy);
  color: white;
}
</style>