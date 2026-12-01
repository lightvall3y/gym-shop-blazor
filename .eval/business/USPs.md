# Unique selling propositions

_Each USP is sourced to a business document (verbatim) and mapped to the components that deliver it._

## Gia AI chatbot

The AI powers the Gia chatbot, which streams chat responses and can use tools.

- **Sources:**
  - `About_the_organisation.md`: "The AI powers the Gia chatbot, which streams chat responses and can use tools."
- **Delivered by:**
  - `scripts/mock-anthropic::streamToolUse`, matched on name "tool" in streamToolUse; name "stream" in streamToolUse
  - `scripts/mock-anthropic::streamText`, matched on name "stream" in streamText

## Coverage

- **Statements linked to code:** 1 of 2 · rule: 0/1 · usp: 1/1
- **Artifacts reached from the business:** 2 of 165 linkable artifacts in the scan
- **How the links were made:** candidates from names, paths, routes and endpoints in your own code, confirmed by the model.

### Reach by area

- Gym Shop.Api: 0 of 82
- Gym Shop.Web: 0 of 54
- Scripts: 2 of 9
- E2e: 0 of 8
- Account: 0 of 2
- Cart: 0 of 2
- Home: 0 of 2
- Not Found: 0 of 2
- Product Detail: 0 of 2
- Products: 0 of 2

### Linked to nothing (1)

- **rule** Payments and shipping are not real.: 2 candidate(s) were offered and the model confirmed none of them.

## Gaps

_None. All material was sourced._
