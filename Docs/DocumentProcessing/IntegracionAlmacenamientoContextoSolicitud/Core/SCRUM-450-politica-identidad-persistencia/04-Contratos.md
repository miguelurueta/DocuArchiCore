# SCRUM-450 — Contratos internos y futuros

## Identidad técnica y política por gabinete

Procesamiento automático gobernado por política de base/gabinete, sin restricción por usuario creador, propietario o asignado y sin dependencia de radicación/workflow. Usuario solo auditoría cuando esté disponible. Identidad técnica = scope_key estable de base configurado en servidor + gabinete canónico + idDocumento. Resolver alias desde contexto servidor y comprobar IDbConnectionFactory.GetAvailableAliases(); resolver gabinete exacto desde IStorageRouteRepository.GetRoutesAsync, rechazando ausencia/ambigüedad. Configuración DocumentProcessing:StorageIntegration:BaseScopes asigna alias a clave estable; varios alias de la misma base deben mapear a la misma clave. Alias no configurado o sin scope no se admite; no aceptar alias, tablas o rutas libres del cliente. No se requiere crear otro sistema de organizaciones. Lectura y administración futuras mantienen autenticación/controles existentes de sus módulos, sin añadir ACL por usuario al procesamiento.

## Serialización canónica v1

- Encabezado de dominio como primer campo: storage-identity-v1, storage-admission-v1, storage-manifest-v1, storage-intent-v1 o storage-profile-v1. Nunca reutilizar digest entre dominios.
- Texto: normalizar NFC y codificar UTF-8 estricto sin BOM. Longitud de cada campo en bytes como UInt32 big-endian seguida de sus bytes. NULL = longitud 0xFFFFFFFF; vacío = 0. Límites de columna se validan antes de serializar y también después de NFC.
- Enteros no negativos: campo de texto decimal invariante sin ceros iniciales; negativos prohibidos. No aplicar trim/casefold indiscriminado a identificadores canónicos; campos obligatorios vacíos se rechazan.
- Hash SHA-256: 64 caracteres hex lowercase sobre la secuencia binaria completa; no hash de un JSON de orden de propiedades variable.
- Persistir bytes canónicos como Base64 en los campos LONGTEXT canonical_identity/admission_identity/canonical_manifest, para comparación exacta; snapshot de política JSON versionado con orden y números definidos.
- Clave de identidad documental: dominio + scope_key + gabinete canónico + document_id.
- Clave de admisión: dominio + identidad documental + storage_operation_id estable + operation + profile_key + profile_version + extractor_version.
- content_version: dominio manifiesto + cantidad de archivos + para cada archivo ordenado: ordinal + logical_file_id + file_hash + size_bytes.
- manifest_key: dominio específico storage-manifest-identity-v1 + identidad documental + content_version.
- dedupe_key: dominio intención + identidad documental + content_version + operation + profile_key + profile_version + extractor_version.
- profile_version: dominio perfil + campos efectivos, en este orden: ProfileKey, SourceKind, FileExtensions, ForceOcr, RedoOcr, SkipText, Deskew, OptimizeLevel, MinTextLength, MinMeanConfidence, MaxFileBytes, MaxPages, OutputPdfMode, PdfaVersion, ValidatePdfa, PdfaFailureAction, RetryPolicyJson, EngineKey, Provider, Languages, TimeoutSeconds, MaxParallelJobs. Fuente: OcrProfileConfig/OcrEngineConfig del commit Models inventariado. Booleanos como 0/1; decimal con formato G29 invariante; listas de extensiones/idiomas normalizadas por las reglas del resolvedor efectivo antes de serializar. RetryPolicyJson se valida sin claves duplicadas y se canoniza recursivamente (claves ordinales, arrays conservan orden, números invariantes); NULL y vacío son distintos. No incluir Id, EngineConfigId, DisplayName, IsActive, fechas ni auditoría. La activación se valida aparte.
- ExecutableConfigJson no se persiste ni publica en este contrato: puede contener rutas/configuración sensible. Los cambios de binario, opciones ejecutables o configuración del proveedor fuera de la lista anterior exigen cambiar extractor_version; sin versión explícita no se admite trabajo.
- extractor_version: identificador explícito estable de implementación/configuración; no inferirlo de una fecha.

### Casos obligatorios para vectores de prueba

| Entrada/cambio | Aserción |
|---|---|
| scope=A, cabinet=G, id=7 frente a scope=B, cabinet=G, id=7 | Identidades y dedupe distintos |
| cabinet=G frente a cabinet=H en misma base/id | Identidades y dedupe distintos |
| campos que contienen separadores o prefijos iguales | Codificación por longitud evita ambigüedad |
| mismo listado enumerado en orden inverso | Mismo manifiesto tras orden canónico |
| agregar/retirar archivo, modificar hash/tamaño u ordinal significativo | Nueva content_version |
| cambiar perfil efectivo o extractor_version | Nueva dedupe_key |
| cambiar requestId/hora sin cambios de extracción | Misma dedupe_key |
| duplicado de ordinal/logical_file_id, hash inválido, conjunto vacío | Error de validación sin persistir ready |
| mismo digest simulado con bytes canónicos diferentes | Conflicto, no devolución de intención ajena |

No son pruebas ejecutadas: los valores hex de referencia se fijarán con pruebas independientes al implementar el cálculo.

## Política

Base ausente deshabilitada; gabinete inherit/enabled/disabled. La pausa efectiva es OR de pausa base/gabinete, independiente de enablement. Snapshot inmutable por intención con revisiones base/gabinete, perfil y versión efectiva, límites, modo y estado de pausa al admitir. Cambiar configuración no reescribe snapshots anteriores. Perfil inválido no permite admitir trabajo.

Actualizar política y policy_audit en una transacción con revision esperada: un competidor vencido recibe conflicto y no genera auditoría de una escritura inexistente. actor_id y request_id obligatorios, sin contenido documental en auditoría.

## Confirmación y deduplicación en dos etapas

1. Futura fase de almacenamiento aporta storage_operation_id estable y ámbito resuelto por servidor; registra waiting_physical_confirmation con admission_key única.
2. Preparación futura captura token del conjunto confirmado y calcula hashes fuera de HTTP.
3. Revalida token/listado; si cambió no publica manifiesto ni ready.
4. Transacción registra manifiesto inmutable y completa content_version/dedupe_key.
5. Si esa dedupe_key ya existe, compara identidad canónica. Equivalente: pendiente queda obsolete y duplicate_of_id enlaza canónica existente; distinto: conflicto controlado.
6. Solo con confirmación, identidad técnica y política válida alcanza ready; deshabilitado/pausado queda paused. El despacho corresponde a otra fase.

No implementar un bucle OCR, Task.Run ni colas en memoria en esta fase. Repositorios de fase 1 persisten contratos, no ejecutan esta orquestación.

## Contratos HTTP futuros definidos para fases posteriores

Patrón observado: DocumentProcessingController en api/document-processing/jobs, [ApiController], [Authorize], servicios internos y AppResponses<T>. No se deben cambiar sus estados/message actuales como consecuencia de este diseño.

| Propuesta futura | Request mínimo | Respuesta propuesta |
|---|---|---|
| GET /api/document-processing/storage/policy | gabinete opcional del ámbito autenticado | mode, effectiveEnabled, effectivePaused, profileKey, revision, límites |
| PUT /api/document-processing/storage/policy | gabinete opcional, mode, profileKey, límites, expectedRevision | política efectiva y nueva revision |
| PUT /api/document-processing/storage/pause | gabinete opcional, paused, expectedRevision | estado operativo y revision |
| GET /api/document-processing/storage/intents | gabinete, documentId opcional, status opcional, page/pageSize | items, page, pageSize, total y estados |
| GET /api/document-processing/storage/intents/{intentId} | id de intención y ámbito autenticado | identidad autorizada, versiones, estado y referencias seguras |

Propuestas de DTOs: StorageProcessingPolicyDto, UpdateStorageProcessingPolicyRequestDto, UpdateStorageProcessingPauseRequestDto, StorageProcessingIntentQueryDto, StorageProcessingIntentSummaryDto. Documentación únicamente; no crear estos archivos públicos en SCRUM-450.

page inicia en 1; pageSize default 25 y máximo 100; estado debe existir en catálogo; documentId/intentId positivos; límites positivos cuando se configuran y dentro del perfil. No aceptar alias, nombres de tabla, paths, tenant libre o SQL en request; gabinete se resuelve/autoriza en servidor. No devolver texto OCR, snapshots técnicos secretos ni rutas físicas en listados.

HTTP futuro propuesto: 200 éxito, 400 validación, 401 sin autenticación, 403 permiso insuficiente, 404 recurso no visible según política anti-enumeración a fijar con autorización, 409 revisión/identidad en conflicto, 500 causa interna sanitizada. No se implementan ni cambian HTTP status actuales. Administración usa gd.manager.configuracion; recurso fuera de la base devuelve 404. Consulta conserva controles del módulo consumidor y no introduce ACL al procesamiento automático.

ERR-01..08 obligatorios al construir esas APIs: conservar semántica de message/Code/UserMessage/requestId; diagnóstico sanitizado separado en meta.Metadata; preservar causa entre capas y rollback secundario; sanitizar antes de truncar; correlación y diagnóstico disponible en Production; pruebas HTTP serializadas y compatibilidad del consumidor real. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory/Sanitizacion cuando corresponda, sin infraestructura paralela.

## Retención

extraction_link referencia archivos del manifiesto y jobs/artefactos existentes. Una versión nueva no sobrescribe enlace anterior. retention_reference conserva consumidor y clave externa opaca, no contenido ni permiso.

| Situación | Persistencia | Lectura |
|---|---|---|
| Referencia activa | Conservar vínculo/artefacto; prohibir cascada | Exigir acceso documental vigente |
| Reextracción | Nueva identidad/versionado y vínculo; anterior retenido | Solo versión y acceso autorizados |
| Revocación | Puede conservarse por auditoría | Denegar aunque exista fragmento |
| Borrado documental | Evidencia conforme a retención, sin purga silenciosa | Denegar contenido |
| Liberación de referencia | Marcar released_at/by/request; no borrar auditoría | No concede acceso |

No hay TTL nuevo por defecto ni eliminación automática implementada. FK restrictivas a artefactos/jobs requieren comprobación del esquema real y pruebas de borrado; la fase no modifica los servicios actuales de lectura o purga.

## Administración operativa prevista (fase 4; contratos, no endpoints implementados)

Procesamiento por gabinete sin filtro de usuario; administración requiere el permiso existente de configuración documental gd.manager.configuracion y ámbito de base resuelto en servidor. Esto controla quién cambia política o solicita operaciones, no quién puede ser origen de un documento procesado. Actor administrativo se audita; el worker ejecuta como sistema.

| Ruta futura | Request | Resultado y reglas |
|---|---|---|
| POST /api/document-processing/storage/intents/{intentId}/retry | expectedRevision, idempotencyKey | 202 con operationId/statusUrl; solo failed recuperable, versión vigente y confirmación intacta; misma identidad de extracción, incrementa intento cuando efectivamente se despacha; no reintentar completed/cancelled/obsolete ni clonar trabajo en curso |
| POST /api/document-processing/storage/backfills | gabinete, idempotencyKey, batchSize (1..100, default 25) | 202 con operationId/statusUrl; recorrer documentos confirmados de ese gabinete mediante clave estable y checkpoint durable; omitir extracción vigente, respetar política/pausa y presupuesto de concurrencia |
| GET /api/document-processing/storage/operations/{operationId} | identificador opaco | 200 con kind, status, gabinete, processedCount, skippedCount, failedCount, checkpoint opaco y timestamps; sin texto, rutas ni SQL |
| POST /api/document-processing/storage/operations/{operationId}/resume | expectedRevision, idempotencyKey | 202; solo operación pausada/interrumpida recuperable; reanudar desde checkpoint, sin reiniciar recorrido ni duplicar intenciones |

Estados de operación futura: accepted, running, paused, completed, failed, cancelled. Separarlos de estados de intención y de jobs OCR. El retry de una intención y el backfill masivo son operaciones distintas. idempotencyKey (1..120 caracteres) es única por base + gabinete + tipo/objetivo y payload canónico; misma clave con payload distinto devuelve 409; replay equivalente devuelve misma operación/Location. Idempotencia de administración no cambia dedupe de extracción.

DTOs futuros adicionales: RetryStorageProcessingIntentRequestDto, StartStorageProcessingBackfillRequestDto, ResumeStorageProcessingOperationRequestDto, StorageProcessingOperationAcceptedDto, StorageProcessingOperationStatusDto. 202 devuelve operationId, status, statusUrl y Location; 400 validación, 401 autenticación, 403 falta de permiso administrativo, 404 recurso no visible en la base, 409 revisión/estado/idempotencia, 500 fallo interno sanitizado. Una política deshabilitada/pausada produce operación pausada sin ejecutar procesamiento, no éxito falso ni excepción de guardado.

No añadir estas APIs ni una cola/worker nueva en SCRUM-450. Persistencia/ejecución de la operación y checkpoint se implementan con trazabilidad en fases 3–4; al iniciar esas fases verificar infraestructura operativa existente antes de crear tablas. Fase 1 deja definidos contrato y reglas, no certifica su ejecución.
