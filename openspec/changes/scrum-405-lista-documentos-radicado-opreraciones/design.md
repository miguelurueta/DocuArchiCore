## Context

- Jira issue key: SCRUM-405
- Jira summary: LISTA-DOCUMENTOS-RADICADO-OPRERACIONES
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-405

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT JIRA — Lista de documentos por radicado operacional ROL ESPERADO Actúa como arquitecto full stack senior y ejecutor multirrepositorio experto en Core, React/TypeScript, JWT, autorización por recurso, MySQL legacy, DapperCrudEngine , QueryOptions , Dynamic UI, DocumentalWorkbench , seguridad y E2E real. Implementa, prueba y documenta completamente. No entregues sólo análisis o pseudocódigo. Reemplaza SCRUM-XXX por el Jira definitivo. OBJETIVO Crear una API separada: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query Debe recuperar la experiencia observable pre-SCRUM-404 para WORKFLOW , PRODUCCION y DOCUARCHI , manteniendo el contrato Dynamic UI de React, pero sin confiar en gabinete, campo, módulo o permisos enviados por el navegador. Conservar intacta y fail-closed la API de consulta: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query
SourceModule efectivo = CONSULTA
DocumentRelationScope efectivo = documentsOnly No revertir SCRUM-404 ni agregar un flag para volver operacional la API CONSULTA. FUENTES DE VERDAD Leer completamente: Docs/Architecture/ListaDcoumentosRadicado/Exploracion/exploracion-contexto-documental-global-consulta.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-CONTEXTO-DOCUMENTAL-GLOBAL-CONSULTA.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-CORRECCION-CAMPO-RELACION-DOCUMENTAL-ENLASE.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FULLSTACK-LISTA-DOCUMENTOS-RADICADO-OPERACIONAL.md
Docs/ListaDocumentosRadicado/ContextoDocumental/Core/SCRUM-404-correccion-campo-radicado/ Revisar DocuArchi.Api , MiApp.DTOs , MiApp.Models , MiApp.Services , MiApp.Repository , tests y D:/imagenesda/React/DocuArchiCore.react . Caracterizar con git show / git diff , sin rollback ni copia ciega: Repo SCRUM-404 Padre histórico API 777de40 431d895 DTOs e45d6a9 0861803 Services 1d90668 301eba1 Repository 618f2bf 6b06d4a La versión anterior recibía NombreGabinete , CampoRadicado , SourceModule y scope; devolvía metadata de delete y acciones, pero el borrado real ya usaba el DELETE especializado. El frontend actual conserva ese contrato, exige metadata estricta y usa WORKFLOW en Gestión de Respuesta y Radicación. DECISIONES CERRADAS ListaDocumentosRadicados/query
  -> CONSULTA, listar/visualizar, sin mutaciones

ListaDocumentosRadicadosOperacional/query
  -> contexto autenticado/autorizado
  -> capacidades calculadas por fila
  -> acciones backend-driven La API nueva es una frontera/política nueva, no otro motor. Reutilizar o extraer: IListaDocumentosRadicadosRepository y consulta existente; validaciones comunes, DTOs de filas/tabla/paginación y mapeo Dynamic UI; resolvers canónicos de Radicación/Workflow; AuditModuleCatalog para normalización general; DeleteSourceModuleCatalog sólo para fuentes de delete; StorageDeleteRestrictionPipeline dentro del DELETE real; DocumentalWorkbench , mapper, visor, controller y guards frontend. Prohibido duplicar servicio completo, repository, SQL, BuildTable , DTOs, workbench o visor. Documentar matriz reutilizar / extraer / crear antes de crear clases. No autorizan por sí mismos SourceModule , gabinete, campo, scope, radicado, tipo, ruta o tarea. El backend resuelve/revalida contexto, pertenencia y permisos. CanDelete se calcula por fila con identidad autenticada, contexto canónico, pertenencia y permiso efectivo. La preevaluación nunca sustituye la revalidación del DELETE. ARQUITECTURA ListaDocumentosRadicadosOperacionalController
 -> IListaDocumentosRadicadosOperacionalService
    -> IOperationalDocumentContextResolver
       -> RADICACION | WORKFLOW | políticas probadas adicionales
    -> núcleo compartido ListaDocumentosRadicados
       -> repository existente
    -> IDocumentRowCapabilityEvaluator
    -> constructor Dynamic UI compartido Ruta canónica: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ Controller con [ApiController] , [Authorize] , AppResponses<T> , no SQL, no acceso directo a repositorios y delegar a service/use case. Si el pipeline de delete no permite evaluación pura, extraer preautorización sin efectos laterales o devolver CanDelete=false . El listado nunca elimina, audita borrado ni compensa. CONTRATO {
  "ViewMode": "flatDocuments",
  "Page": 1,
  "PageSize": 25,
  "SortDir": "ASC",
  "ColumnMode": 2,
  "SearchType": 1,
  "Search": "",
  "SortField": "ID",
  "StructuredFilters": [],
  "IncludeConfig": true,
  "EnablePagination": false,
  "EnableColumnFilters": false,
  "DocumentRelationScope": "documentsOnly",
  "NombreGabinete": "CORRESPO",
  "SourceModule": "WORKFLOW",
  "Radicado": "2600496700087",
  "CampoRadicado": "ENLASE",
  "TableId": "InboxListaDocumentosRadicado",
  "AplicaTrd": 0,
  "ResolutionSource": "WORKFLOW",
  "Tipo": null,
  "IdRutaWorkflow": 9,
  "IdTareaWorkflow": 933
} Reglas: SourceModule declara intención, no autoriza. ResolutionSource=RADICACION|WORKFLOW selecciona un resolver sin fallback ni inferencia. Campo efectivo ENLASE ; contrastar o ignorar el enviado. Contrastar gabinete recibido con el canónico; mismatch controlado. Ruta/tarea Workflow positivas y verificables. Si falta ruta, localizar fuente real o resolver por relación única/autorizada; nunca usar 0 , constante o tabla libre. No recibir usuario, alias, rol ni permiso. Admitir los tres scopes históricos sólo donde exista semántica probada. Si v1 sólo implementa documentsOnly , rechazar los demás explícitamente y no declarar paridad total. Respuesta compatible mínima: {
  "success": true,
  "message": "OK",
  "data": {
    "TableId": "InboxListaDocumentosRadicado",
    "Columns": [],
    "Rows": [{
      "RowId": "doc-9906",
      "Values": {
        "ID_ALMACEN": 9906,
        "NOMBRE_GABINETE": "CORRESPO",
        "SOURCE_MODULE": "WORKFLOW",
        "TIPODOCUMENTO": "Oficio"
      },
      "Meta": {
        "NodeType": "documento",
        "HasChildren": false,
        "CanDelete": true,
        "DocumentId": 9906,
        "IdAlmacen": 9906,
        "NombreGabinete": "CORRESPO",
        "SourceModule": "WORKFLOW"
      }
    }],
    "RowActions": [
      { "ActionId": "ver_documento" },
      { "ActionId": "agregar_item" },
      { "ActionId": "eliminar_item" }
    ],
    "Pagination": { "Page": 1, "PageSize": 25, "Total": 1 }
  },
  "meta": { "status": "success", "requestId": "<id>", "responseVersion": "1.0" },
  "errors": []
} El mapper acepta tabla directa o data.Config ; elegir un shape canónico y probarlo. agregar_item sólo se anuncia si existe flujo real. eliminar_item sólo cuando corresponda. Fila no autorizada usa CanDelete=false . Fila eliminable exige IdAlmacen>0 , gabinete canónico y fuente DOCUARCHI|WORKFLOW|PRODUCCION . SEGURIDAD Y DATOS Claims usuarioid , defaulalias y defaulaliaswf exclusivamente del JWT. Autorización por recurso, no sólo autenticación. Sin coincidencias: 404 ; sin acceso: 403 ; ambigüedad/mismatch: 409 . No ocultar conflictos con FirstOrDefault , LIMIT 1 , último registro o fallback de fuente. SQL parametrizado, SELECT explícito e identificadores dinámicos desde catálogo confiable. Usar DapperCrudEngine + QueryOptions ; no Entity Framework paralelo. Diferenciar vacío legítimo de error de infraestructura. Única eliminación: DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}
 ?nombreGabinete=<canónico>&sourceModule=<DOCUARCHI|WORKFLOW|PRODUCCION> Debe revalidar permisos/ownership, existencia/snapshot, eliminación previa, firma/versiones, expediente, Workflow, compartidos, Producción/radicado, consistencia, auditoría y compensación. No crear otro DELETE. ERRORES, DI Y SWAGGER Usar ErrorCatalog -> ErrorDescriptor -> ErrorResponseFactory -> Tests -> Sanitizacion . Errores con AppResponses<T> , Code funcional, UserMessage y requestId . No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage. Sanitizacion de SQL, rutas, secretos y stack trace. HTTP/códigos mínimos: 400 GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST
403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
404 GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND
409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
422 GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED
500 GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED DI modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration) Program.cs sólo conserva la llamada de alto nivel; no lista de registros directos. Swagger/OpenAPI debe documentar ruta, Bearer, request, response Dynamic UI, reglas condicionales, ejemplos implementados, HTTP/códigos, diferencia CONSULTA/operacional y revalidación de capacidades. FRONTEND No duplicar DocumentalWorkbench , controller, mapper, tabla, visor, guards o delete service. Crear factory o exports compartidos: listaDocumentosRadicadosConsultaDataSource
 -> /ListaDocumentosRadicados/query

listaDocumentosRadicadosOperacionalDataSource
 -> /ListaDocumentosRadicadosOperacional/query El modo lo declara la pantalla; no se elige sólo por SourceModule manipulable. Extender contexto operacional de forma focal: resolutionSource: "RADICACION" | "WORKFLOW";
tipo?: "entrante" | "saliente" | null;
idRutaWorkflow?: number | null;
idTareaWorkflow?: number | null; No exigirlo a consumidores CONSULTA. Revisar GestionRespuestaDocumentosWorkbenchSharedAdapter , RadicacionDocumentosPanel , CapDocument y ConsultaPreviaRadicadoDocumentosPanel . Gestión de Respuesta/Radicación usan operacional sólo con contexto completo; Consulta Previa conserva CONSULTA. Mantener visor, búsqueda, refresco, selección, promoción y DocumentalDeletePolicy=storage-engine-strict . OBSERVABILIDAD Logs estructurados: requestId , usuarioId , fase/stage , durationMs , errorCode , metaStatus , endpoint/modo, módulos, ruta/tarea, scope, filas, filas eliminables y HTTP. Mismatch como Warning sanitizado. No registrar tokens, passwords, connection strings, SQL sensible, contenido documental, JWT, Authorization ni rutas físicas. PRUEBAS OBLIGATORIAS Unitarias, contractuales e integración Caracterizar commits históricos y comparar columnas, filas, metadata, acciones, scopes, visor y DELETE. Probar: CONSULTA permanece fail-closed. Operacional exige JWT/contexto. Workflow autorizado devuelve contrato compatible. Manipulación no eleva privilegios. Mismatch y scopes inválidos. Vacío frente a fallo repository. Metadata estricta y capacidades por fila. Acciones sólo cuando corresponden. Listado sin efectos laterales. DELETE revalida tras listar. DI y Swagger. Conservar/ampliar pruebas frontend del datasource, mapper, dynamicUiActionGuard y eliminarDocumentoStorageEngine.service para endpoints separados, contexto, metadata incompleta, DELETE real y regresión CONSULTA. E2E REAL OBLIGATORIA No cuentan mocks Axios/HTTP/repository, base en memoria, servidor fixture, interceptación que sustituya backend, dry-run ni llamada directa al service. Certificar dos capas: API live: cliente -> login/JWT real -> API -> Services -> Repository -> MySQL real
UI live: Playwright -> React real -> API real -> MySQL real Inventariar primero: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-XXX lista documentos radicado operacional" --format json Crear/reutilizar escenario versionado Tools/e2e-agent/scenarios/scrum-xxx-lista-documentos-radicado-operacional.scenario.json y spec Playwright lista-documentos-radicado-operacional.spec.ts . Secretos sólo en configuración local/variables de entorno. Precondiciones: API/Swagger y frontend levantados; MySQL real; login /api/accout/ValidaUserAplicacion ; JWT data.token ; claims requeridos; usuario autorizado y usuario sin ownership; radicado/ruta/tarea/gabinete reales; documento de lectura y un documento desechable creado por la misma corrida para DELETE. E2E API, pasos obligatorios: Login real. Resolver contexto real. Consultar API CONSULTA y confirmar sin delete. Consultar API operacional y validar filas/Dynamic UI. Usuario autorizado: metadata estricta y CanDelete=true para fixture. Usuario no autorizado: sin capacidad; nunca 500 . Manipular uno por uno gabinete, radicado, ruta, tarea, campo y módulo; rechazo controlado sin fuga. DELETE real sólo del fixture creado por la corrida. Reconsultar y demostrar postcondición. Verificar auditoría mediante API o consulta read-only gobernada. DELETE sólo en local aislado o QA autorizado, nunca producción, y requiere escenario revisado, flow.allowDestructiveMethods=true , --allow-mutations y --allow-destructive . E2E UI Playwright: Abrir ruta real de Gestión de Respuesta/Radicación. Login/sesión real. Confirmar request al endpoint operacional, no CONSULTA. Render, búsqueda y visor reales. Usuario sin permiso no elimina. Usuario autorizado confirma y elimina fixture real. Verificar mensaje, refresco y ausencia tras recarga completa. Pantalla CONSULTA sigue sin mutaciones. Capturar screenshot, trace y tráfico sanitizado. Evidencia obligatoria: summary.json , report.html , request/response sanitizados, timestamps, durationMs, requestId, HTTP/códigos, IDs del fixture, reconciliación, screenshots, trace y SHA de todos los repos probados. Cleanup idempotente en finally para fixtures recuperables. Si falla, generar manifiesto de reconciliación. No restaurar archivos borrados mediante comandos improvisados. Gate: API live y UI live pasan; no unexpected_500 ; fixture eliminado fue creado por esa corrida; postcondición/auditoría demostradas; cleanup correcto; reportes sin secretos; SHA registrados. Si el ambiente lo impide, marcar bloqueado para certificación E2E ; no sustituir con mocks o pruebas parciales. Comandos mínimos: dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~ContextoDocumental|FullyQualifiedName~DeleteDocumento"
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-xxx-lista-documentos-radicado-operacional
npm.cmd --prefix Tools/e2e-agent run scenario:run -- --scenario scrum-xxx-lista-documentos-radicado-operacional --allow-mutations --allow-destructive
npm.cmd --prefix D:/imagenesda/React/DocuArchiCore.react run test:e2e -- lista-documentos-radicado-operacional.spec.ts --trace on Usar sintaxis real documentada por el runner y reportar comandos/exit codes. DOCUMENTACIÓN TÉCNICA Ruta enterprise: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Ruta concreta: Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-XXX-lista-documentos-radicado-operacional/ Crear 01-Resumen.md , 02-Cambios-Tecnicos.md , 02-Modelo-De-Requerimientos.md , 03-Cambios-Tecnicos.md , 04-Funciones.md , 05-Pruebas.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , 07-Pruebas.md , 08-Observabilidad.md , 09-Riesgos-Y-Compatibilidad.md y: Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los documentos 02/05 pueden ser índices hacia los canónicos 03/07 para no duplicar contenido. Documentar funciones, parámetros, retorno y errores; matriz de reutilización, contratos, seguridad, frontend, E2E, rollout/rollback y evidencia. Ubicar documentación existente y actualizarla. Si no se encuentra, solicitar ruta al usuario. No reescribir archivos históricos. RESTRICCIONES CRÍTICAS Prohibido: volver operacional CONSULTA; duplicar núcleo; copiar versión histórica; autorizar por frontend; CanDelete sintáctico; segundo DELETE; aceptar CONSULTA/RADICACION para delete; inventar contexto; SQL concatenado; cambiar JSON global; afirmar paridad sin E2E. CRITERIOS DE ACEPTACIÓN Aceptación: ruta operacional separada y CONSULTA intacta; reutilización demostrada; contexto/autorización backend; respuesta compatible React; capacidades por fila; datasource por intención; DELETE existente revalidado; consumidores clasificados; Swagger, errores, logs y documentación completos; build, unit/focal, contratos, integración, seguridad, regresión y E2E reales aprobados; git diff --check limpio. ENTREGABLE FINAL Reportar arquitectura, matriz de reutilización, archivos por repo, contrato, consumidores, seguridad por borde, pruebas con exit codes, documentación y riesgos. No declarar terminado si sólo existe la ruta, hay acciones estáticas, se confía en el cliente o falta certificación E2E.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-405-lista-documentos-radicado-opreraciones.

## Documentación Del Flujo Final

- Crear `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/03-Flujo-Tecnico-Detallado.md` como parte del mismo cambio.
- Construir el esquema después de contrastar la implementación final, usando cajas, flechas y decisiones para Cliente → Controller → Service → Repository → Respuesta.
- Cada bloque debe identificar clases, interfaces y métodos exactos; parámetros y retornos; validaciones; seguridad; reglas de negocio; filtros de persistencia y resultados.
- Representar caminos principales, bifurcaciones por contexto, permiso o condición, alternativas y errores con sus códigos HTTP realmente implementados.
- Añadir trazabilidad a repositorio y ruta relativa por cada participante. Los elementos no verificados deben declararse como pendientes y no representarse como comportamiento existente.
- Reconciliar el documento después de código, pruebas, DI y E2E para eliminar nombres provisionales y evitar divergencia entre documentación e implementación.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | Resolución canónica con autorización por propietario/asignación y consultas parametrizadas |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | Núcleo compartido y política operacional con regresión CONSULTA |
| 3 | DocuArchi.Api | implementation | architecture_guard | MiApp.Repository, MiApp.Services | Controller separado, DI modular y contrato HTTP |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository, MiApp.Services, DocuArchi.Api | API live, documentación y revisión arquitectónica |

Repositorios reutilizados sin cambio: `MiApp.DTOs` y `MiApp.Models`. `MiApp.Repository` se modifica porque la inspección del código comprobó que los resolvers existentes no aplicaban autorización por recurso; la API operacional no puede resolver esa brecha únicamente desde Services.

`DocuArchiCore.react` queda expresamente fuera del alcance por decisión del usuario. No se crearán ramas, commits, PRs, archivos ni cambios de configuración en ese repositorio. La documentación backend conservará únicamente el contrato necesario para una integración frontend posterior.
