# Architecture

Gym Shop is split into an ASP.NET Core REST/SSE backend, a Blazor storefront, and supporting test utilities. The storefront communicates with the backend through a typed API client; Playwright E2E tests and Node scripts exercise the application and its AI chat integration.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core API for identity, catalog, carts, orders, database setup, bug flags, and streamed AI customer support. | [AI] |
| `web/GymShop.Web` | Blazor storefront for shopping and account flows, with typed backend access and an interactive AI chat widget. | [AI] |
| `e2e` | Playwright tests for shopping journeys, deliberate bug toggles, authentication, and chat behavior. | [AI] |
| `scripts` | Node utilities that mock Anthropic streaming/tool calls and run API smoke tests. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
