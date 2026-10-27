# SCRUM-450 — Política, identidad y persistencia de almacenamiento

## Context

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-450. Fase 1 de 6: núcleo reutilizable de DocumentProcessing, independiente de Solicitud. Fuentes normativas: `Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/01-politica-identidad-persistencia.md` y `00-contrato-comun.md`. La descripción Jira inicial se conserva como evidencia histórica en `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Evidencias/design-inicial-jira.md`; no acredita diseño implementado.

## Context Reference

- `openspec/context/multi-repo-context.md`, regenerado antes del refinamiento; snapshot anterior conservado en el SCRUM.
- `openspec/context/OPSXJ_BACKEND_RULES.md`: responsabilidades por repo, interfaces existentes, SQL parametrizado, DapperCrudEngine/QueryOptions, DI modular y pruebas focales.
- `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`: ERR-01..08 y evidencia por impacto, sin migración general.
- `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/02-Cambios-Tecnicos.md`: inventario y diccionario.
- `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/04-Contratos.md`: serialización y contratos.
- `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Diagramas/03-Estados.md`: matriz de transiciones.

Models contiene modelos e invariantes puras de dominio compartidas con persistencia; Repository persistencia; Services resolución de contexto/política; Api solo DI modular prevista; Core coordina SQL/pruebas/evidencia. DTOs públicos y Abstractions sin cambio previsto. No crear APIs, disparador, worker, procesamiento o activación productiva.

## Decisions

### D-01 — Reutilización y alcance (RQ-01)

Reutilizar ra_docproc_job, ra_docproc_artifact, ra_docproc_event, motores/perfiles OCR y lector existente. La intención durable administra admisión/confirmación/versionado y futura entrega al menos una vez hacia jobs existentes, nunca una segunda cola de ejecución. No implementar disparo, procesamiento, worker, adaptador Solicitud, backfill, React ni API pública en esta fase.

### D-02 — Identidad técnica y procesamiento por gabinete (RQ-02)

Procesamiento automático gobernado por política de base/gabinete, sin restricción por usuario creador, propietario o asignado y sin dependencia de radicación/workflow. Usuario solo auditoría cuando esté disponible. Identidad técnica = scope_key estable de base configurado en servidor + gabinete canónico + idDocumento. Resolver alias desde contexto servidor y comprobar IDbConnectionFactory.GetAvailableAliases(); resolver gabinete exacto desde IStorageRouteRepository.GetRoutesAsync, rechazando ausencia/ambigüedad. Configuración DocumentProcessing:StorageIntegration:BaseScopes asigna alias a clave estable; varios alias de la misma base deben mapear a la misma clave. Alias no configurado o sin scope no se admite; no aceptar alias, tablas o rutas libres del cliente. No se requiere crear otro sistema de organizaciones. Lectura y administración futuras mantienen autenticación/controles existentes de sus módulos, sin añadir ACL por usuario al procesamiento.

### D-03 — Política y pausa independiente (RQ-03)

Base ausente = disabled. Gabinete inherit/enabled/disabled: respectivamente hereda base, habilita o deshabilita. Perfil efectivo de gabinete si se especifica, en otro caso base. Perfil debe existir/estar activo; límites efectivos nunca exceden los límites técnicos del perfil. Sin perfil válido, enabled es configuración inválida. Actualización incrementa revision y escribe auditoría en la misma transacción; snapshot de revisiones/perfil/versiones/límites inmutable por intención. Pausa base o gabinete suspende pendientes, no borra trabajo dispatched/completed; reanudar no descubre históricos. No cambiar Enabled del hosted service.

### D-04 — Persistencia y migración compatible (RQ-04)

Tras inventario sin equivalente en código/DDL versionado, proponer ra_docproc_storage_policy, policy_audit, manifest, manifest_file, intent, extraction_link y retention_reference. Diccionario y restricciones en documentación del SCRUM. InnoDB, utf8; SHA-256 y estados ascii_bin; snapshots LONGTEXT, DATETIME UTC sin precisión fraccional. No JSON nativo, CHECK ni sintaxis reciente. SQL de creación exclusiva exige inventario de colisiones previo; rollback guardado se niega ante datos poblados/dependencias no reconocidas y no elimina tablas anteriores DocumentProcessing/OCR. No ejecutar migraciones sobre una base compartida. El inventario de código no certifica esquema desplegado.

La admisión puede preceder a los hashes: admission_key única identifica operación estable de almacenamiento + ámbito/documento + operación/perfil/versiones; dedupe_key permanece NULL hasta completar manifiesto. Materializar la clave completa es atómico; si ya existe intención equivalente, la pendiente pasa a obsolete con duplicate_of_id sin borrar evidencia. Comparar siempre identidad original. Detalle y tipos en el diccionario y 04-Contratos.

### D-05 — Estados y actualización condicional (RQ-05)

waiting_physical_confirmation, ready, paused, dispatched, completed, failed, cancelled y obsolete son estados de integración. La matriz del documento Diagramas/03-Estados.md gobierna transiciones. Actualizar con id + identidad + estado esperado + revision; cero filas = conflicto. No renombrar estados OCR existentes. Lease, attempts y next_attempt_at se persisten para fases posteriores; no ejecutan despacho en SCRUM-450.

### D-06 — Unicidad y serialización canónica (RQ-06)

Codificación v1: UTF-8 estricto sin BOM; campos de texto NFC precedidos de longitud UInt32 big-endian en bytes; enteros positivos con representación decimal invariante dentro del campo; nulos diferenciados de vacío. SHA-256 en hexadecimal lowercase. Clave de intención contiene ámbito completo, gabinete, idDocumento, content_version, operation, profile_key, profile_version y extractor_version. No requestId, hora ni versión de política; cambios efectivos de extracción se reflejan en profile_version. UNIQUE(dedupe_key) completo; solo error específico de duplicado provoca relectura y comparación de bytes canónicos originales. Colisión con identidad distinta = conflicto controlado. Índices estado/next_attempt_at/id y ámbito/gabinete/documento. No SKIP LOCKED ni promesa de exactamente una vez.

### D-07 — Manifiesto completo y versiones (RQ-07)

Archivo confirmado = ordinal estable + logical_file_id + SHA-256 individual + tamaño. Ordenar por ordinal y logical_file_id ordinal; rechazar conjunto vacío, duplicados, hashes inválidos y tamaños negativos. ContentVersion deriva del manifiesto completo, sin rutas ni timestamps. ProfileVersion = digest de configuración efectiva de perfil/motor; ExtractorVersion = identificador explícito de implementación/configuración. Cambiar perfil/extractor cambia identidad de extracción aunque el contenido sea igual. Preparación futura fuera de HTTP captura token del conjunto confirmado, calcula hashes y revalida token/listado; cambio descarta preparación y conserva espera. Esta fase implementa cálculo puro/persistencia, no lectura de archivos en almacenamiento HTTP.

### D-08 — Contratos previstos y ERR-01..08 (RQ-08)

Documentar propuestas bajo api/document-processing siguiendo AppResponses<T> y reglas reales del módulo; no crear controllers ni DTOs públicos en esta fase. Contratos futuros de consulta, reintento, backfill y seguimiento definidos en 04-Contratos; procesamiento independiente del usuario según D-02. Aplicar Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md a futuras fronteras HTTP y sus productores. apiErrorReview.scope=not_applicable solo tras demostrar que diff interno no modifica errores/contratos HTTP existentes; no alegar cumplimiento runtime por prompt-review/build.

### D-09 — Retención y revocación (RQ-09)

Vincular extracción por versión/archivo con jobs/artefactos existentes, sin duplicar texto. Referencias consumidoras opacas en retention_reference; vínculos restrictivos, sin purga silenciosa ni TTL inventado. Verificar tipos/engine reales antes de FK a ra_docproc_job/ra_docproc_artifact; protección debe impedir su borrado en cascada cuando hay referencias. Reextracción genera nueva versión y conserva anterior; liberar referencia es explícito y auditado. Retener por auditoría no autoriza leer: el futuro lector debe comprobar acceso vigente y borrado del documento. No modificar lector actual ni prometer revocación desplegada en esta fase.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence
Topology template: none
Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/745
Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | revisión y CI |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | DB real compatible y CI |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | política e identidad verificadas; CI |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Services, MiApp.Repository | composición y CI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | evidencia vigente y CI |

Reconciliar impacto provisional traceability_only antes de publicar. No publicar ni activar OCR como consecuencia automática del refinamiento. Sin DB compatible aislada no se acredita migración, rollback o concurrencia; Docker no es requisito.
