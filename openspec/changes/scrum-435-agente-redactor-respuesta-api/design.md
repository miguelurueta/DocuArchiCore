## Context

Jira SCRUM-435: https://contasoftcompany.atlassian.net/browse/SCRUM-435. Fuente íntegra en Source-Jira-Context.md. Inventario inicial .tmp/scrum435-inspeccion-inicial.json y commits de siete repos antes de editar.

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
<!-- documentation-radiography-policy: v1 -->

Aplicar openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Aplican DOC-01..08, LEG-01..08 y ERR-01..08, incluidos traspasos explícitos a repos hermanos; AGENTS.md no se hereda allí.

## Decisiones

1. API existente: POST api/GestionCorrespondencia/solicitudes/contexto-documental. Conservar acción, ruta, autorización y serialización; no crear endpoint paralelo. Aunque el texto Jira histórico indica API nueva, la revisión ERR corresponde existing_api_errors.
2. Nuevo IConsultaContextoPreparadoSolicitudService/ConsultaContextoPreparadoSolicitudService en MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ConsultaContextoPreparadoSolicitudService.cs. El controller depende de este orquestador; este consume ISolicitudDocumentalExtractionService. El lector sigue dependiendo del servicio metadata original. No hay dependencia inversa ni registro directo en Program.cs.
3. Mantener data.agentContext.schemaVersion=agent-context-v1, sources/contextRequestId/requestId y todos los campos previos. Añadir data.schemaVersion=solicitud-document-context-v2 y contadores exclusivos en sourceCoverage, sin aplanar el envelope. Los nombres propuestos de Jira se mapean al contrato real en documentación y pruebas.
4. Añadir flags de request incluirFragmentos=true, incluirResumen=true, incluirUrlsTemporales=false por defecto. Fragmentos false evita leer texto y retorna arrays vacíos; resumen sigue null porque no hay productor. URLs true se rechaza400: ninguna respuesta entrega URLs, bytes, rutas ni alias de base de datos. MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/ conserva las clases actuales.
5. Leer disponibilidad persistida de todos los documentos autorizados para cobertura exclusiva independiente de maxDocuments. Leer texto únicamente del subconjunto retornado y solo si se pidió. Distinguir cobertura de fuentes de truncamiento de la salida; revalidar inventario, revisión, ACL y sellos antes de retornar. Una fuente común ready sin asociaciones vigentes no se considera preparada.
6. Conservar fragmentId y páginas comunes (null cuando desconocida); añadir sourceFileRef desde la referencia validada del núcleo, nunca una ruta. Límites de documentos, fragmentos, caracteres y4000 tokens estimados existentes. Mantener ready/partial/empty/failed/stale y los nueve estados documentales. empty exige inventario autorizado completo vacío.
7. Mantener metadata autorizada y CAS/indexador existentes; consulta sin escrituras, jobs, extracción, polling o acceso físico. IdRespuestaRadicado opcional. De ra_respuesta_radicado solo ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_AREA; no usar sus campos históricos de WF/gabinete/imagen. Sin SQL nuevo: el esquema432 y resultados comunes bastan.
8. Reutilizar FronteraHttpSolicitudDocumental, ResultadoAutorizacionSolicitudDocumental, catálogo y fábrica. Preservar códigos/HTTP/message de rechazos existentes y causa interna de fallos de metadata. Conflictos de revisión actuales se traducen409 sin fragmentos viejos; referencias comunes inválidas fallan con diagnóstico controlado. Stage/Operation reales de lectura preparada; causa conocida/desconocida, resultado fallido sin excepción, sanitización antes del truncado y correlación probadas en Production. No ampliar diagnóstico a mensajes arbitrarios.
9. Unificar la correlación con punto admitida por frontera HTTP y rechazada hoy por el lector. No conceder permisos desde el body ni desde flags OCR. Logging estructurado sin documentos, secretos, SQL o rutas.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | CI y contrato aprobados |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | DTOs integrado con CI |
| 3 | DocuArchi.Api | consumer | repo_build | MiApp.Services, MiApp.DTOs | Dependencias integradas con CI |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services, DocuArchi.Api | Reconstrucción final y CI de repos de código |

## Pruebas y documentación

Extender regresión HTTP y del adaptador; añadir pruebas del orquestador, DI sin ciclos, flags, cobertura autorizada independiente de límites, errores y serialización. Reutilizar runners existentes:431 para HTTP/auth/tablas y434 para resultados comunes/indexación/oráculo, extendiendo el modo435 para observar el texto real por HTTP. Ready/partial/empty y errores reales acreditados sin simular PASS. Datos existentes, login real, evidencia de entradas/salidas/tablas antes/después y permisos restituidos cuando se prueben revocaciones. No introducir JWT sintético en E2E real.

Carpeta Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-435-api-contexto-documental-preparado:01..09, resumen de funciones con rutas, inventario, flujo técnico textual, clases con miembros, secuencia del POST con callbacks MVC/helpers/serialización y variantes internas. SVG/PNG/Visor revisados, qualityPolicy radiografia-v1, reporte DOC y revisión LEG/ERR por hashes vigentes. Validación documental solo local, sin nuevos jobs de CI.

## Contexto multirepo vigente

openspec/context/multi-repo-context.md se regenera con catalogo y fuentes versionadas. Api usa el checkout administrado de SCRUM-435 para preservar las configuraciones del usuario; se entrega a los checkouts primarios antes de E2E.
