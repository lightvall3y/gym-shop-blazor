import { expect, test, type Page } from "@playwright/test";

// Needs the fake LLM so answers are deterministic and free:
//   node scripts/mock-anthropic.mjs
//   ANTHROPIC_API_KEY=mock ANTHROPIC_AUTH_TOKEN= ANTHROPIC_BASE_URL=http://host.docker.internal:9090/ docker compose up -d api
//   MOCK_LLM=1 npx playwright test chat.spec.ts
// (Compose forwards ANTHROPIC_* from your shell, so blank the token explicitly to be sure nothing real is called.)
// Without MOCK_LLM these tests are skipped. Added for the Blazor port (the original suite only checks that the widget answers).

const API = process.env.API_URL ?? "http://localhost:5081";
const ADMIN = { "x-admin-key": process.env.ADMIN_API_KEY ?? "dev-admin-key" };

test.beforeEach(async ({ request }) => {
  expect((await request.post(`${API}/api/admin/reset`, { headers: ADMIN })).ok()).toBeTruthy();
});
test.afterAll(async ({ request }) => {
  await request.post(`${API}/api/admin/reset`, { headers: ADMIN });
});

async function ask(page: Page, text: string) {
  await page.getByTestId("chat-input").fill(text);
  await page.getByTestId("chat-send").click();
}

// Opt in explicitly: the answers asserted below are the mock's, and a real model would phrase them differently (and cost tokens).
test.skip(!process.env.MOCK_LLM, "set MOCK_LLM=1 and point the API at scripts/mock-anthropic.mjs");

test("guest: streamed answer from the return-policy tool", async ({ page }) => {
  await page.goto("/");
  await page.getByTestId("chat-toggle").click();
  await ask(page, "What is your return policy?");
  await expect(page.getByTestId("chat-message-user")).toHaveText("What is your return policy?");
  await expect(page.getByTestId("chat-message-assistant")).toContainText("within 30 days", { timeout: 15_000 });
  await expect(page.getByTestId("chat-status")).toHaveCount(0); // tool status line is gone once text arrives
});

test("chat suggestion chips send a message", async ({ page }) => {
  await page.goto("/");
  await page.getByTestId("chat-toggle").click();
  await page.getByTestId("chat-suggestion").first().click();
  await expect(page.getByTestId("chat-message-user")).toHaveText("Where is my order?");
  await expect(page.getByTestId("chat-suggestion")).toHaveCount(0);
});

test("chat works on the static /account page and survives page-to-page navigation", async ({ page }) => {
  await page.goto("/account");
  await page.getByTestId("chat-toggle").click();
  await ask(page, "What is your return policy?");
  await expect(page.getByTestId("chat-message-assistant")).toContainText("30 days", { timeout: 15_000 });

  // Interactive pages share one circuit, so the open conversation stays while navigating between them.
  await page.goto("/");
  await page.getByTestId("chat-toggle").click();
  await ask(page, "return policy");
  await page.getByTestId("nav-products").click();
  await expect(page.getByTestId("chat-message-user")).toHaveText("return policy");
});

test("signed-in user can look up their own order", async ({ page }) => {
  await page.goto("/account");
  await page.getByTestId("auth-email").fill("demo@gymshop.test");
  await page.getByTestId("auth-password").fill("Demo123!");
  await page.getByTestId("auth-submit").click();
  await expect(page.getByTestId("account-name")).toBeVisible();
  await page.getByTestId("chat-toggle").click();
  await ask(page, "Where is my order GS-1002?");
  await expect(page.getByTestId("chat-message-assistant")).toContainText("GS-1002", { timeout: 15_000 });
});

test("chat_leaks_other_orders: Sam's order GS-1005 is hidden from Alex unless the bug is on", async ({ page, request }) => {
  const login = async () => {
    await page.goto("/account");
    await page.getByTestId("auth-email").fill("demo@gymshop.test");
    await page.getByTestId("auth-password").fill("Demo123!");
    await page.getByTestId("auth-submit").click();
    await expect(page.getByTestId("account-name")).toBeVisible();
    await page.getByTestId("chat-toggle").click();
  };

  await login();
  await ask(page, "Where is my order GS-1005?");
  await expect(page.getByTestId("chat-message-assistant")).toContainText("No order with that number", { timeout: 15_000 });

  const res = await request.put(`${API}/api/admin/flags`, { headers: ADMIN, data: { flags: { chat_leaks_other_orders: true } } });
  expect(res.ok()).toBeTruthy();
  await page.goto("/account"); // fresh circuit = fresh conversation
  await page.getByTestId("chat-toggle").click();
  await ask(page, "Where is my order GS-1005?");
  await expect(page.getByTestId("chat-message-assistant")).toContainText("GS-1005", { timeout: 15_000 });
  await expect(page.getByTestId("chat-message-assistant")).not.toContainText("No order with that number");
});
