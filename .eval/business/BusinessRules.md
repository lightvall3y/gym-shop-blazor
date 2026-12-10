# Business rules

_Each rule is sourced verbatim, marked verifiable (yes/no), and linked to the components it governs._

### Rule 1

The store does not provide real payments, emails, or shipping.

- **Verifiable:** ✅ yes
- **Sources:**
  - `About_the_organisation.md`: "It provides a simulated storefront, backend API, seed data, and toggleable deliberate bugs without real payments, emails, or shipping."
  - `website-gym-shop-nextjs.vercel.app.md`: "Who it serves"
- **Components:** _no linked components_

## Coverage

- **Statements linked to code:** 0 of 2 · rule: 0/1 · usp: 0/1
- **Artifacts reached from the business:** 0 of 165 linkable artifacts in the scan
- **How the links were made:** candidates from names, paths, routes and endpoints in your own code, confirmed by the model.

### Reach by area

- Gym Shop.Api: 0 of 82
- Gym Shop.Web: 0 of 54
- Scripts: 0 of 9
- E2e: 0 of 8
- Account: 0 of 2
- Cart: 0 of 2
- Home: 0 of 2
- Not Found: 0 of 2
- Product Detail: 0 of 2
- Products: 0 of 2

### Linked to nothing (2)

- **usp** Blazor-based test storefront: 4 candidate(s) were offered and the model confirmed none of them.
- **rule** The store does not provide real payments, emails, or shipping.: 4 candidate(s) were offered and the model confirmed none of them.

## Gaps

- ⚠️ Rule "Admin endpoints are unreachable from browsers.…" was dropped: no grounded source.
- ⚠️ USP "Compatible with the original browser tests" was dropped: its cited sources do not say it. The quotes do not say the app keeps every data-testid or that the original Playwright tests run unchanged.
