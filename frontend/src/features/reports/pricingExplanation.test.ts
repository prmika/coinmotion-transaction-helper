import { test } from "node:test";
import assert from "node:assert/strict";
import { getPricingExplanation, PRICING_EXAMPLES } from "./pricingExplanation.ts";
import { PRICING_CONFIG } from "./pricingConfig.ts";
import { computeQuote } from "./pricing.ts";
import { formatEur } from "../../shared/format.ts";

for (const lang of ["fi", "en"] as const) {
  test(`pricing explanation ${lang}: shows config base, minimum and matching examples`, () => {
    const e = getPricingExplanation(lang);
    assert.ok(e.baseLine.includes(formatEur(PRICING_CONFIG.baseFeeEur, lang)));
    assert.ok(e.minimumLine.includes(formatEur(PRICING_CONFIG.minVariableEur, lang)));
    assert.ok(e.minimumLine.includes(formatEur(5, lang))); // 4 + 1 = 5 € minimum
    assert.equal(e.examples.length, PRICING_EXAMPLES.length);
    PRICING_EXAMPLES.forEach(([n, avg], i) => {
      const q = computeQuote(n, n * avg);
      assert.ok(e.examples[i].includes(formatEur(q.totalEur, lang)));
      assert.ok(e.examples[i].includes(formatEur(q.variableEur, lang)));
    });
  });
  test(`pricing explanation ${lang}: changing config changes text`, () => {
    const cfg = { ...PRICING_CONFIG, baseFeeEur: 7, minVariableEur: 2 };
    const e = getPricingExplanation(lang, cfg);
    assert.ok(e.baseLine.includes(formatEur(7, lang)));
    assert.ok(e.minimumLine.includes(formatEur(9, lang)));
  });
}
