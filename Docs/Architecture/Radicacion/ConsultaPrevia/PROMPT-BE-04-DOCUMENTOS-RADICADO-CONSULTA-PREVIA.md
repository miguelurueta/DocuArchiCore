# PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado
# BE-04 - Documentos del radicado para visor documental

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa el endpoint de documentos asociados a un radicado consultado desde Consulta Previa, respetando Controller -> Service -> Repository, `AppResponses<T>`, `DapperCrudEngine`, `QueryOptions`, seguridad por claims, errores sanitizados, Swagger/OpenAPI, pruebas unit/focal, E2E real y documentacion enterprise. Reutiliza servicios/repositorios documentales existentes cuando sea posible; no crees visor, descarga binaria nueva ni ruta paralela de almacenamiento.

## CONTEXTO ARQUITECTONICO

Este prompt complementa:

```text
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\PROMPT-FRONTEND\PROMPT-FE-05-DETALLE-DOCUMENTOS-VISOR.md
```

Este prompt migra la accion legacy de fila `v_d_r_012`, que en la grilla abria documentos del radicado seleccionado.

Evidencia legacy:

```text
tip_event="v_d_r_012"
title="Ver documentos"
folder-open
GridView_val_radicacion
Hidden
FindControl
UpdatePanel
```

Frontend moderno esperado:

```text
AppTreeTable
AppDocumentViewerOrchestrator
AppVisorEmbedPdf
```

No migrar `GridView`, HTML, ids DOM, `Hidden`, `UpdatePanel`, `FindControl`, `__doPostBack`, funciones JavaScript legacy, rutas fisicas ni logica de visor como contrato backend.

## OBJETIVO

Crear API para devolver la lista/arbol de documentos asociados al radicado seleccionado desde la tabla dinamica de consulta previa.

Endpoint objetivo:

```text
GET /api/radicacion/consulta-previa/{radicado}/documentos?idPlantilla={idPlantilla}&tipo=entrante|saliente
```

El endpoint solo entrega metadata documental para que el frontend use el arbol y orquestador de visor existentes. No descarga archivos, no retorna binarios, no crea visor nuevo y no ejecuta mutaciones.

## RUTAS CANONICAS ESPERADAS

Implementar exclusivamente en estas rutas fisicas canonicas por repo. Si alguna ruta real difiere, documentar la decision en `00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md` antes de continuar.

Patron canonico enterprise obligatorio para componentes nuevos:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

Controller:

```text
DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
```

DTOs:

```text
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
```

Services:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Documentos/IConsultaPreviaRadicadoDocumentoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Documentos/ConsultaPreviaRadicadoDocumentoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs
```

Repositories:

```text
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs
```

Models:

```text
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
```

DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
```

Tests backend:

```text
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoControllerTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoDocumentoServiceTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs
```

E2E real:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoDocumentos.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-documentos/
```

## REGLA ANTI-DEUDA SERVICES

Prohibido crear archivos `.cs` directamente en:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/
```

Usar:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Documentos/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/
```

La raiz solo puede contener subcarpetas. `Core/` contiene la fachada/orquestador; `Documentos/` contiene la logica de este prompt. `Errors/` contiene catalogo, descriptor y factory de errores.

## INVENTARIO EXPLICITO DE CLASES Y FUNCIONES

### Controller

Ruta:

```text
DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
```

Accion publica esperada:

```csharp
Task<ActionResult<AppResponses<ConsultaPreviaRadicadoDocumentosDto>>> GetDocumentosAsync(
    string radicado,
    int idPlantilla,
    string tipo,
    CancellationToken cancellationToken)
```

Responsabilidad:

- usar `[ApiController]`;
- usar `[Authorize]`;
- validar route/query no vacios;
- validar claim `defaulalias`;
- validar claim `usuarioid`;
- resolver `requestId` desde `HttpContext.TraceIdentifier`;
- delegar a `IConsultaPreviaRadicadoService` o `IConsultaPreviaRadicadoDocumentoService`;
- prohibido SQL/acceso directo a repositorios; debe delegar a service/use case;
- no contener SQL;
- no acceder directo a repositories;
- no construir errores manuales fuera de `ConsultaPreviaRadicadoErrorResponseFactory`;
- exponer Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

### DTOs

Ruta:

```text
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
```

DTOs publicos obligatorios:

```text
ConsultaPreviaRadicadoDocumentosDto
ConsultaPreviaRadicadoDocumentoDto
ConsultaPreviaRadicadoDocumentoViewerDto
```

Contrato:

```ts
type ConsultaPreviaRadicadoDocumentosDto = {
  radicado: string;
  idPlantilla: number;
  tipo: 'entrante' | 'saliente';
  total: number;
  documentos: ConsultaPreviaRadicadoDocumentoDto[];
  requestId: string;
};

type ConsultaPreviaRadicadoDocumentoDto = {
  idDocumento: number | string;
  idImagen?: number | null;
  parentId?: number | string | null;
  nombreArchivo: string;
  extension?: string | null;
  tipoDocumento?: string | null;
  fechaDocumento?: string | null;
  gabinete?: string | null;
  esCarpeta: boolean;
  puedeVer: boolean;
  viewer: ConsultaPreviaRadicadoDocumentoViewerDto;
};

type ConsultaPreviaRadicadoDocumentoViewerDto = {
  tipo: 'pdf' | 'image' | 'download' | 'unknown';
  actionId: 'ver_documento';
  payloadFields: Record<string, string>;
};
```

La respuesta debe estar envuelta en:

```text
AppResponses<ConsultaPreviaRadicadoDocumentosDto>
```

Reglas:

- `documentos` debe retornar array vacio, no `null`.
- `total` debe coincidir con la cantidad real de documentos retornados si no hay paginacion.
- No incluir contenido binario ni base64.
- No incluir rutas fisicas, UNC paths, rutas temporales, connection strings, buckets internos ni nombres de servidor.
- No inferir `nombreArchivo` desde una ruta fisica si existe metadata explicita.
- No devolver ids DOM, nombres de controles WebForms ni HTML.
- `viewer.payloadFields` debe declarar solo identificadores necesarios para el visor/orquestador existente, por ejemplo `idDocumento`, `idImagen`, `gabinete`, `radicado`, sin exponer rutas fisicas.

### Models internos

Ruta:

```text
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
```

Modelos esperados:

```text
ConsultaPreviaRadicadoDocumentosQuery
ConsultaPreviaRadicadoDocumentoModel
ConsultaPreviaRadicadoDocumentosResult
```

### Service

Rutas:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Documentos/IConsultaPreviaRadicadoDocumentoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Documentos/ConsultaPreviaRadicadoDocumentoService.cs
```

Firma publica esperada en fachada y servicio especifico:

```csharp
Task<AppResponses<ConsultaPreviaRadicadoDocumentosDto>> GetDocumentosAsync(
    string radicado,
    int idPlantilla,
    string tipo,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken)
```

Funciones privadas o internas esperadas:

```text
ValidateDocumentosRequest
NormalizeRadicado
NormalizeTipo
BuildDocumentosQuery
ResolveDocumentSource
MapDocumentosToDto
BuildViewerMetadata
BuildEmptyResult
BuildNotFound
```

Responsabilidad:

- validar `radicado`, `idPlantilla`, `tipo`, `defaultDbAlias`, `usuarioId` y `requestId`;
- verificar que el radicado existe o que hay fuente documental asociada;
- reutilizar servicios/repositorios documentales modernos existentes cuando aplique;
- consultar repository con modelo interno seguro si hace falta consulta nueva;
- construir `AppResponses<ConsultaPreviaRadicadoDocumentosDto>`;
- retornar `success=true` y `documentos=[]` si el radicado existe pero no tiene documentos;
- usar `ConsultaPreviaRadicadoErrorResponseFactory` para errores.

### Repository

Rutas:

```text
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs
```

Firma publica esperada:

```csharp
Task<ConsultaPreviaRadicadoDocumentosResult> GetDocumentosRadicadoAsync(
    ConsultaPreviaRadicadoDocumentosQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken)
```

Responsabilidad:

- reutilizar repository/servicio documental existente si aplica;
- usar `DapperCrudEngine + QueryOptions` si requiere consulta nueva;
- parametrizar `radicado`, `idPlantilla` e ids necesarios;
- no aceptar nombre de tabla, columna, alias SQL, `where`, `order by`, ruta ni SQL desde request;
- no concatenar SQL ni rutas;
- validar fuente documental permitida contra metadata interna;
- no exponer rutas fisicas ni ubicaciones internas de almacenamiento;
- no retornar datos sensibles del gabinete;
- no construir `AppResponses<T>` si el patron local permite retornar modelos internos.

### Errores

Rutas:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs
```

Funciones esperadas:

```text
ConsultaPreviaRadicadoErrorCatalog.Get
ConsultaPreviaRadicadoErrorCatalog.All
ConsultaPreviaRadicadoErrorResponseFactory.Validation
ConsultaPreviaRadicadoErrorResponseFactory.NotFound
ConsultaPreviaRadicadoErrorResponseFactory.Forbidden
ConsultaPreviaRadicadoErrorResponseFactory.Repository
ConsultaPreviaRadicadoErrorResponseFactory.Unexpected
ConsultaPreviaRadicadoErrorResponseFactory.FromDescriptor
```

Codigos funcionales minimos:

```text
CONSULTA_PREVIA_DOCUMENTOS_RADICADO_INVALIDO
CONSULTA_PREVIA_DOCUMENTOS_ID_PLANTILLA_INVALIDO
CONSULTA_PREVIA_DOCUMENTOS_TIPO_INVALIDO
CONSULTA_PREVIA_DOCUMENTOS_CLAIM_REQUIRED
CONSULTA_PREVIA_DOCUMENTOS_NOT_FOUND
CONSULTA_PREVIA_DOCUMENTOS_FORBIDDEN
CONSULTA_PREVIA_DOCUMENTOS_REPOSITORY_ERROR
CONSULTA_PREVIA_DOCUMENTOS_UNEXPECTED
```

Errores publicos deben incluir `requestId`, `Code`, `UserMessage` y `metaStatus`. No exponer excepciones internas, SQL, nombres de tabla sensibles, rutas fisicas, connection strings, payloads internos ni rutas de almacenamiento.

### DI

Ruta:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Registros minimos:

```text
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddConsultaPreviaRadicado(builder.Configuration)
IConsultaPreviaRadicadoService -> ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoDocumentoService -> ConsultaPreviaRadicadoDocumentoService
IConsultaPreviaRadicadoRepository -> ConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoErrorResponseFactory si aplica segun patron local
```

`Program.cs` solo puede contener la llamada de alto nivel al extension method: `builder.Services.AddConsultaPreviaRadicado(builder.Configuration)`. No registrar repositories, services, factories ni options sueltos directamente en `Program.cs`.

## DOCUMENTACION TECNICA

Crear o modificar la documentacion tecnica del ticket en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/ConsultaPrevia/Core/<SCRUM>-documentos-radicado-consulta-previa/
```

Antes de crear o modificar documentacion, el agente debe ubicar documentacion existente, actualizar documentacion existente cuando aplique y solicitar ruta al usuario si no encuentra una fuente tecnica vigente del modulo.

Archivos minimos obligatorios:

```text
00-Contexto-Del-Ticket/01-Jira.md
00-Contexto-Del-Ticket/02-Alcance.md
00-Contexto-Del-Ticket/03-Componentes-Existentes.md
00-Contexto-Del-Ticket/04-Reglas-Criticas.md
00-Contexto-Del-Ticket/05-Criterios-De-Aceptacion.md
00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
05-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

`03-Funciones.md` debe documentar funciones, parametros, retorno, errores funcionales, errores tecnicos, tablas/columnas relevantes, dependencias documentales reutilizadas y pruebas que cubren cada funcion.

## CONTRATO DEL CONTROLLER

El controller debe:

- usar `[ApiController]`;
- usar `[Authorize]`;
- retornar `ActionResult<AppResponses<ConsultaPreviaRadicadoDocumentosDto>>`;
- validar `radicado`;
- validar `idPlantilla > 0`;
- validar `tipo` en `entrante|saliente`;
- validar claim `defaulalias`;
- validar claim `usuarioid` para observabilidad;
- resolver `requestId`;
- delegar toda la logica al service/use case;
- prohibido SQL/acceso directo a repositorios; debe delegar a service/use case;
- no contener SQL;
- no acceder directo a repositories;
- exponer Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

Codigos HTTP esperados:

- `200 OK`: documentos consultados, incluso si `documentos=[]`.
- `400 BadRequest`: request invalido.
- `401 Unauthorized`: token ausente o invalido.
- `403 Forbidden`: usuario sin permisos documentales si aplica.
- `404 NotFound`: radicado no existe para plantilla/tipo.
- `500 InternalServerError`: error tecnico sanitizado.

## REGLAS FUNCIONALES

- Validar `radicado` no vacio y con formato permitido.
- Validar `idPlantilla > 0`.
- Validar `tipo` solo `entrante` o `saliente`.
- Buscar el radicado o resolver fuente documental autorizada para la plantilla/tipo indicada.
- Si el radicado no existe, retornar error funcional `CONSULTA_PREVIA_DOCUMENTOS_NOT_FOUND`.
- Si el radicado existe pero no tiene documentos, retornar `success=true`, `total=0` y `documentos=[]`.
- No incluir documentos en BE-03; este endpoint es la fuente documental del visor.
- No ejecutar acciones de copiar/anexar/relacionar en este endpoint.
- No descargar archivo ni retornar streams/binarios/base64.
- No crear visor ni logica UI.
- No exponer rutas fisicas de almacenamiento.
- No duplicar StorageEngine ni rutas de descarga existentes.
- El contenido binario debe seguir el contrato canonico existente del visor/orquestador documental.

## COMPATIBILIDAD DOCUMENTAL

El contrato debe ser consumible por:

```text
AppTreeTable
AppDocumentViewerOrchestrator
AppVisorEmbedPdf
```

Reglas:

- `documentos[]` debe permitir arbol mediante `idDocumento` y `parentId`.
- `esCarpeta=true` identifica nodos agrupadores sin descarga directa.
- `puedeVer=false` debe impedir que frontend intente abrir visor.
- `viewer.tipo` debe determinar si el orquestador abre PDF, imagen, descarga o estado desconocido.
- `viewer.payloadFields` debe contener los ids necesarios para invocar el endpoint de visualizacion existente, sin rutas fisicas.
- Si no se encuentra un endpoint canonico de visor/descarga en el repo, documentar la decision y no crear uno nuevo sin prompt separado.

## OBSERVABILIDAD Y SANITIZACION

Agregar logs estructurados con:

```text
requestId
usuarioId
defaultDbAlias
radicadoHash
idPlantilla
tipo
fase/stage
durationMs
errorCode
metaStatus
documentosCount
viewerTypes
```

Prohibido registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
rutas fisicas
rutas UNC
paths temporales
valores completos de identificacion personal
```

Los logs deben diagnosticar validacion, normalizacion, resolucion de fuente documental, mapping y errores sin filtrar datos sensibles.

## PRUEBAS OBLIGATORIAS

Cubrir con pruebas build, unit y focal:

- documentos exitosos;
- lista vacia sin error cuando radicado existe;
- radicado invalido;
- `idPlantilla` invalido;
- `tipo` invalido;
- radicado inexistente retorna `404` o error catalogado `CONSULTA_PREVIA_DOCUMENTOS_NOT_FOUND`;
- usuario sin permisos documentales retorna `403` o error catalogado si aplica;
- contrato compatible con arbol documental;
- `documentos=[]` nunca `null`;
- `total` consistente;
- no expone rutas fisicas, rutas UNC, paths temporales ni connection strings;
- no devuelve binarios/base64;
- no crea visor nuevo;
- no ejecuta mutaciones;
- errores sanitizados;
- catalogo de errores con codigos unicos;
- ErrorResponseFactory incluye `requestId`, `Code`, `UserMessage` y `metaStatus`;
- repository usa `QueryOptions` y parametros si hay consulta nueva;
- repository no acepta tabla, columna, alias, ruta ni SQL desde request;
- controller sin repository directo;
- controller exige `[Authorize]`;
- contrato `AppResponses<ConsultaPreviaRadicadoDocumentosDto>`;
- Swagger/OpenAPI;
- DI modular.

Comandos minimos a ejecutar y reportar en `05-Pruebas.md`:

```text
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicadoDocumento"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
```

## PRUEBA E2E REAL OBLIGATORIA

Debe quedar prueba E2E real en:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoDocumentos.live.e2e.test.js
```

La prueba debe ejecutarse contra API real con JWT real o fixture de autenticacion real del agente E2E. No basta mockear controller/service.

Escenarios E2E obligatorios:

- `200 OK` con `success=true` para radicado real valido;
- response contiene `data.radicado`, `data.idPlantilla`, `data.tipo`, `data.total`, `data.documentos[]`, `data.requestId`;
- si hay documentos, cada documento contiene `idDocumento`, `nombreArchivo`, `esCarpeta`, `puedeVer` y `viewer`;
- si no hay documentos, response contiene `documentos=[]` y `total=0` sin error;
- radicado inexistente retorna `404` o error catalogado y sanitizado;
- `idPlantilla` invalido retorna `400`;
- `tipo` invalido retorna `400`;
- si falta token, retorna `401`;
- si falta `defaulalias`, retorna error catalogado y sanitizado;
- si usuario no tiene permiso documental, retorna `403` o error catalogado si aplica;
- no aparece `GridView`, `UpdatePanel`, `Hidden`, `FindControl`, `__doPostBack` ni HTML WebForms en payload;
- no aparece SQL, tabla fisica, ruta fisica, ruta UNC, path temporal, base64 ni connection string en payload o errores.

Evidencia obligatoria:

```text
Tools/e2e-agent/reports/consulta-previa-radicado-documentos/evidence-<timestamp>.json
```

La evidencia debe incluir:

```text
endpoint
baseUrl
radicado
idPlantilla
tipo
statusCode
success
documentosCount
viewerTypes
requestId
resultadoValidacionesNegativas
```

Si no existe ambiente para E2E real, no marcar el ticket como cerrado. Debe quedar en `05-Pruebas.md` razon tecnica concreta, comandos intentados, evidencia del fallo de ambiente, riesgo residual y plan de reejecucion.

## CRITERIOS DE ACEPTACION

- Existe endpoint `GET /api/radicacion/consulta-previa/{radicado}/documentos`.
- Retorna `AppResponses<ConsultaPreviaRadicadoDocumentosDto>`.
- Usa `[ApiController]`, `[Authorize]`, claims `defaulalias` y `usuarioid`.
- Es consumible por `AppTreeTable` y `AppDocumentViewerOrchestrator`.
- Reutiliza contratos/servicios documentales cuando existan.
- No crea visor nuevo ni endpoint binario duplicado.
- No expone ids DOM, estilos WebForms ni nombres de grilla.
- No expone rutas fisicas ni detalles internos de almacenamiento.
- No mezcla acciones de mutacion.
- Repository usa acceso parametrizado con `DapperCrudEngine + QueryOptions` cuando haya consulta nueva.
- Retorna errores con `requestId`, `Code`, `UserMessage` y `metaStatus`.
- Documentacion tecnica queda creada o modificada con contratos, funciones, pruebas, observabilidad y diagramas.
- `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` quedan completos para consumo frontend.

## RESTRICCIONES CRITICAS

- No devolver HTML.
- No devolver tabla WebForms.
- No aceptar SQL dinamico.
- No concatenar SQL.
- No aceptar tabla, columna, alias, `where`, `order by`, ruta ni SQL desde frontend.
- No omitir `AppResponses<T>`.
- No omitir `[Authorize]`.
- No omitir Swagger/OpenAPI.
- No omitir `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` ni Sanitizacion.
- No omitir `requestId`, `Code`, `UserMessage` ni `metaStatus` en errores.
- No omitir documentacion tecnica ni diagramas cuando se cree o modifique API.
- No registrar tokens, passwords, connection strings, contenido documental, SQL sensible ni rutas fisicas.
- No migrar `GridView`, `UpdatePanel`, `Hidden`, `FindControl`, `__doPostBack`, JS legacy ni SQL concatenado.
- No duplicar StorageEngine ni endpoints binarios canonicos.

## ENTREGABLE FINAL

El agente implementador debe entregar:

- listado de archivos creados/modificados por repo;
- resumen de cambios tecnicos;
- contrato del endpoint `GET /api/radicacion/consulta-previa/{radicado}/documentos`;
- detalle de DTOs, services, repositories, errores y DI implementados;
- fuente documental reutilizada o decision tecnica si se crea consulta nueva;
- evidencia de build, pruebas unit/focal y E2E real;
- ruta de documentacion tecnica creada o modificada;
- riesgos residuales y decisiones tomadas;
- confirmacion explicita de que no se migraron `GridView`, `UpdatePanel`, `Hidden`, `FindControl`, `__doPostBack`, JS legacy, rutas fisicas, visor duplicado ni SQL concatenado.
