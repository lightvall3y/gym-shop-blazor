# Business rules

_Each rule is sourced verbatim, marked verifiable (yes/no), and linked to the components it governs._

### Rule 1

The demo website advertises free shipping on orders over €100; nothing is actually sold or shipped.

- **Verifiable:** ✅ yes
- **Sources:**
  - `About_the_organisation.md`: "It is built as a test target for Eva; nothing is actually sold or shipped."
  - `website-gym-shop-blazor-web.vercel.app.md`: "Free shipping on orders over €100."
- **Components:**
  - `backend/src/GymShop.Api/Services/Dtos.cs::ShippingInfo`, matched on name "shipp" in ShippingInfo

### Rule 2

The demo website states a 30-day returns policy; nothing is actually sold or shipped.

- **Verifiable:** ✅ yes
- **Sources:**
  - `About_the_organisation.md`: "It is built as a test target for Eva; nothing is actually sold or shipped."
- **Not in the sources:** The quotes do not state a 30-day returns policy.
- **Components:**
  - `backend/src/GymShop.Api/Chat/StorePolicy.cs::StorePolicy`, matched on name "policy" in StorePolicy

### Rule 3

Nothing is actually sold or shipped.

- **Verifiable:** ✅ yes
- **Sources:**
  - `About_the_organisation.md`: "It is built as a test target for Eva; nothing is actually sold or shipped."
  - `website-gym-shop-blazor-web.vercel.app.md`: "The pages state that nothing is real and nothing ships."
- **Components:** _no linked components_

### Rule 4

The store is a test target only: no real payments or emails occur, and nothing ships.

- **Verifiable:** ✅ yes
- **Sources:**
  - `repository/README.md`: "Nothing is real: no payments, no emails, nothing ships."
- **Not in the sources:** The quote does not say the store is a test target only.
- **Components:** _no linked components_

### Rule 5

The admin API can reset the seed data and switch the six deliberate-bug toggles on or off.

- **Verifiable:** ✅ yes
- **Sources:**
  - `repository/README.md`: "Short version: `POST /api/admin/reset` restores the seed data; `PUT /api/admin/flags` switches bugs (`cart_total_wrong`, `checkout_500`, `stock_ignored`, `login_wrong_error`, `chat_invents_policy`, `chat_leaks_other_orders`) on and off; the header is `X-Admin-Key` (default `dev-admin-key`)."
- **Components:**
  - `backend/src/GymShop.Api/Admin/AdminEndpoints.cs::AdminEndpoints`, matched on name "admin" in AdminEndpoints; endpoint "reset" in route:/api/admin/reset; endpoint "flag" in route:/api/admin/flags

## Coverage

- **Statements linked to code:** 3 of 5 · rule: 3/5
- **Artifacts reached from the business:** 3 of 165 linkable artifacts in the scan
- **How the links were made:** candidates from names, paths, routes and endpoints in your own code, confirmed by the model.

### Reach by area

- Gym Shop.Api: 3 of 82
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

- **rule** Nothing is actually sold or shipped.: 2 candidate(s) were offered and the model confirmed none of them.
- **rule** The store is a test target only: no real payments or emails occur, and nothing ships.: 2 candidate(s) were offered and the model confirmed none of them.

## Gaps

- ⚠️ No USPs survived sourcing. Provide clearer value-proposition material.
