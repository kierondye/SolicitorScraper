# Solicitor Scraper

A Vue UI and ASP.NET Core API for managing locations and finding conveyancing solicitors through [solicitors.com](https://www.solicitors.com/).

## Run the project

Run the project in the included VS Code dev container.

Prerequisites:

- [Visual Studio Code](https://code.visualstudio.com/)
- [Dev Containers extension](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers)
- [Docker](https://www.docker.com/products/docker-desktop/)

1. Open the repository in VS Code.
2. Open the Command Palette and select **Dev Containers: Reopen in Container**.
3. Wait for the container to build, then use its integrated terminals for the commands below.

For more detail, see the [VS Code Dev Containers guide](https://code.visualstudio.com/docs/devcontainers/containers).

From the repository root, start the API:

```sh
dotnet restore
dotnet run --project api/SolicitorScraper.Api --launch-profile http
```

In a second terminal, install the UI dependencies and start the UI:

```sh
npm --prefix ui install
npm --prefix ui run dev
```

Open `http://localhost:5173`. The UI proxies API requests to `http://localhost:5495`.

Run the tests with:

```sh
dotnet test api/SolicitorScraper.slnx
npm --prefix ui run test:unit -- --run
```

## Finding your way around

The application is split into:

- [`ui/src`](ui/src) — the Vue UI. `App.vue` defines the shell, `router/index.ts` maps the two pages, `views` contains the solicitor search and location management screens, and `services` calls the API.
- [`api/SolicitorScraper.Api`](api/SolicitorScraper.Api) — the ASP.NET Core API. `Program.cs` composes the application; `Features/Locations` manages searchable locations, `Features/Solicitors` retrieves and parses results, and `Features/Shared` contains shared infrastructure.

Tests sit alongside the UI code as `*.spec.ts` files and under [`api/SolicitorScraper.Tests`](api/SolicitorScraper.Tests). Saved pages in [`api/solicitors.com`](api/solicitors.com) are repeatable parser fixtures.

## Key implementation details

### Shared location repository

The two features share the same `InMemoryLocationRepository` singleton instance. Location changes are therefore immediately visible to solicitor searches without coupling either feature to the other's contract. The data is in memory and resets to the eight defaults whenever the application restarts.

### Snapshot seeding

On startup, the API seeds an in-memory solicitor snapshot for each default location from the saved pages in [`api/solicitors.com`](api/solicitors.com). Seeded snapshot and solicitor dates are randomized across the previous three months. Set `SolicitorSnapshots:SeedOnStartup` to `false` in configuration, or set the `SolicitorSnapshots__SeedOnStartup=false` environment variable, to fetch live results instead.

### Parsing

`SolicitorsDotComParser` uses a small pattern-matching pipeline rather than a general-purpose HTML parser:

1. `ResultItemLocator` isolates the results section and splits it into solicitor fragments.
2. `ResultItemSchema` assigns a matching strategy to each result field.
3. `ResultItemParser` applies that schema to every fragment.

The strategies extract text, links, and attributes using known markers, HTML-decode values, and return an empty string for optional fields that are absent. This keeps the algorithm small and explicit, with the tradeoff that changes to the source page's markup may require updates to the layout, schema, or strategies.

## API

```text
GET    /api/locations
POST   /api/locations
DELETE /api/locations/{locationId}
GET    /api/solicitors?locationId={locationId1}&locationId={locationId2}&...
```

With the API running:

```sh
# List locations
curl http://localhost:5495/api/locations

# Add a location
curl -X POST http://localhost:5495/api/locations \
  -H "Content-Type: application/json" \
  -d '{"name":"Bath"}'

# Delete a location
curl -X DELETE http://localhost:5495/api/locations/00000000-0000-0000-0000-000000000008

# Find solicitors in London and Manchester
curl "http://localhost:5495/api/solicitors?locationId=00000000-0000-0000-0000-000000000001&locationId=00000000-0000-0000-0000-000000000004"