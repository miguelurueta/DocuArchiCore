# SCRUM-450 — Cambios técnicos y diccionario de persistencia

Estado: implementación local verificada; código y SQL implementados con cinco pruebas DB reales en MySQL 5.1.37. No certifica despliegue ni esquema productivo. La tabla de commits inspeccionados conserva antecedentes; commits finales en Evidencias/implementation-validation.json.

## Responsabilidades e inventario

| Repo | Ubicación | Pieza | Responsabilidad | Entradas | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs | AlmacenarDocumentoUseCase | Construir contexto/ejecutar almacenamiento | request y alias/usuario del servidor | resultado guardado | Reutilizar; no añadir disparador |
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs | DocumentStorageOrchestrator | Coordinar transacción y fase física | StorageContext | resultado/compensación | Reutilizar; no equiparar Completed en memoria con confirmación durable |
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs | Transacción | Guardado DB | conexión/transacción existentes | identidad guardada | Reutilizar infraestructura |
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/Physical/StoragePhysicalPhaseExecutor.cs | Fase física | Materializar archivos | identidad y archivos | resultado físico | Reutilizar; confirmación durable se integra en fase posterior |
| MiApp.Services | Service/DocumentProcessing/Core/DocumentProcessingServices.cs | StoredDocumentDocumentProcessingResolver | Resolver ubicación y archivo principal | referencia con alias opcional | un archivo | Extender en fases posteriores para conjunto completo; no sirve como autorización |
| MiApp.Services | Service/DocumentProcessing/Ocr/Configuration/OcrConfigurationResolver.cs | Perfil/motor | Resolver configuración técnica | perfil existente | configuración efectiva | Reutilizar, sin segundo catálogo |
| MiApp.Services | Service/DocumentProcessing/Ocr/Artifacts/DocumentProcessingOcrTextReadService.cs | Lector de texto/chunks | Leer artefactos existentes | job y alias | texto/chunks | Reutilizar; la lectura futura exige autorización previa vigente |
| MiApp.Services | Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs | CurrentUserService | Leer claims | principal autenticado | defaulalias/usuarioid | Reutilizar; no acredita permiso sobre documento |
| MiApp.Services | Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs | RadicacionContextResolver / WorkflowContextResolver | Autorizar contexto específico | radicación o tarea del usuario | candidatos autorizados | Evidencia de reglas específicas, no autorización universal por gabinete |
| MiApp.Repository | Repositorio/DataAccess/DbConnectionFactory.cs | DbConnectionFactoryImpl | Alias configurados | alias servidor | conexión | Reutilizar; un alias no define tenant estable |
| MiApp.Repository | Repositorio/DataAccess/DapperCrudEngine.cs | IDapperCrudEngine/IDapperCrudTransactionalEngine | CRUD y transacciones | QueryOptions | QueryResult | Reutilizar SQL parametrizado y resultados/causas |
| MiApp.Repository | Repositorio/DocumentProcessing/Core/DocumentProcessingRepository.cs | DocumentProcessingRepository | Jobs/artefactos/eventos existentes | modelos | registros durables | Reutilizar; no reemplazar ejecución |
| MiApp.Repository | Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs | Configuración OCR | Perfiles/motores | claves | configuración | Reutilizar; IsActive no es política por gabinete |
| MiApp.Repository | Repositorio/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPdfDocumentLocationRepository.cs | Localizador | Consultar fila del gabinete | gabinete/id/alias | ubicación | Existencia no demuestra autorización |
| MiApp.Repository | Repositorio/GestorDocumental/AlmacenamientoDocumental/StorageRoute/StorageRouteRepository.cs | StorageRouteRepository | Rutas activas system1rut | gabinete/alias | rutas ordenadas | Fuente de metadatos, no permiso |
| MiApp.Models | Models/DocumentProcessing/Core/DocumentProcessingPersistenceModels.cs | Modelos existentes | job, artifact, event | referencias | estado existente | Reutilizar |
| MiApp.Models | Models/DocumentProcessing/Ocr/OcrPersistenceModels.cs | Modelos OCR | perfil, engine, job, chunk | configuración y extracción | persistencia | Reutilizar |
| DocuArchi.Api | Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs | AddDocumentProcessing | Composición modular | configuración | servicios/hosted existentes | Extender solo DI interna |
| DocuArchiCore | Docs/Architecture/ServicioDocumentProcessing/Sql/01-create-ra-docproc-mysql51.sql | DDL DocumentProcessing | Tablas ra_docproc_* | MySQL 5.1/InnoDB | esquema previo | Reutilizar; no borrar |
| DocuArchiCore | Docs/Architecture/Almacenamiento/PdfA-Metadatos-StoragePipeline/07-Modelo-Datos-Jobs.md | storage_document_processing_job conceptual | Propuesta PDF/A/metadatos | documentación | no prueba de tabla implementada | No crear otra cola |
| DocuArchiCore | Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql | ra_contex_solic_* propuesto | Contexto consumidor | contexto/fragmentos | diseño de persistencia | No migrar ni duplicar texto en esta fase |

## Commits inspeccionados

| Repo | HEAD |
|---|---|
| DocuArchiCore | 06248b06b219dea7c894adb7ef9d276865d42542 |
| DocuArchi.Api | 87e11cad7afec5dc3f559fdb10d4d2f279fa1f8c |
| MiApp.Models | cf11e12ddd9ace2fa92b8c7bdd841d4c86729a2f |
| MiApp.Repository | b7244e625864037ccdfd43b44303338f5a8d5e83 |
| MiApp.Services | fbbc3f5b4f8b1a42ebc3f77353e2d726f2ae8b68 |
| MiApp.DTOs | 54db5c79a96b2b9956a82db42f16eb7dd3993ff4 |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 |

Los antecedentes se inspeccionaron en ramas SCRUM-472. Implementación aislada en ramas scrum-450-01-ocr-almacenamiento-politica-identidad de Models/Repository/Services/Api. Api conserva DocuArchi.Api.csproj.user ajeno, excluido de commits.

## Diccionario implementado (validado con esquema mínimo compatible en DB real)

Todos los nombres siguientes llevan prefijo `ra_docproc_storage_`. Todas las tablas tienen id BIGINT UNSIGNED PK AUTO_INCREMENT y created_at DATETIME UTC NOT NULL, salvo que se indique. Estados/hashes se comparan binariamente; JSON se almacena como LONGTEXT y se valida en aplicación. Identidad original se conserva siempre junto a digest; ninguna comparación usa solo el hash.

| Tabla final | Columnas específicas | Restricciones/índices |
|---|---|---|
| ra_docproc_storage_policy | scope_key VARCHAR(120) NOT NULL; cabinet VARCHAR(80) NOT NULL (vacío identifica base); policy_key CHAR(64) ASCII NOT NULL; mode VARCHAR(10) NOT NULL; profile_key VARCHAR(80) NULL; max_bytes BIGINT UNSIGNED NULL; max_pages INT UNSIGNED NULL; paused TINYINT NOT NULL DEFAULT 0; revision BIGINT UNSIGNED NOT NULL; updated_at DATETIME NULL; updated_by INT NOT NULL; request_id VARCHAR(120) NOT NULL | UNIQUE(policy_key); comparar scope/cabinet canónicos en conflicto; base solo enabled/disabled, gabinete permite inherit |
| ra_docproc_storage_policy_audit | policy_id BIGINT UNSIGNED NOT NULL; revision BIGINT UNSIGNED NOT NULL; snapshot LONGTEXT NOT NULL; actor_id INT NOT NULL; request_id VARCHAR(120) NOT NULL | UNIQUE(policy_id,revision); FK policy_id RESTRICT; escritura atómica con política |
| ra_docproc_storage_manifest | scope_key VARCHAR(120) NOT NULL; cabinet VARCHAR(80) NOT NULL; document_id BIGINT UNSIGNED NOT NULL; manifest_key CHAR(64) ASCII NOT NULL; content_version CHAR(64) ASCII NOT NULL; canonical_manifest LONGTEXT NOT NULL; confirmation_token VARCHAR(120) NOT NULL | UNIQUE(manifest_key); INDEX(scope_key,cabinet,document_id); manifest_key incorpora identidad completa + content_version |
| ra_docproc_storage_manifest_file | manifest_id BIGINT UNSIGNED NOT NULL; ordinal INT UNSIGNED NOT NULL; logical_file_id VARCHAR(200) NOT NULL; file_hash CHAR(64) ASCII NOT NULL; size_bytes BIGINT UNSIGNED NOT NULL | UNIQUE(manifest_id,ordinal); UNIQUE(manifest_id,logical_file_id); FK manifest_id RESTRICT |
| ra_docproc_storage_intent | scope_key VARCHAR(120) NOT NULL; cabinet VARCHAR(80) NOT NULL; document_id BIGINT UNSIGNED NOT NULL; admission_key CHAR(64) ASCII NOT NULL; admission_identity LONGTEXT NOT NULL; dedupe_key CHAR(64) ASCII NULL; canonical_identity LONGTEXT NULL; manifest_id BIGINT UNSIGNED NULL; content_version CHAR(64) ASCII NULL; operation VARCHAR(80) NOT NULL; profile_key VARCHAR(80) NOT NULL; profile_version CHAR(64) ASCII NOT NULL; extractor_version VARCHAR(120) NOT NULL; policy_snapshot LONGTEXT NOT NULL; request_id VARCHAR(120) NOT NULL; status VARCHAR(40) NOT NULL; revision BIGINT UNSIGNED NOT NULL; attempts INT UNSIGNED NOT NULL DEFAULT 0; lease_owner VARCHAR(120) NULL; lease_until DATETIME NULL; next_attempt_at DATETIME NULL; last_error_code VARCHAR(100) NULL; duplicate_of_id BIGINT UNSIGNED NULL; updated_at DATETIME NULL | UNIQUE(admission_key); UNIQUE(dedupe_key); INDEX(status,next_attempt_at,id); INDEX(scope_key,cabinet,document_id); FK manifest_id/duplicate_of_id RESTRICT. dedupe y manifiesto obligatorios antes de ready |
| ra_docproc_storage_extraction_link | intent_id BIGINT UNSIGNED NOT NULL; manifest_file_id BIGINT UNSIGNED NOT NULL; docproc_job_id BIGINT UNSIGNED NOT NULL; docproc_artifact_id BIGINT UNSIGNED NULL; link_key CHAR(64) ASCII NOT NULL; canonical_identity LONGTEXT NOT NULL | UNIQUE(link_key); INDEX(docproc_job_id); FK intent/file RESTRICT; FK job/artefacto RESTRICT tras validar tipos/engine previos |
| ra_docproc_storage_retention_reference | extraction_link_id BIGINT UNSIGNED NOT NULL; reference_key CHAR(64) ASCII NOT NULL; consumer VARCHAR(80) NOT NULL; external_reference VARCHAR(200) NOT NULL; released_at DATETIME NULL; released_by INT NULL; release_request_id VARCHAR(120) NULL | UNIQUE(reference_key); INDEX(extraction_link_id,released_at); FK extraction_link_id RESTRICT; liberación auditada explícita |

### Admisión previa al hash

waiting_physical_confirmation puede existir antes del manifiesto. admission_key identifica el evento de almacenamiento por ámbito/gabinete/documento + identificador estable de operación de almacenamiento + operación/perfil/versiones. No derivarlo de hora ni requestId generado por reintento. Debe provenir de confirmación durable en la fase siguiente; su productor todavía no se implementa.

dedupe_key es NULL durante preparación; UNIQUE permite distintos pendientes no materializados. Al confirmar manifiesto se asigna la clave completa en transacción. Si otra intención equivalente ya la posee, comprobar identidad original y convertir la pendiente en obsolete con duplicate_of_id; devolver la referencia canónica existente. No borrar evidencia de admisión ni considerar el conflicto de hash una equivalencia. La transición waiting -> obsolete solo admite esa reconciliación comprobada o sustitución de versión confirmada.

### Índices y rollback

scope_key(120 utf8) + cabinet(80 utf8) + document_id(BIGINT) cabe en el límite InnoDB histórico de 767 bytes; los digests se indexan completos como ASCII(64). No usar prefijos de LONGTEXT ni índices JSON.

La migración debe fallar ante colisiones de nombres, no adoptar silenciosamente tablas con CREATE IF NOT EXISTS. Rollback elimina solo tablas creadas por esta migración, en orden inverso, con guardas de forma/esquema y ausencia de datos; tablas pobladas requieren procedimiento explícito de preservación. MySQL DDL no ofrece rollback transaccional: registrar progreso para reanudar una aplicación parcial. SQL aplicado/revertido en bases aisladas; rollback poblado rechazado y datos ajenos preservados.
