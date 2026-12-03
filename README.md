# Gym Shop (Blazor)

The same dummy online store as `gym-shop` (gym clothes, shoes and accessories, built as a **test target for Eva**), but
with the storefront written in **C# / Blazor** instead of Next.js and React. Nothing is real: no payments, no emails,
nothing ships.

Only the frontend changed. The backend (`backend/`, ASP.NET Core 10 + EF Core + Postgres + JWT + the "Gia" chatbot) is a
copy of the original and behaves identically: same API, seed data, admin endpoints and deliberate-bug toggles. Every
`data-testid` is kept, so the original Playwright tests run unchanged against this app.

## Quick start

```bash
docker compose up --build        # first build takes a few minutes
```

Open **http://localhost:3002**.

| Service | URL / port (host) | Notes |
|---|---|---|
| Web (Blazor) | http://localhost:3002 | The only thing a browser needs. It calls the API server-side |
| API (ASP.NET Core) | http://localhost:5081 | For scripts and Eva: `/api/admin/*`, `/health` |
| Postgres 17 | localhost:5434 | user/password/db: `gymshop` |

The ports differ from the Next.js version (3001 / 5080 / 5433), so both stacks can run side by side.
Copy `.env.example` to `.env` to change ports, secrets, the chat model or the starting bugs.

Demo accounts (password for all: `Demo123!`): `demo@gymshop.test` (Alex, 4 orders), `sam@gymshop.test` (Sam, 3 orders),
`new@gymshop.test` (Nina, none). Handy seed data: *Apex Compression Tee* is sold out everywhere, *Velocity Runner* size 43
is sold out and size 42 has 2 left, *Stride High-Waist Leggings* size S has 1 left.

Pages, cart rules, the admin API and the six deliberate bugs are the same as in the original, so see its README for the
full tables. Short version: `POST /api/admin/reset` restores the seed data; `PUT /api/admin/flags` switches bugs
(`cart_total_wrong`, `checkout_500`, `stock_ignored`, `login_wrong_error`, `chat_invents_policy`, `chat_leaks_other_orders`)
on and off; the header is `X-Admin-Key` (default `dev-admin-key`).

## How the Blazor frontend works

Blazor Web App on .NET 10, **Interactive Server** rendering: pages run on the server and talk to the browser over one
SignalR connection per visitor (a "circuit").

| Next.js version | Blazor version |
|---|---|
| `/api/*` proxy route handlers that attach the JWT | **Gone.** The server calls the API itself (`ApiClient`), so the browser never sees the API or the token. Admin endpoints stay unreachable from browsers |
| HttpOnly `gs_token` cookie | HttpOnly `gs_session` cookie (ASP.NET cookie auth, SameSite=Lax, `COOKIE_SECURE=true` over HTTPS). The JWT is a claim inside the encrypted cookie |
| `AuthProvider` + `/api/auth/*` | Cascading `AuthenticationState`. `/account` is a **static server-rendered page** with plain form posts for login, register, logout and cancel order, because a cookie can only be set on a real HTTP response, not from inside a circuit |
| `CartProvider` | `CartState` service, one per circuit. Guest cart in `localStorage` (via JS interop), merged into the server cart on login |
| Chat widget reads SSE with `fetch` | `ApiClient.ChatAsync` reads the SSE stream on the server and re-renders per event |
| Tailwind via PostCSS | Tailwind **standalone CLI** (no Node). Same class names |
| `/product-image/[slug]` route | Minimal endpoint, same generated SVGs |

Two things to know:

- **No prerendering.** Interactive pages render once the circuit connects (a few hundred ms), so a button only exists once it
  works. This avoids clicks being lost, which matters for browser tests.
- **`/account` is a full page load.** Going to or from it starts a new circuit, so an open chat conversation resets there.
  Between all other pages the circuit, cart and chat conversation persist, as they did in the React app.
- A signed-in session is dropped when the API says its token is no longer valid (for example a user registered at runtime and
  then deleted by `/api/admin/reset`). That check is cached for 10 s. Seeded users keep their ids across resets, so their sessions survive.

## Chatbot

Same four ways to run it as the original (`ANTHROPIC_API_KEY`, an AI gateway via `ANTHROPIC_BASE_URL` +
`ANTHROPIC_AUTH_TOKEN`, the fake LLM `node scripts/mock-anthropic.mjs`, or nothing set: "not configured").

> **Heads-up:** `docker compose` fills those variables from **your shell's environment**. If `ANTHROPIC_AUTH_TOKEN` /
> `ANTHROPIC_BASE_URL` are set there (for example for Claude Code), the API container will use them and the chat will call a real
> model. To be sure nothing real is called, blank them: `ANTHROPIC_API_KEY= ANTHROPIC_AUTH_TOKEN= ANTHROPIC_BASE_URL= docker compose up -d api`.

## Tests

```bash
node scripts/smoke-api.mjs                     # 30 API checks against a running stack (resets data first)
cd e2e && npm install && npx playwright install chromium   # once
cd e2e && npx playwright test                  # Playwright against http://localhost:3002
```

- `e2e/shop.spec.ts`: the original 5 browser tests, unchanged except for the API port.
- `e2e/bugs.spec.ts`: checks that four of the bug toggles surface through the UI.
- `e2e/chat.spec.ts`: streaming, tool use, the order-ownership bug, and the widget on the static `/account` page. These assert the
  mock LLM's wording, so they are skipped unless `MOCK_LLM=1`:

```bash
node scripts/mock-anthropic.mjs &
ANTHROPIC_API_KEY=mock ANTHROPIC_AUTH_TOKEN= ANTHROPIC_BASE_URL=http://host.docker.internal:9090/ docker compose up -d api
cd e2e && MOCK_LLM=1 npx playwright test
```

## Running without Docker (hot reload)

```bash
docker compose up db -d                                # just Postgres, on localhost:5434
export DATABASE_URL="Host=localhost;Port=5434;Database=gymshop;Username=gymshop;Password=gymshop"
ASPNETCORE_URLS=http://localhost:5081 dotnet run --project backend/src/GymShop.Api   # API (needs .NET 10 SDK)
scripts/build-css.sh --watch &                         # Tailwind (downloads the standalone CLI into tools/ the first time)
dotnet watch --project web/GymShop.Web                 # web on http://localhost:3002 (Development launch profile)
```

Run the web app with the Development profile (`dotnet run` / `dotnet watch` do this by default). Plain `ASPNETCORE_ENVIRONMENT=Production dotnet run`
doesn't serve the framework's static files; the published Docker image does.

`wwwroot/app.css` is generated by `scripts/build-css.sh` and committed, so `dotnet run` works without Tailwind; rebuild it after
adding new CSS classes. The Docker build regenerates it.

## Project layout

```
backend/src/GymShop.Api/    ASP.NET Core minimal APIs (unchanged copy of the original backend)
web/GymShop.Web/            Blazor Web App
  Program.cs                DI, cookie auth, HttpClient to the API, endpoints
  Services/                 ApiClient, CartState, AuthCookie, Format, ProductImageEndpoint
  Models/Dtos.cs            C# records mirroring the API's DTOs
  Components/               App.razor (shell + render modes), Layout/, Pages/, Shared/
  Styles/app.css            Tailwind input -> wwwroot/app.css
e2e/                        Playwright tests
scripts/                    smoke-api.mjs, mock-anthropic.mjs, build-css.sh
docker-compose.yml          db + api + web
```

## Deploying

Any container platform: the **web** image (`web/Dockerfile`, build context = repo root) needs `API_URL` and `COOKIE_SECURE=true` over HTTPS;
the **api** image (`backend/Dockerfile`, context = `backend/`) needs `DATABASE_URL`, `JWT_SECRET`, `ADMIN_API_KEY` as in the original.
The default `JWT_SECRET` / `ADMIN_API_KEY` are for local use only.

Differences from the Next.js version that matter when deploying:

- Blazor Server needs a **WebSocket** and, with more than one web instance, **sticky sessions** (a circuit lives on one instance).
- The login cookie is encrypted with ASP.NET Data Protection keys that live inside the container by default. Restarting the web container
  signs everyone out; several instances need a shared key ring (`PersistKeysTo...`).

### Vercel (container runtime)

Following Vercel's guide for ASP.NET on Vercel with Docker, as two projects in the same team plus a Neon Postgres:

| Project | What | Root directory | URL |
|---|---|---|---|
| `gym-shop-blazor-web` | Blazor app, built from `Dockerfile.vercel` (a copy of `web/Dockerfile`) | repo root | https://gym-shop-blazor-web.vercel.app |
| `gym-shop-blazor-api` | C# API, built from `backend/Dockerfile` | `backend` | https://gym-shop-blazor-api.vercel.app |
| `gym-shop-blazor-db` | Neon Postgres (Vercel Marketplace), connected to the API project | | |

Both projects need the framework preset **Container** (`vercel project update --framework container --yes`); without it the deploy
says "Ready" but every URL returns Vercel's 404. Env vars: web has `API_URL`, `COOKIE_SECURE=true`, `PORT=8080`; the API has `PORT=8080`,
`SEED_ON_START=false`, `JWT_SECRET`, `ADMIN_API_KEY` and the Neon variables. Generate your own secrets; never commit them.

```bash
# first time only: migrate + seed the database (the API doesn't do it on start on Vercel)
cd backend && vercel env pull /tmp/prod.env --environment production --yes
docker build -t gym-shop-api . && docker run --rm -e MIGRATE_ONLY=true \
  -e DATABASE_URL="$(grep ^DATABASE_URL_UNPOOLED= /tmp/prod.env | cut -d= -f2- | tr -d '"')" gym-shop-api
rm /tmp/prod.env

vercel deploy --prod --yes                 # in backend/  -> API
cd .. && vercel deploy --prod --yes        # in repo root -> web (uses Dockerfile.vercel + .vercelignore)
```

Keep `Dockerfile.vercel` identical to `web/Dockerfile` when you change one. Check a deployment with
`node scripts/smoke-api.mjs <api-url> <admin-key>` and
`WEB_URL=... API_URL=... ADMIN_API_KEY=... npx playwright test` in `e2e/` (both reset that database).

What was verified on Vercel: all browser tests pass; the browser connects over WebSockets; Vercel cuts a connection after about
5 minutes and Blazor reconnects by itself, and an idle page still worked afterwards (tested with one visitor).
Not verified: many concurrent visitors. Without sticky sessions, a reconnect that lands on a different instance loses the visitor's
circuit (cart in `localStorage` and a signed-in session survive, an open chat conversation does not). The first request after a quiet period is slower (scale to zero).
