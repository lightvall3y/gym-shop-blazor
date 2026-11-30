import { defineConfig } from "@playwright/test";

// Runs against an already running stack (docker compose up, or dotnet run + the API).
export default defineConfig({
  testDir: ".",
  testMatch: "*.spec.ts",
  timeout: 30_000,
  workers: 1, // tests share one database
  use: { baseURL: process.env.WEB_URL ?? "http://localhost:3002", trace: "retain-on-failure" },
});
