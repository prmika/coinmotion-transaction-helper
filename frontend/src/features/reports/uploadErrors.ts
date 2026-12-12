export type ReconciliationDeficit = {
  asset: string;
  availableQuantity: number;
  requestedQuantity: number;
  difference: number;
  sourceRow?: number;
  sourceTime: string;
};

export type UploadErrorTexts = {
  uploadFailed: string;
  reconciliation: string;
  deficitLine: string;
  deficitUnknownRow: string;
};

const fill = (template: string, values: Record<string, string>) =>
  template.replace(/\{(\w+)\}/g, (m, k: string) => values[k] ?? m);

/** Maps a parsed error body to localized text. Never returns server-supplied free text. */
export function uploadErrorMessage(
  body: unknown,
  texts: UploadErrorTexts,
): string {
  if (
    body &&
    typeof body === "object" &&
    (body as { code?: unknown }).code === "inventory_reconciliation_failed"
  ) {
    const deficits = (body as { deficits?: unknown }).deficits;
    const lines = Array.isArray(deficits)
      ? deficits
          .filter((d): d is ReconciliationDeficit => !!d && typeof d === "object")
          .map((d) =>
            fill(texts.deficitLine, {
              asset: String(d.asset ?? ""),
              available: String(d.availableQuantity ?? ""),
              requested: String(d.requestedQuantity ?? ""),
              difference: String(d.difference ?? ""),
              row:
                d.sourceRow == null
                  ? texts.deficitUnknownRow
                  : String(d.sourceRow),
              time: String(d.sourceTime ?? ""),
            }),
          )
          .join("; ")
      : "";
    return lines ? `${texts.reconciliation} ${lines}` : texts.reconciliation;
  }
  return texts.uploadFailed;
}
