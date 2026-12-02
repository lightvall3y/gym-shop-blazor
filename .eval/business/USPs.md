# Unique selling propositions

_Each USP is sourced to a business document (verbatim) and mapped to the components that deliver it._

## Gia chatbot

The Gia chatbot streams chat responses and supports tool use.

- **Sources:**
  - `About_the_organisation.md`: "Its Gia chatbot streams chat responses and supports tool use."
- **Delivered by:**
  - `scripts/mock-anthropic::streamToolUse`, matched on name "tool" in streamToolUse; name "stream" in streamToolUse; module "chatbot" in module scripts
  - `scripts/mock-anthropic::streamText`, matched on name "stream" in streamText; module "chatbot" in module scripts

## Coverage

- **Statements linked to code:** 3 of 5 · rule: 2/4 · usp: 1/1
- **Artifacts reached from the business:** 5 of 165 linkable artifacts in the scan
- **How the links were made:** candidates from names, paths, routes and endpoints in your own code, confirmed by the model.

### Reach by area

- Gym Shop.Api: 2 of 82
- Gym Shop.Web: 0 of 54
- Scripts: 2 of 9
- E2e: 0 of 8
- Account: 1 of 2
- Cart: 0 of 2
- Home: 0 of 2
- Not Found: 0 of 2
- Product Detail: 0 of 2
- Products: 0 of 2

### Linked to nothing (2)

- **rule** The storefront does not process real payments, send emails, or ship items.: 2 candidate(s) were offered and the model confirmed none of them.
- **rule** Between pages other than /account, the cart and chat conversation persist.: 2 candidate(s) were offered and the model confirmed none of them.

## Gaps

_None. All material was sourced._
