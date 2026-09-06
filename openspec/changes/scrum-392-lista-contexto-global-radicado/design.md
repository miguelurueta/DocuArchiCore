## Context

- Jira issue key: SCRUM-392
- Jira summary: LISTA-CONTEXTO-GLOBAL-RADICADO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-392

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT JIRA - Backend contexto documental global y CONSULTA ROL ESPERADO Actúa como arquitecto backend .NET senior y ejecutor multirrepositorio. Implementa y verifica la capacidad completa; no entregues sólo análisis o pseudocódigo. Dominios involucrados: Core, JWT, autorización por recurso, MySQL 5.1, DapperCrudEngine , QueryOptions , AppResponses<T> , Radicación, Workflow, Gestor Documental y permisos del visor PDF. FUENTE DE VERDAD Leer completamente antes de modificar código: Docs/Architecture/ListaDcoumentosRadicado/Exploracion/exploracion-contexto-documental-global-consulta.md
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/configuracion-permisos-visor-consulta.sql
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-CONTEXTO-DOCUMENTAL-GLOBAL-CONSULTA.md Este documento es la versión compacta para Jira. La exploración y el prompt extenso gobiernan los detalles no repetidos aquí. No contradecirlos ni crear decisiones paralelas. Decisión cerrada: no implementar contextToken en v1. Cada API sensible debe revalidar en servidor identidad, contexto, acceso al recurso y permiso específico. OBJETIVO Implementar: GET /api/gestor-documental/radicados/{radicado}/contexto-documental El endpoint inicializa el módulo documental reutilizable y entrega el contexto canónico para consumir: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query
GET /api/gestor-documental/permisos-visorpdf/implementaciones/{codigoImpl}/mis-permisos Crear el modo funcional estrictamente de lectura: sourceModule = CONSULTA
codigoImpl = consulta
documentRelationScope = documentsOnly CONSULTA permite resolver, listar y visualizar según permisos efectivos. Prohíbe almacenar, agregar, editar, reemplazar, firmar, eliminar o ejecutar cualquier acción persistente. ALCANCE Y RUTAS CANÓNICAS Repositorios afectados según responsabilidad: DocuArchi.Api       -> Controller, frontera HTTP, Swagger y DI.
MiApp.DTOs          -> Request/response serializable.
MiApp.Models        -> Modelos internos y catálogos.
MiApp.Services      -> Orquestador, resolvers, políticas y errores.
MiApp.Repository    -> Lecturas parametrizadas y permisos.
DocuArchiCore       -> Tests, documentación y SQL gobernado. Rutas físicas obligatorias: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Revisar antes de crear piezas: ListaDocumentosRadicadoController.cs
ListaDocumentosRadicadosDtos.cs
ListaDocumentosRadicadoService.cs
IListaDocumentosRadicadosRepository.cs
VisualizacionDocumentoController.cs
PermisosVisorPdfController.cs
IPermisosVisorPdfService.cs
IPermisosVisorPdfRepository.cs
AuditModuleCatalog.cs
DeleteSourceModuleCatalog.cs
StorageDeleteRestrictionPipeline.cs
SolicitaGabineteRadicadoWorkflowService/Repository
RadicacionPendienteEstadoActivoService/Repository
TomarRadicadoPendienteService/Repository
IRadicacionLegacySourceRepository.cs No duplicar lógica existente. Extraer reutilización focal cuando conserve la semántica. Controller obligatorio: [ApiController] , [Authorize] , ruta Gestor Documental, sin reglas de negocio. Regla del borde: no SQL, no repository directo, delegar a service/use case. DI modular obligatoria: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration) Program.cs sólo conserva la llamada de alto nivel; no agregar una lista de registros directos. CONTRATO HTTP Parámetros: Parámetro Regla radicado route obligatorio y no vacío sourceModule query opcional; omitido se normaliza a CONSULTA ; informado sólo acepta CONSULTA en v1 resolutionSource query obligatorio: RADICACION o WORKFLOW tipo query opcional, exclusivo de Radicación: entrante o saliente idRutaWorkflow query obligatorio y positivo para Workflow; no aplica a Radicación idTareaWorkflow query obligatorio y positivo para Workflow; llave principal No derivar sourceModule desde resolutionSource , ni inferir la fuente por formato/existencia del radicado. Ejemplos: GET /api/gestor-documental/radicados/2600496700080/contexto-documental?sourceModule=CONSULTA&resolutionSource=RADICACION&tipo=entrante

GET /api/gestor-documental/radicados/EXT-2026-001/contexto-documental?sourceModule=CONSULTA&resolutionSource=WORKFLOW&idRutaWorkflow=12&idTareaWorkflow=345 Respuesta 200 : {
  "success": true,
  "message": "OK",
  "data": {
    "radicado": "2600496700080",
    "tipo": "entrante",
    "nombreGabinete": "CORRESPO",
    "sourceModule": "CONSULTA",
    "codigoImpl": "consulta",
    "nombreModulo": "consulta",
    "campoRadicado": "ENLASE",
    "documentRelationScope": "documentsOnly",
    "idTareaWorkflow": null,
    "businessKey": "2600496700080"
  },
  "meta": {
    "status": "ok",
    "requestId": "request-id-real",
    "responseVersion": "1.0"
  },
  "errors": []
} Usar ContextoDocumentalRadicadoDto con nulabilidad explícita. radicado , nombreGabinete , sourceModule y codigoImpl son obligatorios. También implementar tipo , nombreModulo , campoRadicado , documentRelationScope , idTareaWorkflow y businessKey . La API tiene PropertyNamingPolicy=null : garantizar camelCase con JsonPropertyName o solución focal, sin cambiar globalmente APIs existentes. Todo éxito usa exactamente message="OK" , meta.status="ok" , meta.requestId real, meta.responseVersion="1.0" y errors=[] . Frontend decide por HTTP/ success / errors[].code , no por textos. ARQUITECTURA ContextoDocumentalRadicadoController
  -> IContextoDocumentalRadicadoService
     -> IContextoDocumentalResolver
        -> RadicacionContextResolver
        -> WorkflowContextResolver
     -> resolver compartido gabinete/campo
     -> política CONSULTA -> consulta + documentsOnly + readOnly
     -> ContextoDocumentalRadicadoDto Separar conceptos: sourceModule : intención funcional; no autoriza. resolutionSource : resolver de datos explícito. codigoImpl : implementación persistida de permisos PDF. Centralizar CONSULTA -> consulta ; prohibido derivarlo mediante ToLowerInvariant() o repetir switches. RESOLUCIÓN RADICACIÓN Entrada: radicado, tipo opcional, defaulalias y usuario autenticado. Flujo: radicado + tipo
 -> datos de Radicación/tipo_doc_entrante
 -> nombreGabinete
 -> detalle_gabienete WHERE GABINETE=@gabinete AND CAMPO_RADICADO=1
 -> campoRadicado Reglas: operación global, no limitada al estado activo del usuario; no codificar CORRESPO , ENLASE , tarea o gabinete; conservar detalle_gabienete mientras sea el nombre físico real; validar campo documental permitido ( RADICADO / ENLASE inicialmente); businessKey=radicado en CONSULTA/Radicación; devolver tarea persistida o null . tipo se normaliza trim/minúscula: Caso HTTP omitido y contexto único 200 omitido y entrante/saliente distintos 409 válido y coincide 200 válido y no coincide 404 inválido o vacío explícito 400 Es filtro; nunca sobrescribe el persistido ni revela en 404 que existe bajo otro tipo. RESOLUCIÓN WORKFLOW Y RADICADOS EXTERNOS Entrada: radicado URL, idRutaWorkflow , idTareaWorkflow , defaulalias , defaulaliaswf y usuario. idRutaWorkflow -> catálogo confiable -> nombreRuta validado
nombreRuta + idTareaWorkflow -> DAT_ADIC_TAR{nombreRuta}
 -> RADICADO + ID_GABINETE + ID_IMAGEN
ID_GABINETE -> configuracion_gabinete -> nombreGabinete
nombreGabinete -> detalle_gabienete(CAMPO_RADICADO=1) -> campoRadicado Reglas: idRutaWorkflow e idTareaWorkflow positivos; exigir defaulaliaswf sólo en Workflow; ruta física exclusivamente desde catálogo confiable y allowlist/regex; nunca usar texto libre del cliente en tabla dinámica; comparar radicado recuperado con URL; diferencia o múltiples filas para ruta+tarea: 409 ; ninguna fila: 404 ; tipo enviado: 400 ; respuesta usa tipo=null . Radicados externos ajenos a Radicación usan Workflow. El gabinete procede de la tarea y configuracion_gabinete , no de ra_relacion_radicado_externo_expediente ; esa relación sirve para expediente. Reproducir la semántica útil legacy sin sesión: ruta+tarea gobiernan cuando el cliente selecciona Workflow; de lo contrario debe seleccionar Radicación explícitamente. UNICIDAD Y CONFLICTOS No existe precedencia ni fallback entre fuentes. Consultar sólo resolutionSource . 0 coincidencias -> 404
1 contexto semántico -> 200
varias filas equivalentes -> consolidar -> 200
varios contextos diferentes -> 409 Comparar normalizadamente al menos: radicado, tipo, gabinete, campo radicado y tarea. Prohibido ocultar ambigüedad mediante FirstOrDefault , LIMIT 1 , primera/última/más reciente o estado activo. En Workflow, ruta+tarea debe ser única y el radicado URL es una precondición, no un valor corregible. CONSULTA, SQL Y PERMISOS Usar el script aprobado de exploración. No crear tablas nuevas. Configurar: ra_vis_per_implementacion: codigo_impl=consulta
default consulta: pdf.view=true; restantes=false
perfil LECTOR propio: pdf.view=true, pdf.zoom=true; restantes=false No asignar el perfil masivamente: defaults cubren usuarios actuales/futuros. Asignaciones sólo por negocio explícito. Conservar precedencia: override > perfil activo > default implementación > deny Después del cálculo aplicar siempre: permisosFinales = permisosConfigurados INTERSECCIÓN {pdf.view,pdf.zoom} Descarga, impresión, rotación, firma y permisos presentes/futuros quedan falsos aunque un override los habilite. Implementación inexistente/inactiva falla cerrada. No afectar otras implementaciones. Antes de aplicar SQL: validar esquema, columnas, tipos y claves únicas usadas por ON DUPLICATE KEY ; asegurar MySQL 5.1 y transacción; detectar duplicados en vez de silenciarlos con LIMIT 1 ; probar primera y segunda ejecución idempotente; documentar verificación y rollback. mis-permisos sigue siendo fuente de verdad. El contexto sólo entrega codigoImpl . SEGURIDAD DE SOLO LECTURA JWT/claims confiables: usuarioid , defaulalias y, sólo para Workflow, defaulaliaswf . No recibir usuario o alias por request. No son autorización: sourceModule , resolutionSource , codigoImpl , gabinete, campo, scope, radicado, ruta o tarea enviados por cliente. Resolver/validar valores canónicos y acceso en servidor. Listado Adaptar backend de ListaDocumentosRadicados/query : reconocer CONSULTA como lectura; validar que gabinete/campo/documento correspondan al contexto canónico; impedir enumeración cruzada manipulando gabinete; para CONSULTA no devolver agregar, eliminar ni acciones avanzadas mutables; mantener visualizar y los tres scopes existentes para consumidores autorizados; no reutilizar DeleteSourceModuleCatalog como catálogo general. La ausencia de botones es UX, no autorización. Visualización Antes de emitir URL temporal: exigir pdf.view para consulta ; comprobar acceso al contexto y que documento pertenezca a gabinete/radicado; no confiar sólo en NombreGabinete + IdDocumento ; mantener token temporal de descarga ligado al usuario y expiración; no registrar el token. Ese token no es contextToken . Mutaciones Auditar y proteger almacenamiento, eliminación, edición de metadata/tipología, reemplazo, firma y actions persistentes. Cada operación exige: usuario autenticado + permiso backend específico + acceso al recurso + invariantes Permisos PDF nunca autorizan escritura. Rechazar únicamente el literal CONSULTA es insuficiente: cambiar sourceModule no debe elevar privilegios. Agregar CONSULTA al catálogo general de contexto/auditoría cuando aplique, pero excluirlo del allowlist de eliminación. Si el catálogo mezcla reconocimiento con autorización, separar conceptos y conservar el pipeline de restricciones existente. ACCESO A DATOS DapperCrudEngine + QueryOptions obligatorios para repositories nuevos. SQL y filtros parametrizados; no SELECT * . identificadores dinámicos sólo desde catálogo confiable y validación estricta. distinguir cero filas, conflicto y error de infraestructura. un fallo de BD no puede convertirse en 404 /lista vacía. controller sin SQL; service sin SQL improvisado. no abrir conexión/transacción en controller. no crear efectos laterales desde resolvers. evitar N+1 y revisar índices/plan de consultas nuevas. Una excepción a QueryOptions sólo si técnicamente no soporta el caso, con justificación, riesgo, aprobación y pruebas específicas. ERRORES Y HTTP HTTP Uso 200 contexto único 400 contrato/fuente/combinación/tipo inválido 401 JWT inválido o ausente 403 sin acceso al contexto/recurso/implementación 404 no encontrado en resolver seleccionado 409 ambigüedad, tarea duplicada o radicado incompatible 500 inesperado sanitizado Códigos mínimos: GD_DOCUMENT_CONTEXT_INVALID_REQUEST
GD_DOCUMENT_CONTEXT_SOURCE_INVALID
GD_DOCUMENT_CONTEXT_NOT_FOUND
GD_DOCUMENT_CONTEXT_FORBIDDEN
GD_DOCUMENT_CONTEXT_AMBIGUOUS
GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH
GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID
GD_DOCUMENT_CONTEXT_UNEXPECTED Patrón obligatorio: ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , Tests y Sanitizacion. Contrato AppResponses<T> con Code funcional, UserMessage y requestId . No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage . Sanitización de SQL, rutas, secretos, stack trace y detalles de tablas dinámicas. Diagnóstico técnico sólo en logs. No devolver todos los fallos como 400 ; mapear resultado de dominio a HTTP. No filtrar existencia de recursos ajenos mediante mensajes diferenciados. SWAGGER/OPENAPI Documentar en Swagger/OpenAPI: método, ruta, parámetros, Bearer, request/response, AppResponses<T> , ejemplos, códigos HTTP y funcionales. Verificar inclusión en documento/tag gestor-documental y que no caiga en cross-cutting . No alterar configuración global si el prefijo vigente ya clasifica correctamente. OBSERVABILIDAD Logs estructurados: requestId , usuarioId , fase/stage , durationMs , errorCode , metaStatus , módulo, resolver, radicado sanitizado/hash, tipo, ruta/tarea, cantidades de candidatos/contextos y HTTP. Usar Information para inicio/éxito, Warning para validación/404/403/409 y Error para infraestructura inesperada. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, JWT, Authorization, archivos ni rutas físicas. PRUEBAS OBLIGATORIAS Implementar y ejecutar build, unit/focal, contract/DI/repository/integration/security/regression/E2E según impacto. Cobertura mínima: ruta, [Authorize] , camelCase, envelope/meta y todos los HTTP; Radicación entrante/saliente, filtro, históricos equivalentes/conflictivos, sin estado activo, gabinete/campo configurables; Workflow con ruta+tarea, alias condicional, tarea ausente/duplicada, mismatch, tabla segura y tipo prohibido; radicado externo con gabinete proveniente de tarea; resolutionSource obligatorio y sólo se invoca resolver seleccionado; seed repetible sin duplicados, defaults, LECTOR y ausencia de asignación masiva; allowlist posterior a override y permiso futuro denegado; CONSULTA sin acciones mutables; visualización con permiso y acceso al recurso; ataques cambiando módulo, implementación, gabinete, ruta, tarea o documento; mutaciones directas rechazadas sin capacidad específica; regresión de RADICACION, WORKFLOW, DOCUARCHI, PRODUCCION, scopes y token temporal existente; fallo BD diferenciado de no encontrado; DI resoluble y Swagger correcto. Antes de crear E2E, ejecutar e2e:inventory o exploración E2E de Tools/e2e-agent/ y registrar evidencia de cobertura, brechas y decisión. La API nueva toca seguridad, permisos, Radicación y Workflow: E2E es parte de terminado, no una corrección posterior. Si el entorno lo impide, documentar causa técnica, riesgo y cobertura alternativa; no declarar validación integral. Comandos mínimos, ajustando ruta real del solution: dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ContextoDocumental|FullyQualifiedName~PermisosVisorPdf|FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~VisualizacionDocumento|FullyQualifiedName~DeleteDocumento"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj Reportar comando, exit code, resultado y fallos preexistentes demostrados. DOCUMENTACIÓN TÉCNICA OBLIGATORIA Ruta canónica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Con ID Jira real, crear: 01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
10-SQL-Y-Rollback.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Para esta API end-to-end, 03-Cambios-Tecnicos.md y 07-Pruebas.md reemplazan respectivamente los nombres mínimos 02-Cambios-Tecnicos.md y 05-Pruebas.md ; no crear documentos duplicados sólo para satisfacer ambas numeraciones. Diagramas Mermaid válidos. Documentar contrato, fuentes por campo, resolvers, conflictos, tipo, permisos, seguridad sin contextToken , integración consumidora, SQL/rollback y evidencia. Documentar funciones, parámetros, retorno y errores; por función incluir ruta, repo, namespace, firma, validaciones, dependencias, observabilidad y pruebas. Como se actualizan capacidades existentes, ubicar documentación existente, actualizarla y solicitar ruta si no se encuentra. No crear una arquitectura paralela. Actualizar la exploración para cerrar contextToken : no se implementa en v1; cada consumidor revalida en servidor. No duplicar divergentemente el SQL de exploración. Si se publica como migración, declarar fuente canónica y evidencia de equivalencia. RESTRICCIONES CRÍTICAS Prohibido: contextToken en v1 o reutilizar el token temporal como tal; sesión legacy; cascada o precedencia entre fuentes; confiar en parámetros como autorización; hardcodear gabinete/campo/ruta/tarea; tabla dinámica desde texto libre; ocultar conflictos con primera/última fila; nuevas tablas de permisos o asignación masiva; override por fuera de pdf.view/pdf.zoom ; permisos PDF para mutar; CONSULTA aceptado por eliminación; seguridad sólo frontend; cambiar JSON global; excepciones/datos sensibles públicos; SQL concatenado, EF o acceso paralelo injustificado; mocks en producción, duplicación o refactor ajeno; romper módulos existentes; separar seguridad o E2E como corrección posterior. CRITERIOS DE ACEPTACIÓN Endpoint, DTO, servicio, resolvers, repositories, política, errores, DI y Swagger implementados. resolutionSource selecciona una sola fuente sin fallback. Radicación, Workflow, externos, tipo y conflictos cumplen las reglas. Contrato camelCase/envelope exacto probado. CONSULTA -> consulta centralizado y persistido idempotentemente. Defaults/perfil/allowlist fallan cerrados sin asignación masiva. Listado y visualización validan acceso y son sólo lectura. Todas las mutaciones relevantes exigen autorización backend independiente. Manipular parámetros no eleva privilegios. No existe contextToken en v1 ni tablas nuevas. Build, pruebas focales, integración, seguridad, regresión y E2E pasan o existe evidencia formal del impedimento sin declarar terminado. Documentación y diagramas completos; git diff --check limpio; sin secretos ni cambios ajenos. ENTREGABLE FINAL Entregar resumen funcional, archivos por repo, decisiones materializadas, contrato final, seguridad por borde, SQL/prechecks/rollback/idempotencia, pruebas con exit codes, documentación y riesgos pendientes reales. INSTRUCCIÓN FINAL Implementa integralmente el backend del contexto documental global y CONSULTA. Mantén el listado y permisos como capacidades especializadas; resuelve exclusivamente por resolutionSource ; aplica permisos fail-closed y allowlist máxima; revalida identidad, contexto, recurso y capacidad en cada borde sensible. Seguridad, permisos, SQL, regresión y E2E pertenecen a la misma definición de terminado y no pueden aplazarse como una corrección posterior.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-392-lista-contexto-global-radicado.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/566

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | modelos y catálogos internos aditivos disponibles |
| 2 | MiApp.DTOs | implementation | repo_build | none | contrato de contexto documental aditivo disponible |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | consultas parametrizadas con `QueryOptions` y sin escrituras |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | resolutores, autorización y reglas de negocio verificadas |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | endpoint, DI, errores y Swagger verificados |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | reconstrucción inmutable, pruebas de integración/E2E, documentación y revisión arquitectónica |

La secuencia es compatible y aditiva: no elimina contratos ni comportamientos
existentes. Los repos satélite se integran en el orden anterior y el PR del
coordinador se actualiza al final con el manifiesto inmutable que fija sus SHA.
La reconstrucción completa se ejecuta una sola vez en el PR de integración
final; cada satélite conserva como puerta previa su compilación y pruebas
focales.
