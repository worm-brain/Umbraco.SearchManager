import { expect, test } from "./support/test.js";
import { emptyUmbracoSearchIndexes, settled, type ApiIndex, type ApiRun } from "./support/umbraco-search-setup.js";

/**
 * Runs before the specs of an Umbraco Search sample site (a Playwright setup project, see
 * playwright.config.ts): rebuilds every Umbraco Search index that holds no documents.
 *
 * On 17 and 18, e2e/prepare.ts seeds the sample content with Umbraco Search left out, so its
 * indexes miss that content (on 19 they hold it, and only the empty media and member indexes are
 * rebuilt). Umbraco Search's own boot rebuild only builds an index that does not exist yet, so it
 * does not fill them. Rebuilding through Search Manager's API does.
 */
test("rebuilds the empty Umbraco Search indexes", async ({ page, site }) => {
  test.setTimeout(300_000);
  await page.goto("/umbraco/section/settings");

  // On 17 and 18 the backoffice keeps its token in an httpOnly cookie and sends this placeholder,
  // which the server swaps for the cookie's token; on 19 the session cookie alone authenticates.
  // `init` is limited to a method and a string body because it is serialised into the page; a full
  // RequestInit (streams, signals) cannot cross that boundary.
  const placeholder = site.major < 19;
  const api = (path: string, init?: { method?: string; body?: string }) =>
    page.evaluate(
      async ({ path, init, placeholder }) => {
        const response = await fetch(`/umbraco/search-manager/api/v1${path}`, {
          ...init,
          credentials: "include",
          headers: {
            ...(placeholder ? { authorization: "Bearer [redacted]" } : {}),
            "content-type": "application/json",
          },
        });
        return { status: response.status, body: response.status === 200 ? await response.json() : null };
      },
      { path, init, placeholder },
    );

  const indexes = await api("/indexes");
  expect(indexes.status).toBe(200);
  const names = emptyUmbracoSearchIndexes(indexes.body as ReadonlyArray<ApiIndex>);
  if (names.length === 0) return;

  const queued = await api("/rebuilds", {
    method: "POST",
    body: JSON.stringify({ indexNames: names, mode: "AllAtOnce" }),
  });
  expect(queued.status).toBe(200);

  await expect(async () => {
    const runs = await api("/rebuilds");
    expect(settled(runs.body as ReadonlyArray<ApiRun>, names)).toBe(true);
  }).toPass({ timeout: 240_000, intervals: [2_000, 5_000] });
});
