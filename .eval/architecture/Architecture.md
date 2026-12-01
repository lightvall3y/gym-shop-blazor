# Architecture

Gym Shop is a .NET store application with an ASP.NET Core API, a Blazor web frontend, and Playwright end-to-end tests. The API handles identity, catalog, cart, orders, bug flags, and AI customer support; it persists data with EF Core and PostgreSQL and connects to Anthropic for chat. The web app calls the API, while test and utility scripts exercise the store and provide an Anthropic-compatible mock.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core minimal API for store operations, authentication, PostgreSQL persistence, deliberate bug toggles, and Anthropic-powered support chat. | [AI] |
| `web/GymShop.Web` | Blazor storefront for browsing, cart and account workflows, checkout, and the streaming support chat interface. | [AI] |
| `e2e` | Playwright tests for storefront workflows, bug-flag behavior, and AI chatbot interactions. | [AI] |
| `scripts` | Node.js utilities for API smoke testing and a deterministic mock of the Anthropic Messages API. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m2["e2e"] --> m3["scripts"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
