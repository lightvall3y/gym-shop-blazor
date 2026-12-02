# Business rules

_Each rule is sourced verbatim, marked verifiable (yes/no), and linked to the components it governs._

### Rule 1

The storefront does not process real payments, send emails, or ship items.

- **Verifiable:** ✅ yes
- **Sources:**
  - `About_the_organisation.md`: "It provides a storefront with no real payments, emails, or shipping."
  - `repository/README.md`: "Nothing is real: no payments, no emails, nothing ships."
- **Components:** _no linked components_

### Rule 2

Going to or from /account starts a new circuit, so an open chat conversation resets there.

- **Verifiable:** ✅ yes
- **Sources:**
  - `repository/README.md`: "**`/account` is a full page load.** Going to or from it starts a new circuit, so an open chat conversation resets there."
- **Components:**
  - `web/GymShop.Web/Components/Pages/Account.razor::Account`, matched on name "account" in Account; path "page" in web/GymShop.Web/Components/Pages/Account.razor

### Rule 3

Between pages other than /account, the cart and chat conversation persist.

- **Verifiable:** ✅ yes
- **Sources:**
  - `repository/README.md`: "Between all other pages the circuit, cart and chat conversation persist, as they did in the React app."
- **Components:** _no linked components_

### Rule 4

A signed-in session is dropped when the API reports that its token is no longer valid; this check is cached for 10 seconds. Seeded users keep their IDs across resets, so their sessions survive.

- **Verifiable:** ✅ yes
- **Sources:**
  - `repository/README.md`: "A signed-in session is dropped when the API says its token is no longer valid (for example a user registered at runtime and then deleted by `/api/admin/reset`)."
  - `repository/README.md`: "That check is cached for 10 s."
  - `repository/README.md`: "Seeded users keep their ids across resets, so their sessions survive."
- **Components:**
  - `backend/src/GymShop.Api/Admin/AdminEndpoints.cs::AdminEndpoints`, matched on name "admin" in AdminEndpoints; endpoint "reset" in route:/api/admin/reset
  - `backend/src/GymShop.Api/Services/TokenService.cs::TokenService`, matched on name "token" in TokenService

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
