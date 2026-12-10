# Architecture

Gym Shop is a layered storefront: a Blazor web application presents the shopping experience and proxies requests to an ASP.NET Core REST/SSE backend. The backend manages catalog, identity, carts, orders, persistence, and AI support chat. Playwright E2E tests and Node.js utilities validate the running system and provide deterministic chat API mocking.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core REST and SSE API for persistence, authentication, catalog, cart, orders, administration, and AI-powered customer support. | [AI] |
| `web/GymShop.Web` | Blazor storefront with catalog, cart, account and checkout experiences, plus a streaming AI support widget. | [AI] |
| `e2e` | Playwright tests covering storefront journeys, bug flags, and AI chat behavior. | [AI] |
| `scripts` | Node.js utilities for API smoke testing and deterministic mocking of the Anthropic Messages API. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
