# Architecture

Gym Shop is a .NET e-commerce application with a Blazor storefront backed by an ASP.NET Core API and PostgreSQL. The API owns catalog, cart, order, authentication, admin, and AI chat behavior; the storefront calls it through a typed client and presents Gia’s streaming chat. Playwright suites exercise end-to-end flows, while Node scripts provide API smoke tests and an offline Anthropic API mock.

## Modules

| module | summary | AI |
| --- | --- | --- |
| `backend/src` | ASP.NET Core API providing store operations, persistence, authentication, admin controls, and the Gia chat service. | [AI] |
| `web/GymShop.Web` | Blazor storefront using a typed API client for shopping, account flows, and streaming chat UI. | [AI] |
| `e2e` | Playwright integration tests for shopping, account, bug-flag, and chatbot behavior. | [AI] |
| `scripts` | Node utilities for backend API smoke testing and deterministic Anthropic streaming/tool-call simulation. | [AI] |

## Module dependencies

```mermaid
graph LR
  m1["web/GymShop.Web"] --> m0["backend/src"]
  m2["e2e"] --> m1["web/GymShop.Web"]
  m2["e2e"] --> m0["backend/src"]
  m3["scripts"] --> m0["backend/src"]
```

_`[AI]` marks modules with AI/LLM touchpoints (prompt files, model API calls, agent logic)._
