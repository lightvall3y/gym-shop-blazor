# Unique selling propositions

_Each USP is sourced to a business document (verbatim) and mapped to the components that deliver it._

## Gym-clothing online store

Gym Shop is a dummy online store for gym clothes, shoes, and accessories.

- **Sources:**
  - `About_the_organisation.md`: "Gym Shop is a dummy online store for gym clothes, shoes, and accessories, built as a test target for Eva with a Blazor (C#) frontend."
- **Delivered by:** _no linked components_

## Test target for Eva

Eva uses Gym Shop as a test target.

- **Sources:**
  - `About_the_organisation.md`: "Eva uses it as a test target."
- **Delivered by:** _no linked components_

## AI chatbot

The store includes a chatbot that uses an AI model to respond in chat.

- **Sources:**
  - `About_the_organisation.md`: "The store includes a chatbot that uses an AI model to respond in chat."
- **Delivered by:**
  - `web/GymShop.Web/Components/Pages/Cart.razor::Cart`, matched on named by the model while reading the business documents

## Coverage

- **Statements linked to code:** 1 of 3 · usp: 1/3
- **Artifacts reached from the business:** 1 of 165 linkable artifacts in the scan
- **How the links were made:** candidates from names, paths, routes and endpoints in your own code, confirmed by the model.

### Reach by area

- Gym Shop.Api: 0 of 82
- Gym Shop.Web: 0 of 54
- Scripts: 0 of 9
- E2e: 0 of 8
- Account: 0 of 2
- Cart: 1 of 2
- Home: 0 of 2
- Not Found: 0 of 2
- Product Detail: 0 of 2
- Products: 0 of 2

### Linked to nothing (2)

- **usp** Gym-clothing online store: 2 candidate(s) were offered and the model confirmed none of them.
- **usp** Test target for Eva: Every word in it is either absent from the codebase or too common in your codebase to mean anything ("gym" in 148 artifacts, "shop" in 149 artifacts).

## Gaps

- ⚠️ No business rules survived sourcing. Provide explicit rules/constraints.
