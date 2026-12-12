import { test } from "node:test";
import assert from "node:assert/strict";
import { formatEur } from "./format.ts";

const norm = (s: string) => s.replace(/[\u00a0\u202f]/g, " ");

test("formatEur fi uses decimal comma and euro sign", () => {
  assert.equal(norm(formatEur(1234.5, "fi")), "1 234,50 €");
});

test("formatEur en uses decimal dot", () => {
  const s = norm(formatEur(1234.5, "en"));
  assert.ok(s.includes("1,234.50") || s.includes("1 234.50"), s);
  assert.ok(s.includes("€"));
});
