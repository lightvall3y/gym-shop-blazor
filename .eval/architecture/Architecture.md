# Architecture

GymShop is a storefront system with a Blazor web application backed by an ASP.NET Core REST and SSE API. The backend manages authentication, catalog, cart pricing, orders, bug flags, and Gia chatbot sessions, using EF Core with PostgreSQL and the Anthropic Messages API. Playwright end-to-end tests and Node.js utility scripts verify store workflows and provide an offline mock for chatbot testing.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core API providing store, admin, authentication, and streaming Gia chatbot services, backed by EF Core and PostgreSQL. | [AI] |
| `web/GymShop.Web` | Blazor Interactive Server storefront handling browsing, accounts, cart and orders, and the Gia chat interface. | [AI] |
| `e2e` | Playwright end-to-end suites validating store workflows, deliberate bug flags, and chatbot behavior. | [AI] |
| `scripts` | Node.js utilities for backend HTTP smoke testing and mocking Anthropic's streaming Messages API. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
