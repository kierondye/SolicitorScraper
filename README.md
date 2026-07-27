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

- [`ui/src`](ui/src) — the Vue UI. `App.vue` defines the shell, and `services` calls the API.
- [`api/SolicitorScraper.Api`](api/SolicitorScraper.Api) — the ASP.NET Core API. `Program.cs` composes the application; `Features/Locations` manages searchable locations.

Tests sit alongside the UI code as `*.spec.ts` files and under [`api/SolicitorScraper.Tests`](api/SolicitorScraper.Tests) for the API code. Saved pages in [`api/solicitors.com`](api/solicitors.com) are used for mocking solicitors.com HTTP responses.