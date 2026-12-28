import { expect, test } from "./support/test.js";
import { openIndexes, selectBox } from "./support/search-manager.js";

/**
 * An Umbraco Search index that holds the sample content. An empty one (`Umb_Media`, `Umb_Members`) will not do:
 * Umbraco Search can refuse to swap in a rebuilt copy with no documents, and the run then ends as failed. Other
 * specs may search this index meanwhile, because the current copy serves queries until the swap.
 */
const INDEX = "Umb_PublishedContent";

test("rebuilds an Umbraco Search index and records it in the history", async ({ page }) => {
  test.setTimeout(240_000);
  await openIndexes(page, INDEX);

  await selectBox(page, INDEX).click();
  await page.getByRole("button", { name: "Rebuild 1 index" }).first().click();
  await page.locator("uui-dialog-layout uui-button[look=primary]").click();

  // The Rebuilds panel follows the run through to "Done in ...".
  const panel = page.locator("search-manager-rebuilds-panel");
  await expect(
    panel
      .locator("li")
      .filter({ hasText: INDEX })
      .getByText(/Done in/),
  ).toBeVisible({ timeout: 180_000 });

  // The details sidebar lists the run in the index's rebuild history.
  await page.getByRole("button", { name: `Details and history for ${INDEX}` }).click();
  const history = page.locator("uui-box").filter({ hasText: "Rebuild history" });
  await expect(history.getByText("Succeeded").first()).toBeVisible();
  await expect(history.getByText(/from Search Manager/).first()).toBeVisible();
});
