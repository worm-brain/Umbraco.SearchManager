import { expect, test } from "./support/test.js";
import { openIndexes, selectBox } from "./support/search-manager.js";

/** Umbraco Search's media index. The sample sites have no media and no other spec reads it. */
const MEDIA = "Umb_Media";

test("rebuilds an Umbraco Search index and records it in the history", async ({ page }) => {
  test.setTimeout(240_000);
  await openIndexes(page, MEDIA);

  await selectBox(page, MEDIA).click();
  await page.getByRole("button", { name: "Rebuild 1 index" }).first().click();
  await page.locator("uui-dialog-layout uui-button[look=primary]").click();

  // The Rebuilds panel follows the run through to "Done in ...".
  const panel = page.locator("search-manager-rebuilds-panel");
  await expect(
    panel
      .locator("li")
      .filter({ hasText: MEDIA })
      .getByText(/Done in/),
  ).toBeVisible({ timeout: 180_000 });

  // The details sidebar lists the run in the index's rebuild history.
  await page.getByRole("button", { name: `Details and history for ${MEDIA}` }).click();
  const history = page.locator("uui-box").filter({ hasText: "Rebuild history" });
  await expect(history.getByText("Succeeded").first()).toBeVisible();
  await expect(history.getByText(/from Search Manager/).first()).toBeVisible();
});
