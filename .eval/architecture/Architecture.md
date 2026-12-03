# Architecture

Gym Shop is a multi-tier demo e-commerce system. The Blazor web frontend calls an ASP.NET Core API for authentication, catalog, cart, orders, and AI support chat. The API persists application data with Entity Framework Core and PostgreSQL, and its chat service connects to the Anthropic Messages API. Playwright tests and Node.js utilities support end-to-end validation, smoke testing, and deterministic chat testing.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core API for identity, catalog, cart pricing, orders, admin bug flags, persistence, and Anthropic-powered customer support. | [AI] |
| `web/GymShop.Web` | Blazor storefront for browsing products, managing carts and accounts, checking out, and interacting with streamed support chat. | [AI] |
| `e2e` | Playwright browser tests covering shopping workflows, deliberate bug toggles, and AI chat behavior. | [AI] |
| `scripts` | Node.js utilities for API smoke tests and a mock Anthropic Messages API supporting deterministic chat testing. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
