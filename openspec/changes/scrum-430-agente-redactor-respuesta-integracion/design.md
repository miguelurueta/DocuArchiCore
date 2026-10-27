## Context

SCRUM-430, AGENTE-REDACTOR-RESPUESTA-INTEGRACION. Esta fase adapta el histórico y establece el contrato transversal; no construye el generador. Fuente: Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md. Secuenciación: Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/Orden-Consolidado-Tickets-Jira-OCR-Contextos-Agente-Redactor.md.

## Context Reference

- openspec/context/multi-repo-context.md, regenerado; snapshot previo y diseño inicial Jira preservados en la carpeta técnica del SCRUM.
- openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md.
- Inventario de código, commits y consumidores: carpeta técnica, 03-Cambios-Tecnicos.md y Evidencias/inventario-refinamiento.json.
- El flujo workspace:reconstruct pasó build y validación previa de API. validateOnly no equivale a HTTP real, ni a prueba de esta implementación aún inexistente.

## Goals / Non-Goals

Objetivos: mantener contrato histórico observado, entregar envelope común, referencias comprobables, aislamiento por ámbito autorizado y errores seguros; dejar pruebas y puertos reutilizables a siguientes proveedores.

Fuera de alcance: React, LLM/generación, envío/radicación, nuevos extractores/colas, habilitación OCR, migración general de APIs, proveedores completos solicitud/solicitante y cierre integrado de SCRUM-442/443. No añadir otra ruta de consulta histórica ni un endpoint de validación del agente.

## Decisions

### D-01 — Alcance y compatibilidad (RQ-01)

Reutilizar POST api/GestionCorrespondencia/respuestas/contexto-historico, su request y AppResponses<RespuestaHistoricalContextResponseDto>. Conservar nombres PascalCase actuales: Program.cs configura PropertyNamingPolicy=null. Conservar success/message/data/meta/errors, Fuentes, DatosFaltantes, Respuestas, Documentos, RequestId, Limits, SourceCoverage y sus valores observados. Fallo de servicio continúa 400 y éxito 200; no corregir a 500 indiscriminadamente porque el atributo Swagger no coincide con la resolución actual. Autenticación conserva sus 401/403. Congelar baseline HTTP serializado antes de tocar productores o consumidores. Añadir la propiedad opcional AgentContext (omitida cuando no está habilitada), sin un segundo RequestId/requestId en el mismo objeto ni renombrados globales de JSON.

### D-02 — Envelope y contratos comunes (RQ-02)

MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun contiene envelope y SourceRef reutilizables. AgentContext usa nombres JSON explícitos lowerCamelCase: schemaVersion=agent-context-v1, requestId, contextRequestId, contextStatus, warnings[], missingData[], limits.truncated, sources[]. Colecciones siempre arrays, incluso en fallo. contextRequestId es UUID por consulta generado por servidor; requestId conserva correlación HTTP, puede repetirse y nunca es clave única de evidencia. SourceRef incluye sourceType, stableSourceId, sourceVersion, extractionRef, fragmentId, contextRequestId, confidence y usage. Referencias de metadatos pueden tener extractionRef/fragmentId nulos; texto documental no es citable si faltan identidad exacta o versión. confidence es obligatoria en histórico y solicitante; usar baja si no hay evidencia para elevarla, sin inventar puntuaciones. Los contratos internos/interfaces comunes van en Services/.../AgentContext/Comun, sin incorporar DTOs al proyecto Abstractions, hoy independiente.

### D-03 — Estados, límites y lectura (RQ-03)

Envelope común solo ready/partial/empty/stale/failed. empty exige consulta autorizada completa sin evidencia; límites alcanzados, fragmentos omitidos, exclusión por política o espera producen partial, nunca empty. stale identifica versión desactualizada; errores técnicos de lectura producen failed. El bloque común puede degradar a partial aunque el campo histórico siga con el estado previo para compatibilidad; advertir por qué. No renombrar estados de tablas ni extracción. Reutilizar límites existentes: respuestas default 10/máximo 25, documentos 20/50; solo trámite aplica 5/10. Un límite alcanzado sin prueba de totalidad es conservadoramente truncado. Ninguna consulta de contexto abre originales, espera OCR ni prepara trabajo.

### D-04 — Identidad y versiones sin fragmentos inventados (RQ-04)

Reutilizar ámbito estable configurado por servidor y tupla documento de SCRUM-450. Identidad documental común excluye respuesta/solicitud, perfil, usuario y alias alternativo; representar stableSourceId opaco como digest SHA-256 de codificación canónica versionada de ámbito/gabinete/documento. No exponer scope_key ni regenerar ID por proveedor. Metadatos no documentales tienen identidad/versionado propio; no exigir job OCR artificial. SourceRef.sourceType es historico para este proveedor; tipo legacy principal/anexo/respuesta se conserva en DTO antiguo y en metadatos internos.

No reutilizar BuildFragmentId(...,1) como identidad inmutable. El productor ya serializa objetos {FragmentId,Sequence,Text}, mientras ParseFragments intenta List<string> y puede perderlos. El adaptador debe reconocer ambos formatos y obtener el ID persistido, hash/versión y vínculo verificable; las cadenas sin procedencia demostrable no se promueven a fuentes citables. No cambiar aquí el productor DocumentProcessing ni inventar extractionRef a partir de hora, requestId, índice o version=1. Si los datos actuales no permiten verificar una cita, common.sources no la anuncia como resoluble, el envelope es partial y registra source_not_found; los campos antiguos se conservan. El cierre del productor/lector compartido corresponde a 442/443 después de 453.

### D-05 — Evidencia mínima y resolución exacta (RQ-05)

Política conservadora de esta propuesta: persistir referencias y hashes, no copiar fragmentos, resúmenes ni prompts. Estructura propuesta en 03-Cambios-Tecnicos.md: ra_context_history_call_evidence, una fila inmutable por scope_key + context_call_id con versión de contrato, manifiesto de referencias exactas, digest, truncamiento, created_at y expires_at. No reutilizar operation_id de indexación ni X-Request-Id como identidad de consulta. La configuración positiva EvidenceRetentionDays es obligatoria al habilitar este adaptador; no asignar TTL productivo arbitrario. Expiración lógica impide resolución; eliminación física requiere operación separada y autorizada, fuera de esta fase. Persistir solo identificadores opacos/hashes, sin filtros ni contenido. Si no se puede registrar evidencia, devolver fallo controlado sin anunciar citas válidas ni degradar silenciosamente a ready.

IAgentContextSourceResolver resuelve (contextRequestId,sourceType,stableSourceId,fragmentId) dentro del ámbito actual y contrasta sourceVersion/extractionRef y digest contra la evidencia registrada. Solo retorna el fragmento exacto si sigue disponible y autorizado. Ante reindexación, devolver versión anterior si el almacén aún la conserva; si no, source_not_found. Nunca recuperar el texto más reciente como sustituto. truncated_context es un hallazgo independiente y no desaparece aunque exista una cita válida. No añade endpoint público. Entregar fixtures/puertos para proveedores aún inexistentes, no un resolver ficticio que siempre tenga éxito.

### D-06 — Autorización, aislamiento y privacidad (RQ-06)

Resolver defaulalias/usuarioid desde claims validados; comprobar alias permitido por IDbConnectionFactory y mapear a ámbito estable con la configuración ya usada por SCRUM-450. Alias del body o IDs de otras bases no autorizan acceso. QueryOptions.DefaultAlias delimita hoy conexión; no afirmar que la ausencia de tenant_key en los índices históricos prueba por sí sola fuga, ni que prueba aislamiento completo. Inventariar relación alias/base y comparar dos ámbitos sintéticos. Toda consulta de evidencia nueva filtra scope_key; resolver revisa autorización vigente del documento y borrado antes de texto, conteos o citas. Reutilizar control de lectura del módulo donde exista y extenderlo detrás de una interfaz si se confirma ausente; no confundir permiso administrativo de indexación con lectura de contexto. Los lectores OCR existentes no bastan como prueba de autorización por documento. No conceder acceso por conservar evidencia antigua. La revisión de acceso se prueba también tras revocación dentro del mismo ámbito.

### D-07 — Errores HTTP incrementales (RQ-07)

Aplicabilidad: existing_api_errors. Reutilizar RespuestaHistoricalContextErrorCatalog/ErrorResponseFactory y mecanismos comunes; no crear otra familia de errores. Productores actuales: repository Error usa detalle crudo; service Failure recibe upstreamErrors; factory los descarta; controlador registra radicado y usa result.success para HTTP. Corregir estos puntos dentro del alcance tocado.

Aplicar ERR-01..08: mantener Code/UserMessage/message/HTTP; añadir diagnóstico seguro disponible en meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail cuando existe; conservar causa conocida/desconocida y resultado fallido sin excepción; no inventar causa genérica ni sustituirla por fallos secundarios. Sanitizar antes de truncar con descripciones controladas frente a SQL, rutas, secretos, stacks y datos personales tanto en HTTP como logs. Correlacionar requestId, stage, operation, errorCode, metaStatus, durationMs y usuarioId pertinente; retirar radicado/contenido de logs tocados. Mantener Production observable en respuesta HTTP. Pruebas deben observar bytes serializados, status y logs, con éxito, validación, claims, causa conocida/desconocida, Success=false y compensación solo si existe. Registrar ocho requisitos con explicación/code/test/result/hashes/comando real en architecture-review.json.apiErrorReview; no declarar passed durante planificación.

### D-08 — Entrega, evidencia y activación (RQ-08)

Flag propuesta AgentContext:HistoricalContract:Enabled=false por defecto. No activar OCR, cambiar rutas ni modificar configuración productiva. Activar solo en entorno de validación con retención y ámbito configurados y esquema inventariado. Modelos/repositorios nuevos requieren confirmar estructura propuesta antes de crearlos; MySQL 5.1, InnoDB, UTF-8, sin JSON nativo, procedimientos ni DELIMITER. DDL aditivo conserva datos existentes; rollback de binarios deshabilita bloque común y conserva referencias; no eliminar evidencia poblada para revertir.

Inventario E2E local ejecutado: no encontró caso específico 430. Reutilizar runner/auth/httpClient de Tools/e2e-agent, pruebas live de SCRUM-294 y negativas de 364; crear escenario 430 con fixtures sintéticos autorizados. Contrato .NET con Kestrel en Production observa HTTP real; E2E live cubre servicio/repositorio/DB mediante el servidor de pruebas, con credenciales fuera de evidencia. Regex o tests con mocks no sustituyen ese recorrido. Completar documentación propia con nueve documentos y cuatro diagramas, matriz RQ/código/prueba/resultado y traspasos ERR a cada hermano. El refinamiento no autorizaba por sí solo implementar; la continuación posterior solicitada por el usuario autorizó implementación, E2E real y continuación del flujo. La activación productiva permanece deshabilitada.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.
Alcance: adaptar de forma compatible POST api/GestionCorrespondencia/respuestas/contexto-historico y sus productores de errores; no migrar otras APIs.

Aplicar ERR-01 a ERR-08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md durante implementación y pruebas. Separar errors[].Code público estable y errors[].UserMessage funcional del diagnóstico técnico; conservar message y meta.RequestId. Publicar en meta.Metadata los valores disponibles de Stage, Operation, TechnicalCode y TechnicalDetail, sin inventar causas desconocidas.

Preservar causa principal y cadena del repositorio al servicio y HTTP, incluso Success=false sin excepción; consumir upstreamErrors sin perder la causa y distinguir errores secundarios de rollback o compensación. Sanitizar antes de truncar: no publicar ex.Message crudo, ex.ToString(), SQL, rutas absolutas, stack traces, secretos ni datos personales o documentales. Usar descripciones controladas cuando la limpieza no pueda garantizarse.

Correlacionar respuesta y logs por requestId con stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente; no registrar tokens, passwords, connection strings, SQL sensible ni contenido documental. El diagnóstico público sanitizado debe estar disponible en Production y visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete en esta fase.

Inspeccionar consumidores, serializadores y resolución de HTTP status para preservar message, Code y estados previos. Ejecutar pruebas de respuesta HTTP serializada, contrato, compatibilidad, propagación de causa conocida/desconocida, resultado fallido sin excepción, sanitización antes de truncar, correlación observable y configuración Production. Compensación se prueba cuando exista, o se demuestra su ausencia. Registrar ocho entradas ERR con código/prueba/resultado, hashes, comandos realmente ejecutados y explicación en architecture-review.json.apiErrorReview; no aprobar por prompt-review, build o lista de campos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence
Topology template: none
Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/746
Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | modelo de evidencia y esquema confirmados |
| 2 | MiApp.DTOs | implementation | repo_build | none | snapshots JSON previos y aditivos |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | DB real y aislamiento comprobados |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | resolución, privacidad y errores verificados |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.Services, MiApp.DTOs | HTTP Production compatible y DI |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | ERR-01..08 y E2E real del histórico |

## Risks / Trade-offs

- El histórico actual no garantiza identidad/versiones de todos los fragmentos; esa ausencia se expone como parcial/no resoluble, no se compensa con conocimiento general.
- Conservar referencias no garantiza retener texto; aceptar source_not_found evita almacenar otra copia sensible y exige integración futura real con 453/442/443.
- El envelope anidado es un adaptador compatible; futuros consumidores consumen AgentContext, mientras los antiguos conservan su payload. No afirmar adopción por consumidores externos no inventariados.
- Escrituras de evidencia hacen la lectura no puramente read-only en metadatos; no escriben estado del caso ni disparan preparación. Exigir límites y transacción corta, nunca red externa dentro de la transacción.
- Pruebas de permisos pueden revelar controles hoy ausentes; son bloqueantes para habilitar la nueva resolución y no justifican una migración general.

## Migration Plan

Inventario y baseline -> esquema revisado/aditivo en DB aislada -> contratos -> persistencia -> adaptador/resolver -> endpoint y DI -> HTTP Production/DB/E2E -> revisión por requisito -> publicación autorizada. Con flag deshabilitado, clientes mantienen contrato previo; binarios pueden revertirse sin DROP. No aplicar SQL a la base de la aplicación durante refinamiento.

## Open Questions

No se requiere otra decisión funcional para esta propuesta conservadora. Se solicitó preferencia de retención; si se elige guardar texto, sustituir D-05 y revisar privacidad/TTL antes de implementar. Confirmar valor operativo de EvidenceRetentionDays, fixtures de autorización y estructura desplegada son prerrequisitos de habilitación, no evidencia ya obtenida.
