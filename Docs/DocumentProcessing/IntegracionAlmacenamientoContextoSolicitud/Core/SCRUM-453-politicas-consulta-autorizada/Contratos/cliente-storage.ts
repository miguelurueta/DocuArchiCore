// Ejemplo de integración; no contiene credenciales ni se instala automáticamente.
// long/ulong: validar precisión de Number o usar parser de enteros sin pérdida.
export interface ApiError { Code: string; UserMessage: string }
export interface ApiMeta { Total: number; Page: number; PageSize: number; Status: string | null; RequestId: string | null; ResponseVersion: string | null; RetryAfterMs: number | null; Metadata: Record<string, unknown> | null }
export interface Envelope<T> { success: boolean; message: string; data: T; meta: ApiMeta | null; errors: ApiError[] | null }
export interface ResumeStorageProcessingOperationRequestDto {
  expectedRevision: number | null;
  idempotencyKey: string | null;
}
export interface RetryStorageProcessingIntentRequestDto {
  expectedRevision: number | null;
  idempotencyKey: string | null;
}
export interface StartStorageProcessingBackfillRequestDto {
  batchSize?: number;
  gabinete: string | null;
  idempotencyKey: string | null;
}
export interface StorageProcessingIntentPageDto {
  items: StorageProcessingIntentSummaryDto[];
  page: number;
  pageSize: number;
  total: number;
}
export interface StorageProcessingIntentQueryDto {
  documentId?: number | null;
  gabinete: string | null;
  page?: number;
  pageSize?: number;
  status?: string | null;
}
export interface StorageProcessingIntentSummaryDto {
  attempts: number;
  contentVersion: string | null;
  createdAt: string;
  documentId: number;
  extractorVersion: string;
  gabinete: string;
  intentId: number;
  lastErrorCode: string | null;
  profileVersion: string;
  revision: number;
  status: string;
  updatedAt: string | null;
}
export interface StorageProcessingOperationAcceptedDto {
  operationId: string;
  status: string;
  statusUrl: string;
}
export interface StorageProcessingOperationStatusDto {
  checkpoint: string | null;
  createdAt: string;
  failedCount: number;
  finishedAt: string | null;
  gabinete: string;
  kind: string;
  operationId: string;
  processedCount: number;
  revision: number;
  skippedCount: number;
  status: string;
  updatedAt: string | null;
}
export interface StorageProcessingPauseDto {
  effectivePaused: boolean;
  gabinete: string | null;
  paused: boolean;
  revision: number;
}
export interface StorageProcessingPolicyDto {
  baseRevision: number;
  cabinetRevision: number;
  effectiveEnabled: boolean;
  effectivePaused: boolean;
  gabinete: string | null;
  maxBytes: number | null;
  maxPages: number | null;
  mode: string;
  profileKey: string | null;
  revision: number;
}
export interface StorageProcessingPolicyQueryDto {
  gabinete?: string | null;
}
export interface UpdateStorageProcessingPauseRequestDto {
  expectedRevision: number | null;
  gabinete?: string | null;
  paused: boolean | null;
}
export interface UpdateStorageProcessingPolicyRequestDto {
  expectedRevision: number | null;
  gabinete?: string | null;
  maxBytes?: number | null;
  maxPages?: number | null;
  mode: string | null;
  profileKey?: string | null;
}
export interface StorageProcessingDocumentTextDto {
  availability: string;
  contentVersion: string | null;
  diagnostics: StorageProcessingTextDiagnosticDto[];
  documentId: number;
  extractorVersion: string | null;
  fragments: StorageProcessingTextFragmentDto[];
  gabinete: string;
  page: number;
  pageSize: number;
  profileVersion: string | null;
}
export interface StorageProcessingSearchItemDto {
  availability: string;
  contentVersion: string;
  documentId: number;
  extractorVersion: string;
  fragmentReference: string;
  gabinete: string;
  logicalFileId: string;
  pageNumber: number | null;
  profileVersion: string;
  snippet: string;
}
export interface StorageProcessingSearchPageDto {
  diagnostics: StorageProcessingTextDiagnosticDto[];
  items: StorageProcessingSearchItemDto[];
  page: number;
  pageSize: number;
  total: number;
}
export interface StorageProcessingSearchQueryDto {
  documentId?: number | null;
  gabinete: string | null;
  page?: number;
  pageSize?: number;
  query: string | null;
}
export interface StorageProcessingTextDiagnosticDto {
  code: string;
  documentId: number;
  logicalFileId: string;
  technicalCode: string | null;
  technicalDetail: string | null;
  userMessage: string;
}
export interface StorageProcessingTextFragmentDto {
  logicalFileId: string;
  pageNumber: number | null;
  referenceKey: string;
  sequence: number;
  text: string;
}
export interface StorageProcessingTextQueryDto {
  fileId?: number | null;
  gabinete: string | null;
  page?: number;
  pageSize?: number;
}

export class StorageHttpError extends Error {
  constructor(readonly status: number, readonly code: string | null, message: string, readonly requestId: string | null) { super(message); }
}
const prefix = '/api/document-processing/storage';
export async function storageRequest<T>(baseUrl: string, bearer: string, route: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<Envelope<T>> {
  const response = await fetch(baseUrl.replace(/\/$/, '') + prefix + route, {
    method, signal, headers: { Authorization: 'Bearer ' + bearer, Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body)
  });
  const data: Envelope<T> | null = await response.json().catch(() => null);
  if (!response.ok || !data?.success) {
    const first = data?.errors?.[0];
    throw new StorageHttpError(response.status, first?.Code ?? null, first?.UserMessage ?? (response.status === 401 ? 'Vuelve a iniciar sesión.' : 'Respuesta de API no disponible.'), data?.meta?.RequestId ?? response.headers.get('X-Correlation-ID'));
  }
  return data;
}
export function storageQuery(fields: Record<string, string | number | undefined>): string {
  const query = new URLSearchParams();
  for (const [key,value] of Object.entries(fields)) if (value !== undefined) query.set(key, String(value));
  return '?' + query.toString();
}
export function textUiState(data: StorageProcessingDocumentTextDto): 'text' | 'waiting' | 'warning' | 'obsolete' {
  if (data.availability === 'obsolete') return 'obsolete';
  if (data.diagnostics.length || ['partial','failed','unsupported','excluded'].includes(data.availability)) return 'warning';
  return data.availability === 'ready' ? 'text' : 'waiting';
}
// Ejemplo: leer revisión y pausar conservando configuración. Mostrar conflicto409 al usuario.
export async function pauseCabinet(baseUrl: string, bearer: string, gabinete: string, signal?: AbortSignal) {
  const current = await storageRequest<StorageProcessingPolicyDto>(baseUrl,bearer,'/policy'+storageQuery({gabinete}),'GET',undefined,signal);
  return storageRequest<StorageProcessingPauseDto>(baseUrl,bearer,'/pause','PUT',{gabinete,paused:true,expectedRevision:current.data.revision},signal);
}
// Para retry/backfill/resume generar clave una vez por acción con crypto.randomUUID().
// Conservar ese body exacto al repetir por fallo de red; no lanzar otro POST en polling.
