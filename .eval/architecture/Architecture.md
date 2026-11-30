# Architecture

Gym Shop is organized around an ASP.NET Core backend that owns catalog, authentication, cart, orders, administration, and AI chat; a Blazor Interactive Server frontend that consumes the backend API; and supporting Playwright tests and Node.js developer utilities. Chat responses stream through the backend to the web UI, while the mock Anthropic server supports offline and test scenarios.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core minimal API with EF Core/PostgreSQL, Identity/JWT authentication, commerce endpoints, runtime bug flags, and Claude-powered support chat. | [AI] |
| `web/GymShop.Web` | Blazor Interactive Server storefront for browsing, cart and checkout, account orders, and streaming support chat. | [AI] |
| `e2e` | Playwright end-to-end tests covering store journeys, bug-flag behaviors, and chat interactions. | [AI] |
| `scripts` | Node.js mock Anthropic SSE/tool-call server and command-line API smoke test utilities. | [AI] |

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
