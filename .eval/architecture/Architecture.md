# Architecture

Gym Shop is organized around an ASP.NET Core minimal API backend, a Blazor Interactive Server storefront, and supporting test and developer-tooling modules. The backend owns catalog, identity, cart, order, administration, persistence, and AI chat behavior. The web app calls the backend over HTTP and presents a streaming support-chat interface. Playwright tests exercise end-to-end flows across the application, while Node.js scripts provide API smoke checks and a mock Anthropic Messages API for offline chat testing.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core minimal API providing store services, EF Core persistence, authentication, administration, and Claude-powered chat. | [AI] |
| `web/GymShop.Web` | Blazor Interactive Server storefront that uses the backend API for shopping flows and streaming support chat. | [AI] |
| `e2e` | Playwright tests covering core shopping journeys, bug-flag behavior, and AI chat interactions. | [AI] |
| `scripts` | Node.js utilities for API smoke testing and locally mocking the Anthropic streaming and tool-calling API. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
