# PROMPT JIRA — Lista de documentos por radicado operacional

## ROL ESPERADO

Actúa como arquitecto full stack senior y ejecutor multirrepositorio experto en ASP.NET Core, React/TypeScript, JWT, autorización por recurso, MySQL legacy, `DapperCrudEngine`, `QueryOptions`, Dynamic UI, `DocumentalWorkbench`, seguridad y E2E real.

Implementa, prueba y documenta completamente. No entregues sólo análisis o pseudocódigo. Reemplaza `SCRUM-XXX` por el Jira definitivo.

## OBJETIVO

Crear una API separada:

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query
```

Debe recuperar la experiencia observable pre-SCRUM-404 para `WORKFLOW`, `PRODUCCION` y `DOCUARCHI`, manteniendo el contrato Dynamic UI de React, pero sin confiar en gabinete, campo, módulo o permisos enviados por el navegador.

Conservar intacta y fail-closed la API de consulta:

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query
SourceModule efectivo = CONSULTA
DocumentRelationScope efectivo = documentsOnly
```

No revertir SCRUM-404 ni agregar un flag para volver operacional la API CONSULTA.

## FUENTES DE VERDAD

Leer completamente:

```text
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/exploracion-contexto-documental-global-consulta.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-CONTEXTO-DOCUMENTAL-GLOBAL-CONSULTA.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-CORRECCION-CAMPO-RELACION-DOCUMENTAL-ENLASE.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FULLSTACK-LISTA-DOCUMENTOS-RADICADO-OPERACIONAL.md
Docs/ListaDocumentosRadicado/ContextoDocumental/Core/SCRUM-404-correccion-campo-radicado/
```

Revisar `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services`, `MiApp.Repository`, tests y `D:/imagenesda/React/DocuArchiCore.react`.

Caracterizar con `git show`/`git diff`, sin rollback ni copia ciega:

| Repo | SCRUM-404 | Padre histórico |
|---|---|---|
| API | `777de40` | `431d895` |
| DTOs | `e45d6a9` | `0861803` |
| Services | `1d90668` | `301eba1` |
| Repository | `618f2bf` | `6b06d4a` |

La versión anterior recibía `NombreGabinete`, `CampoRadicado`, `SourceModule` y scope; devolvía metadata de delete y acciones, pero el borrado real ya usaba el `DELETE` especializado. El frontend actual conserva ese contrato, exige metadata estricta y usa `WORKFLOW` en Gestión de Respuesta y Radicación.

## DECISIONES CERRADAS

```text
ListaDocumentosRadicados/query
  -> CONSULTA, listar/visualizar, sin mutaciones

ListaDocumentosRadicadosOperacional/query
  -> contexto autenticado/autorizado
  -> capacidades calculadas por fila
  -> acciones backend-driven
```

La API nueva es una frontera/política nueva, no otro motor. Reutilizar o extraer:

- `IListaDocumentosRadicadosRepository` y consulta existente;
- validaciones comunes, DTOs de filas/tabla/paginación y mapeo Dynamic UI;
- resolvers canónicos de Radicación/Workflow;
- `AuditModuleCatalog` para normalización general;
- `DeleteSourceModuleCatalog` sólo para fuentes de delete;
- `StorageDeleteRestrictionPipeline` dentro del DELETE real;
- `DocumentalWorkbench`, mapper, visor, controller y guards frontend.

Prohibido duplicar servicio completo, repository, SQL, `BuildTable`, DTOs, workbench o visor. Documentar matriz `reutilizar / extraer / crear` antes de crear clases.

No autorizan por sí mismos `SourceModule`, gabinete, campo, scope, radicado, tipo, ruta o tarea. El backend resuelve/revalida contexto, pertenencia y permisos.

`CanDelete` se calcula por fila con identidad autenticada, contexto canónico, pertenencia y permiso efectivo. La preevaluación nunca sustituye la revalidación del DELETE.

## ARQUITECTURA

```text
ListaDocumentosRadicadosOperacionalController
 -> IListaDocumentosRadicadosOperacionalService
    -> IOperationalDocumentContextResolver
       -> RADICACION | WORKFLOW | políticas probadas adicionales
    -> núcleo compartido ListaDocumentosRadicados
       -> repository existente
    -> IDocumentRowCapabilityEvaluator
    -> constructor Dynamic UI compartido
```

Ruta canónica:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
```

Controller con `[ApiController]`, `[Authorize]`, `AppResponses<T>`, no SQL, no acceso directo a repositorios y delegar a service/use case.

Si el pipeline de delete no permite evaluación pura, extraer preautorización sin efectos laterales o devolver `CanDelete=false`. El listado nunca elimina, audita borrado ni compensa.

## CONTRATO

```json
{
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
}
```

Reglas:

- `SourceModule` declara intención, no autoriza.
- `ResolutionSource=RADICACION|WORKFLOW` selecciona un resolver sin fallback ni inferencia.
- Campo efectivo `ENLASE`; contrastar o ignorar el enviado.
- Contrastar gabinete recibido con el canónico; mismatch controlado.
- Ruta/tarea Workflow positivas y verificables.
- Si falta ruta, localizar fuente real o resolver por relación única/autorizada; nunca usar `0`, constante o tabla libre.
- No recibir usuario, alias, rol ni permiso.
- Admitir los tres scopes históricos sólo donde exista semántica probada. Si v1 sólo implementa `documentsOnly`, rechazar los demás explícitamente y no declarar paridad total.

Respuesta compatible mínima:

```json
{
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
}
```

El mapper acepta tabla directa o `data.Config`; elegir un shape canónico y probarlo. `agregar_item` sólo se anuncia si existe flujo real. `eliminar_item` sólo cuando corresponda. Fila no autorizada usa `CanDelete=false`. Fila eliminable exige `IdAlmacen>0`, gabinete canónico y fuente `DOCUARCHI|WORKFLOW|PRODUCCION`.

## SEGURIDAD Y DATOS

- Claims `usuarioid`, `defaulalias` y `defaulaliaswf` exclusivamente del JWT.
- Autorización por recurso, no sólo autenticación.
- Sin coincidencias: `404`; sin acceso: `403`; ambigüedad/mismatch: `409`.
- No ocultar conflictos con `FirstOrDefault`, `LIMIT 1`, último registro o fallback de fuente.
- SQL parametrizado, `SELECT` explícito e identificadores dinámicos desde catálogo confiable.
- Usar `DapperCrudEngine + QueryOptions`; no Entity Framework paralelo.
- Diferenciar vacío legítimo de error de infraestructura.

Única eliminación:

```http
DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}
 ?nombreGabinete=<canónico>&sourceModule=<DOCUARCHI|WORKFLOW|PRODUCCION>
```

Debe revalidar permisos/ownership, existencia/snapshot, eliminación previa, firma/versiones, expediente, Workflow, compartidos, Producción/radicado, consistencia, auditoría y compensación. No crear otro DELETE.

## ERRORES, DI Y SWAGGER

Usar `ErrorCatalog -> ErrorDescriptor -> ErrorResponseFactory -> Tests -> Sanitizacion`.

Errores con `AppResponses<T>`, `Code` funcional, `UserMessage` y `requestId`. No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage. Sanitizacion de SQL, rutas, secretos y stack trace.

HTTP/códigos mínimos:

```text
400 GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST
403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
404 GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND
409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
422 GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED
500 GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED
```

DI modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
```

`Program.cs` sólo conserva la llamada de alto nivel; no lista de registros directos.

Swagger/OpenAPI debe documentar ruta, Bearer, request, response Dynamic UI, reglas condicionales, ejemplos implementados, HTTP/códigos, diferencia CONSULTA/operacional y revalidación de capacidades.

## FRONTEND

No duplicar `DocumentalWorkbench`, controller, mapper, tabla, visor, guards o delete service. Crear factory o exports compartidos:

```text
listaDocumentosRadicadosConsultaDataSource
 -> /ListaDocumentosRadicados/query

listaDocumentosRadicadosOperacionalDataSource
 -> /ListaDocumentosRadicadosOperacional/query
```

El modo lo declara la pantalla; no se elige sólo por `SourceModule` manipulable.

Extender contexto operacional de forma focal:

```ts
resolutionSource: "RADICACION" | "WORKFLOW";
tipo?: "entrante" | "saliente" | null;
idRutaWorkflow?: number | null;
idTareaWorkflow?: number | null;
```

No exigirlo a consumidores CONSULTA. Revisar `GestionRespuestaDocumentosWorkbenchSharedAdapter`, `RadicacionDocumentosPanel`, `CapDocument` y `ConsultaPreviaRadicadoDocumentosPanel`. Gestión de Respuesta/Radicación usan operacional sólo con contexto completo; Consulta Previa conserva CONSULTA. Mantener visor, búsqueda, refresco, selección, promoción y `DocumentalDeletePolicy=storage-engine-strict`.

## OBSERVABILIDAD

Logs estructurados: `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`, endpoint/modo, módulos, ruta/tarea, scope, filas, filas eliminables y HTTP. Mismatch como Warning sanitizado.

No registrar tokens, passwords, connection strings, SQL sensible, contenido documental, JWT, Authorization ni rutas físicas.

## PRUEBAS OBLIGATORIAS

### Unitarias, contractuales e integración

Caracterizar commits históricos y comparar columnas, filas, metadata, acciones, scopes, visor y DELETE. Probar:

1. CONSULTA permanece fail-closed.
2. Operacional exige JWT/contexto.
3. Workflow autorizado devuelve contrato compatible.
4. Manipulación no eleva privilegios.
5. Mismatch y scopes inválidos.
6. Vacío frente a fallo repository.
7. Metadata estricta y capacidades por fila.
8. Acciones sólo cuando corresponden.
9. Listado sin efectos laterales.
10. DELETE revalida tras listar.
11. DI y Swagger.

Conservar/ampliar pruebas frontend del datasource, mapper, `dynamicUiActionGuard` y `eliminarDocumentoStorageEngine.service` para endpoints separados, contexto, metadata incompleta, DELETE real y regresión CONSULTA.

### E2E REAL OBLIGATORIA

No cuentan mocks Axios/HTTP/repository, base en memoria, servidor fixture, interceptación que sustituya backend, dry-run ni llamada directa al service.

Certificar dos capas:

```text
API live: cliente -> login/JWT real -> API -> Services -> Repository -> MySQL real
UI live: Playwright -> React real -> API real -> MySQL real
```

Inventariar primero:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-XXX lista documentos radicado operacional" --format json
```

Crear/reutilizar escenario versionado `Tools/e2e-agent/scenarios/scrum-xxx-lista-documentos-radicado-operacional.scenario.json` y spec Playwright `lista-documentos-radicado-operacional.spec.ts`. Secretos sólo en configuración local/variables de entorno.

Precondiciones: API/Swagger y frontend levantados; MySQL real; login `/api/accout/ValidaUserAplicacion`; JWT `data.token`; claims requeridos; usuario autorizado y usuario sin ownership; radicado/ruta/tarea/gabinete reales; documento de lectura y un documento desechable creado por la misma corrida para DELETE.

E2E API, pasos obligatorios:

1. Login real.
2. Resolver contexto real.
3. Consultar API CONSULTA y confirmar sin delete.
4. Consultar API operacional y validar filas/Dynamic UI.
5. Usuario autorizado: metadata estricta y `CanDelete=true` para fixture.
6. Usuario no autorizado: sin capacidad; nunca `500`.
7. Manipular uno por uno gabinete, radicado, ruta, tarea, campo y módulo; rechazo controlado sin fuga.
8. DELETE real sólo del fixture creado por la corrida.
9. Reconsultar y demostrar postcondición.
10. Verificar auditoría mediante API o consulta read-only gobernada.

DELETE sólo en local aislado o QA autorizado, nunca producción, y requiere escenario revisado, `flow.allowDestructiveMethods=true`, `--allow-mutations` y `--allow-destructive`.

E2E UI Playwright:

1. Abrir ruta real de Gestión de Respuesta/Radicación.
2. Login/sesión real.
3. Confirmar request al endpoint operacional, no CONSULTA.
4. Render, búsqueda y visor reales.
5. Usuario sin permiso no elimina.
6. Usuario autorizado confirma y elimina fixture real.
7. Verificar mensaje, refresco y ausencia tras recarga completa.
8. Pantalla CONSULTA sigue sin mutaciones.
9. Capturar screenshot, trace y tráfico sanitizado.

Evidencia obligatoria: `summary.json`, `report.html`, request/response sanitizados, timestamps, durationMs, requestId, HTTP/códigos, IDs del fixture, reconciliación, screenshots, trace y SHA de todos los repos probados.

Cleanup idempotente en `finally` para fixtures recuperables. Si falla, generar manifiesto de reconciliación. No restaurar archivos borrados mediante comandos improvisados.

Gate: API live y UI live pasan; no `unexpected_500`; fixture eliminado fue creado por esa corrida; postcondición/auditoría demostradas; cleanup correcto; reportes sin secretos; SHA registrados. Si el ambiente lo impide, marcar **bloqueado para certificación E2E**; no sustituir con mocks o pruebas parciales.

Comandos mínimos:

```powershell
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~ContextoDocumental|FullyQualifiedName~DeleteDocumento"
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-xxx-lista-documentos-radicado-operacional
npm.cmd --prefix Tools/e2e-agent run scenario:run -- --scenario scrum-xxx-lista-documentos-radicado-operacional --allow-mutations --allow-destructive
npm.cmd --prefix D:/imagenesda/React/DocuArchiCore.react run test:e2e -- lista-documentos-radicado-operacional.spec.ts --trace on
```

Usar sintaxis real documentada por el runner y reportar comandos/exit codes.

## DOCUMENTACIÓN TÉCNICA

Ruta enterprise:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Ruta concreta:

```text
Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-XXX-lista-documentos-radicado-operacional/
```

Crear `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y:

```text
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Los documentos 02/05 pueden ser índices hacia los canónicos 03/07 para no duplicar contenido. Documentar funciones, parámetros, retorno y errores; matriz de reutilización, contratos, seguridad, frontend, E2E, rollout/rollback y evidencia.

Ubicar documentación existente y actualizarla. Si no se encuentra, solicitar ruta al usuario. No reescribir archivos históricos.

## RESTRICCIONES CRÍTICAS

Prohibido: volver operacional CONSULTA; duplicar núcleo; copiar versión histórica; autorizar por frontend; `CanDelete` sintáctico; segundo DELETE; aceptar `CONSULTA/RADICACION` para delete; inventar contexto; SQL concatenado; cambiar JSON global; afirmar paridad sin E2E.

## CRITERIOS DE ACEPTACIÓN

Aceptación:

- ruta operacional separada y CONSULTA intacta;
- reutilización demostrada;
- contexto/autorización backend;
- respuesta compatible React;
- capacidades por fila;
- datasource por intención;
- DELETE existente revalidado;
- consumidores clasificados;
- Swagger, errores, logs y documentación completos;
- build, unit/focal, contratos, integración, seguridad, regresión y E2E reales aprobados;
- `git diff --check` limpio.

## ENTREGABLE FINAL

Reportar arquitectura, matriz de reutilización, archivos por repo, contrato, consumidores, seguridad por borde, pruebas con exit codes, documentación y riesgos. No declarar terminado si sólo existe la ruta, hay acciones estáticas, se confía en el cliente o falta certificación E2E.
