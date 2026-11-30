import type {
  StorageProcessingPolicyDto, StorageProcessingIntentSummaryDto,
  StorageProcessingOperationStatusDto, StorageProcessingTextDiagnosticDto,
} from "../Contratos/cliente-storage";

export type Mode = "inherit" | "enabled" | "disabled";
export type Cabinet = "FACTURA" | "CUENTA_COBRO" | "CONTRATOS";
export type Policy = { mode: Mode; paused: boolean; profileKey: string | null; maxBytes: number | null; maxPages: number | null; revision: number };
export type Policies = Record<Cabinet | "base", Policy>;
export type Scenario = "normal" | "conflict" | "failure" | "empty" | "budget" | "not-visible";
export type Role = "admin" | "reader" | "none";
export type Intent = StorageProcessingIntentSummaryDto & { availability: string; recoverable: boolean; text: string };
export type Operation = StorageProcessingOperationStatusDto & { targetId?: number; startedAtMs: number; sampleCount: number };
export type DemoRequest = { method: string; path: string; body?: unknown; at: string };
export const CABINETS = [{ value: "FACTURA", label: "Facturas · FACTURA" }, { value: "CUENTA_COBRO", label: "Cuentas de cobro · CUENTA_COBRO" }, { value: "CONTRATOS", label: "Contratos · CONTRATOS" }];
export const initialPolicies = (): Policies => ({
  base: { mode: "enabled", paused: false, profileKey: "ocr-estandar", maxBytes: 20 * 1048576, maxPages: 100, revision: 1 },
  FACTURA: { mode: "inherit", paused: false, profileKey: null, maxBytes: null, maxPages: null, revision: 3 },
  CUENTA_COBRO: { mode: "enabled", paused: false, profileKey: null, maxBytes: null, maxPages: null, revision: 2 },
  CONTRATOS: { mode: "disabled", paused: false, profileKey: null, maxBytes: null, maxPages: null, revision: 1 },
});
export function effectivePolicy(policies: Policies, cabinet: Cabinet | "base"): StorageProcessingPolicyDto {
  const basis = policies.base, selected = policies[cabinet];
  const enabled = selected.mode === "enabled" || selected.mode === "inherit" && basis.mode === "enabled";
  const minimum = (a: number | null, b: number | null) => a === null ? b : b === null ? a : Math.min(a, b);
  return { gabinete: cabinet === "base" ? null : cabinet, mode: selected.mode,
    effectiveEnabled: enabled, effectivePaused: basis.paused || selected.paused,
    profileKey: selected.profileKey ?? basis.profileKey,
    revision: selected.revision, baseRevision: basis.revision, cabinetRevision: cabinet === "base" ? 0 : selected.revision,
    maxBytes: minimum(minimum(basis.maxBytes, selected.maxBytes), enabled ? 50 * 1048576 : null), maxPages: minimum(minimum(basis.maxPages, selected.maxPages), enabled ? 500 : null) };
}
export const modeLabels: Record<Mode, string> = { inherit: "Heredar", enabled: "Habilitar", disabled: "Deshabilitar" };
export const statusLabels: Record<string, string> = { completed: "Completado", dispatched: "Procesando", ready: "Pendiente", paused: "En pausa", failed: "Fallido", obsolete: "Versión anterior", cancelled: "Cancelado", waiting_physical_confirmation: "Confirmando archivos", pending: "Pendiente", accepted: "Aceptado", running: "En curso" };
export const availabilityLabels: Record<string, string> = { ready: "Texto disponible", partial: "Texto parcial", processing: "En procesamiento", pending: "Texto pendiente", failed: "Extracción fallida", unsupported: "Formato no compatible", obsolete: "Versión anterior", excluded: "Excluido por política" };
export function initialIntents(): Intent[] {
  const factura: Intent[] = [
    [1, 700002, "completed", "ready", false, "FACTURA DE EJEMPLO\n\nConcepto: servicios de mantenimiento.\nReferencia de demostración: DOCUARCHI-001.\nValor: 1.250.000.\n\nEste texto es un fixture sintético de diseño."],
    [2, 700003, "dispatched", "processing", false, ""],
    [3, 700004, "failed", "failed", true, ""],
    [4, 700005, "ready", "pending", false, ""],
    [5, 700006, "failed", "partial", false, "DOCUARCHI · TEXTO PARCIAL DE EJEMPLO\n\nSe recuperó el contenido del primer archivo. Un segundo archivo no produjo texto disponible."],
    [6, 700007, "obsolete", "obsolete", false, ""],
  ].map(([id, document, status, availability, recoverable, text]) => ({ intentId: Number(id), documentId: Number(document), status: String(status), availability: String(availability), recoverable: Boolean(recoverable), text: String(text), gabinete: "FACTURA", revision: 2 + Number(id), contentVersion: "version-demo-" + document, profileVersion: "perfil-demo-v1", extractorVersion: "extractor-demo-v1", attempts: status === "failed" ? 2 : 1, lastErrorCode: status === "failed" ? "STORAGE_PROCESSING_EXTRACTION_FAILED" : null, createdAt: "2026-11-29T14:00:00Z", updatedAt: "2026-11-29T14:02:00Z" }));
  return [...factura, ...factura.map(row => ({ ...row, intentId: row.intentId + 100, gabinete: "CUENTA_COBRO", text: row.text.replace("FACTURA DE EJEMPLO", "CUENTA DE COBRO DE EJEMPLO") }))];
}
export function diagnostic(intent: Intent): StorageProcessingTextDiagnosticDto[] {
  if (intent.availability !== "failed" && intent.availability !== "partial") return [];
  return [{ documentId: intent.documentId, logicalFileId: "DIG" + intent.documentId + ".pdf", code: "STORAGE_PROCESSING_EXTRACTION_FAILED", userMessage: "La extracción de este archivo no produjo texto disponible. Revisa el diagnóstico antes de solicitar recuperación.", technicalCode: intent.recoverable ? "OCR_TIMEOUT" : null, technicalDetail: intent.recoverable ? "La extracción OCR agotó su tiempo de ejecución." : null }];
}
export function publicIntent(intent: Intent): StorageProcessingIntentSummaryDto {
  const { availability: _availability, recoverable: _recoverable, text: _text, ...dto } = intent;
  return dto;
}
export const operationId = () => crypto.randomUUID().replaceAll("-", "");
export const delay = (ms = 500) => new Promise<void>(resolve => setTimeout(resolve, ms));
