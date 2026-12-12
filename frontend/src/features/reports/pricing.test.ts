import assert from "node:assert/strict";
import { test } from "node:test";
import { computeQuote } from "./pricing.ts";

test("200 x 10 EUR: variable below minimum -> total 5.00", () => {
  const q = computeQuote(200, 2000);
  assert.equal(q.baseEur, 4);
  assert.equal(q.variableEur, 1);
  assert.equal(q.totalEur, 5);
});

test("200 x 100 EUR -> variable 2.01, total 6.01", () => {
  const q = computeQuote(200, 20000);
  assert.equal(q.variableEur, 2.01);
  assert.equal(q.totalEur, 6.01);
  assert.equal(q.averageValueEur, 100);
});

test("100000 x 10 EUR -> variable 7.40, total 11.40", () => {
  const q = computeQuote(100000, 1000000);
  assert.equal(q.variableEur, 7.4);
  assert.equal(q.totalEur, 11.4);
});

test("1 EUR minimum applies, including zero transactions", () => {
  assert.equal(computeQuote(0, 0).totalEur, 5);
  assert.equal(computeQuote(1, 1).variableEur, 1);
});
