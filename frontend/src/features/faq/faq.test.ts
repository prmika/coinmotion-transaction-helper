import { test } from "node:test";
import assert from "node:assert/strict";
import { getFaqItems } from "./faq.ts";
import { PRICING_CONFIG } from "../reports/pricingConfig.ts";

for (const lang of ["fi", "en"] as const) {
  test(`faq ${lang}: has 5 items and pricing uses PRICING_CONFIG`, () => {
    const items = getFaqItems(lang);
    assert.equal(items.length, 5);
    const p = items.find((i) => i.id === "pricing")!.answer;
    const sep = lang === "fi" ? "," : ".";
    assert.ok(p.includes(`4${sep}00`));
    assert.ok(p.includes(`1${sep}00`));
    assert.equal(PRICING_CONFIG.baseFeeEur, 4);
  });
  test(`faq ${lang}: changing config changes answer`, () => {
    const p = getFaqItems(lang, {
      ...PRICING_CONFIG,
      baseFeeEur: 7,
      minVariableEur: 2,
    }).find((i) => i.id === "pricing")!.answer;
    assert.match(p, /7[,.]00/);
    assert.match(p, /2[,.]00/);
    assert.doesNotMatch(p, /4[,.]00/);
  });
}
