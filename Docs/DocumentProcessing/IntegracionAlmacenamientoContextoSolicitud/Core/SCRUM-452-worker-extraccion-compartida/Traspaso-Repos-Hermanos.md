# SCRUM-452 — Obligaciones en repos hermanos

Fuente normativa: [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Las instrucciones AGENTS del coordinador no se heredan en Models/Repository/Services/API. Cada cambio respeta las rutas existentes de DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud y sus responsabilidades; no se implementa una migración general de APIs.

Esquema: el usuario confirmó aplicado `Sql/01-up-mysql51.sql`; véase `Evidencias/application-schema-confirmation.json`. Todas las tablas nuevas tienen prefijo ra_, MySQL 5.1 y ningún procedimiento almacenado. No alterar ese contrato sin evidencia/documentación propia del ticket. No activar OCR productivo ni repetir DDL como efecto del traspaso.

Primer lote preparado: Models incorpora modelos de dispatch_attempt/dispatch/backfill y clave canónica por archivo. Repository amplía StorageProcessingStore existente con tablas permitidas y filtros parametrizados, y añade repositorio de claim con vencimiento/fencing/presupuesto, renovación/liberación, páginas y creación transaccional de padre/hijo/reserva. El límite usa un hijo activo por documento; no promete ejecución OCR ni disponibilidad común completa con este lote.

Revisión previa: commits y ramas base en `Evidencias/baseline.json`. Cambios de esta sesión se preparan en `.tmp/scrum452-prepared` con hashes de origen/destino en `.tmp/scrum452-apply-manifest.json`; el aplicador verifica todos los archivos antes de escribir y prepara ramas SCRUM-452. Los commits finales revisados y sus hashes se registrarán después de implementar/probar; no se atribuye revisión final a la baseline.

Para Services/API: antes de tocar errores, identificar consumidor, serialización y pérdidas de causa en GET `/api/document-processing/jobs/{jobId}` y productores internos. Reutilizar catálogo/factory/Sanitizacion, preservar message/Code/UserMessage/HTTP status y requestId, separar causa primaria/secundaria, sanitizar antes de truncar y mantener diagnóstico seguro en Production. Probar causas conocida/desconocida, fallos sin excepción, secundarios aplicables, ausencia de datos sensibles y correlación respuesta/log. No registrar excepciones crudas, SQL, credenciales, rutas ni contenido documental.

Evidencia final por ERR-01..08 con código/prueba/resultado ejecutado, hashes, comando y commits en `architecture-review.json.apiErrorReview`; resultados en la carpeta `Evidencias` de SCRUM-452. Esa revisión sigue pendiente. Un build, prompt-review, validación de esquema o PASS documental no demuestra cumplimiento runtime.

Commits revisados y hashes: [Evidencias/implementation-review.json](Evidencias/implementation-review.json). La revisi?n can?nica con commit coordinador se conserva en OpenSpec, architecture-review.json. La suite final tiene 248 resultados correctos sin omisiones.
