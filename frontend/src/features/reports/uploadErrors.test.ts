import assert from "node:assert/strict";
import { test } from "node:test";
import { uploadErrorMessage } from "./uploadErrors.ts";
import { translations } from "../../i18n.ts";

for (const lang of ["fi", "en"] as const) {
  const t = translations[lang].brokerModal.errors;
  const rowWord = lang === "fi" ? "rivi" : "row";
  test(`${lang}: reconciliation deficits are localized`, () => {
    const msg = uploadErrorMessage(
      {
        code: "inventory_reconciliation_failed",
        deficits: [
          { asset: "BTC", availableQuantity: 1, requestedQuantity: 2, difference: 1, sourceRow: 5, sourceTime: "2024-01-01" },
          { asset: "ETH", availableQuantity: 0, requestedQuantity: 3, difference: 3, sourceTime: "2024-02-01" },
        ],
      },
      t,
    );
    assert.ok(msg.startsWith(t.reconciliation));
    assert.ok(msg.includes(`(${rowWord} 5, 2024-01-01)`));
    assert.ok(msg.includes(`(${rowWord} ?, 2024-02-01)`));
    assert.ok(!msg.includes("{"));
  });
  test(`${lang}: unknown or non-JSON bodies give generic message`, () => {
    for (const body of [null, undefined, "<html>boom</html>", { detail: "secret" }, { code: "other", detail: "raw" }]) {
      assert.equal(uploadErrorMessage(body, t), t.uploadFailed);
    }
  });
  test(`${lang}: reconciliation without deficits`, () => {
    assert.equal(
      uploadErrorMessage({ code: "inventory_reconciliation_failed" }, t),
      t.reconciliation,
    );
  });
}
