import { expect, test, type Page } from "@playwright/test";

// Checks that the deliberate-bug toggles (see README) still surface through the Blazor UI.
// Not part of the original React suite: added for the Blazor port.

const API = process.env.API_URL ?? "http://localhost:5081";
const ADMIN = { "x-admin-key": process.env.ADMIN_API_KEY ?? "dev-admin-key" };

async function setFlags(request: import("@playwright/test").APIRequestContext, flags: Record<string, boolean>) {
  const res = await request.put(`${API}/api/admin/flags`, { headers: ADMIN, data: { flags } });
  expect(res.ok()).toBeTruthy();
}

test.beforeEach(async ({ request }) => {
  expect((await request.post(`${API}/api/admin/reset`, { headers: ADMIN })).ok()).toBeTruthy();
});

test.afterAll(async ({ request }) => {
  await request.post(`${API}/api/admin/reset`, { headers: ADMIN });
});

async function login(page: Page) {
  await page.goto("/account");
  await page.getByTestId("auth-email").fill("demo@gymshop.test");
  await page.getByTestId("auth-password").fill("Demo123!");
  await page.getByTestId("auth-submit").click();
  await expect(page.getByTestId("account-name")).toBeVisible();
}

async function addStraps(page: Page, quantity: number) {
  await page.goto("/products/forge-lifting-straps");
  await page.getByTestId("size-one-size").click();
  await page.getByTestId("quantity").selectOption(String(quantity));
  await page.getByTestId("add-to-cart").click();
  await expect(page.getByTestId("add-to-cart-feedback")).toContainText(`Added ${quantity}`);
}

test("cart_total_wrong: a line total ignores the quantity", async ({ page, request }) => {
  await setFlags(request, { cart_total_wrong: true });
  await addStraps(page, 2);
  await page.goto("/cart");
  await expect(page.getByTestId("cart-line-qty")).toHaveText("2");
  await expect(page.getByTestId("cart-line-total")).toHaveText("€14.00"); // should be €28.00
});

test("no bug flags: the same cart is priced correctly", async ({ page }) => {
  await addStraps(page, 2);
  await page.goto("/cart");
  await expect(page.getByTestId("cart-line-total")).toHaveText("€28.00");
  await expect(page.getByTestId("cart-shipping")).toHaveText("€7.90");
});

test("checkout_500: placing an order fails", async ({ page, request }) => {
  await setFlags(request, { checkout_500: true });
  await login(page);
  await addStraps(page, 1);
  await page.goto("/cart");
  for (const [id, v] of [["address", "Storgatan 12"], ["city", "Stockholm"], ["postalCode", "111 29"], ["country", "Sweden"]])
    await page.getByTestId(`shipping-${id}`).fill(v);
  await page.getByTestId("checkout-submit").click();
  await expect(page.getByTestId("cart-error")).toBeVisible();
  await expect(page.getByTestId("order-confirmation")).toHaveCount(0);
});

test("stock_ignored: more than the available stock can be added", async ({ page, request }) => {
  // Stride High-Waist Leggings, Black, size S has exactly 1 left.
  const addLeggings = async () => {
    await page.goto("/products/stride-high-waist-leggings");
    await page.getByTestId("size-s").click();
    await page.getByTestId("add-to-cart").click();
  };
  await login(page);
  await addLeggings();
  await expect(page.getByTestId("add-to-cart-feedback")).toContainText("Added 1");
  await addLeggings();
  await expect(page.getByTestId("add-to-cart-feedback")).toContainText("Only 1 left"); // stock is respected...

  await setFlags(request, { stock_ignored: true });
  await addLeggings();
  await expect(page.getByTestId("add-to-cart-feedback")).toContainText("Added 1"); // ...until the bug is switched on
});

test("login_wrong_error: the error messages are swapped", async ({ page, request }) => {
  await setFlags(request, { login_wrong_error: true });
  await page.goto("/account");
  await page.getByTestId("auth-email").fill("demo@gymshop.test");
  await page.getByTestId("auth-password").fill("wrong-password");
  await page.getByTestId("auth-submit").click();
  await expect(page.getByTestId("auth-error")).toHaveText("No account found with that email.");
});
