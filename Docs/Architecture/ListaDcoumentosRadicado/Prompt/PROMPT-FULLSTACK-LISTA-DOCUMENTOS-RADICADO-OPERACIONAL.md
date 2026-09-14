# PROMPT ARQUITECTÓNICO — Lista de documentos por radicado en contexto operacional

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actúa como arquitecto full stack senior y ejecutor multirrepositorio especializado en:

- ASP.NET Core por capas `Controller -> Service/UseCase -> Repository`;
- React/TypeScript, Dynamic UI, `DocumentalWorkbench` y `AppTreeTable`;
- autenticación JWT, autorización por recurso y capacidades calculadas en servidor;
- MySQL legacy, `DapperCrudEngine` y `QueryOptions`;
- Radicación, Workflow, Gestión de Correspondencia y Gestor Documental;
- contratos `AppResponses<T>`, errores sanitizados y observabilidad estructurada;
- compatibilidad contractual, pruebas de caracterización, integración, seguridad y E2E;
- evolución incremental sin duplicar consultas, modelos de tabla ni pipelines documentales.

Debes implementar, verificar y documentar integralmente la capacidad descrita en este prompt. No entregues solamente análisis, pseudocódigo ni una copia de la versión histórica.

Antes de publicar, reemplaza el marcador `SCRUM-XXX` por el identificador Jira definitivo en todos los artefactos nuevos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear una API separada para listar documentos asociados a un radicado en contextos **operacionales**, inicialmente:

```text
WORKFLOW
PRODUCCION
DOCUARCHI
```

Ruta propuesta y canónica para el cambio:

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query
```

La API debe recuperar la experiencia funcional previa a SCRUM-404 —visualización y capacidades operacionales backend-driven— sin recuperar su debilidad de confianza en parámetros controlados por el navegador.

La API vigente permanece sin cambios semánticos como frontera de sólo consulta:

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query
sourceModule efectivo = CONSULTA
documentRelationScope efectivo = documentsOnly
```

El resultado operacional debe seguir siendo consumible por el frontend existente con el mismo modelo dinámico de tabla. La única adaptación estructural permitida en el consumidor es seleccionar explícitamente el datasource/endpoint según el modo funcional y transportar el contexto operacional requerido.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FUENTES DE VERDAD OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de modificar código, leer completamente:

```text
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
  exploracion-contexto-documental-global-consulta.md

Docs/Architecture/ListaDcoumentosRadicado/Prompt/
  PROMPT-BE-CONTEXTO-DOCUMENTAL-GLOBAL-CONSULTA.md

Docs/Architecture/ListaDcoumentosRadicado/Prompt/
  PROMPT-BE-CORRECCION-CAMPO-RELACION-DOCUMENTAL-ENLASE.md

Docs/ListaDocumentosRadicado/ContextoDocumental/Core/
  SCRUM-404-correccion-campo-radicado/
```

Inspeccionar la implementación actual en:

```text
DocuArchi.Api
MiApp.DTOs
MiApp.Models
MiApp.Services
MiApp.Repository
DocuArchiCore/tests/TramiteDiasVencimiento.Tests
DocuArchiCore.react/src/modules/documentalWorkbench
DocuArchiCore.react/src/modules/gestionCorrespondencia
DocuArchiCore.react/src/modules/radicacion
```

Usar como evidencia histórica, no como parche para copiar, los padres inmediatamente anteriores a SCRUM-404:

| Repositorio | Commit SCRUM-404 | Base histórica de caracterización |
|---|---|---|
| `DocuArchi.Api` | `777de40` | `431d895` |
| `MiApp.DTOs` | `e45d6a9` | `0861803` |
| `MiApp.Services` | `1d90668` | `301eba1` |
| `MiApp.Repository` | `618f2bf` | `6b06d4a` |

Comparar mediante `git show`/`git diff`; está prohibido hacer rollback, cherry-pick ciego o restaurar archivos completos desde esos commits.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## HALLAZGOS YA CONFIRMADOS QUE NO DEBEN REDESCUBRIRSE COMO SUPUESTOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Backend histórico

Antes de SCRUM-404, `ListaDocumentosRadicados/query`:

- recibía del cliente `NombreGabinete`, `CampoRadicado`, `SourceModule` y `DocumentRelationScope`;
- admitía `documentsOnly`, `includeResponseAttachments` y `responseAttachmentsOnly`;
- normalizaba fuentes de eliminación mediante `DeleteSourceModuleCatalog`;
- marcaba `CanDelete=true` para filas con identidad y fuente reconocida;
- incluía `eliminar_item` en la configuración dinámica;
- delegaba la eliminación real al endpoint especializado y su pipeline de restricciones.

La ruta `/action` no eliminaba: `eliminar_item` obligaba a usar el `DELETE` especializado. `agregar_item` devolvía una instrucción UI y no constituía persistencia documental.

### Backend actual

SCRUM-404 separó resolución de contexto y consulta, forzó el comportamiento de sólo lectura y deshabilitó capacidades mutables. Esta protección debe conservarse en la API actual.

### Frontend actual

El frontend ya reutiliza:

```text
src/modules/documentalWorkbench/
  dataSources/listaDocumentosRadicados.dataSource.ts
  services/listaDocumentosRadicados.service.ts
  services/eliminarDocumentoStorageEngine.service.ts
  adapters/listaDocumentosTable.mapper.ts
  hooks/useDocumentalTableController.ts
  types/listaDocumentos.types.ts
```

El consumidor vigente:

- tiene fija la ruta `/ListaDocumentosRadicados/query`;
- envía `NombreGabinete`, `CampoRadicado`, `Radicado`, `SourceModule` y `documentsOnly`;
- usa `WORKFLOW` tanto en Gestión de Respuesta como en Radicación documental;
- agrega `DocumentalDeletePolicy=storage-engine-strict` al mapear filas;
- exige por fila `CanDelete=true`, `IdAlmacen`, `NombreGabinete` y `SourceModule` válido;
- sólo admite como fuente de eliminación `DOCUARCHI`, `WORKFLOW` o `PRODUCCION`;
- ejecuta el `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` directamente;
- no usa `/ListaDocumentosRadicados/action` para eliminar.

Las pruebas focales existentes del datasource, mapper, action guard y servicio de eliminación son una red de regresión obligatoria y deben conservarse.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DECISIONES ARQUITECTÓNICAS CERRADAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### 1. Separar consulta y operación

```text
ListaDocumentosRadicados/query
  -> CONSULTA
  -> sólo lectura
  -> no anuncia mutaciones

ListaDocumentosRadicadosOperacional/query
  -> contexto operacional autenticado
  -> calcula capacidades por fila
  -> puede anunciar acciones permitidas
```

No agregar un flag como `OnlyQuery=false`, `CanDelete=true` o `Operational=true` a la API de consulta para cambiar su política.

### 2. Reutilizar núcleo, no duplicar implementación

La nueva API es una frontera y una política nuevas, no un segundo motor de consulta. Debe reutilizar o extraer limpiamente:

- validación común de paginación, búsqueda, ordenamiento y vista;
- consulta repository de documentos relacionados;
- DTOs de filas, columnas, paginación y Dynamic UI;
- mapeo común de documentos;
- constructores comunes de acciones de visualización;
- resolutores de contexto de Radicación/Workflow;
- catálogo general `AuditModuleCatalog` para normalización semántica;
- `DeleteSourceModuleCatalog` únicamente para validar fuentes admitidas por eliminación;
- `StorageDeleteRestrictionPipeline` y endpoint real de eliminación;
- `DocumentalWorkbench`, mapper, controller, visor y guards del frontend.

No duplicar `ListaDocumentosRadicadoService`, SQL, `BuildTable`, mappers o tipos completos. Extraer colaboradores con nombres semánticos cuando el código actual mezcle consulta, capacidades y presentación.

### 3. El cliente declara intención; el servidor autoriza

No son evidencia de autorización:

```text
SourceModule
NombreGabinete
CampoRadicado
DocumentRelationScope
Radicado
Tipo
IdRutaWorkflow
IdTareaWorkflow
```

El backend debe resolver o revalidar el contexto canónico, comprobar acceso al recurso y calcular capacidades efectivas. Los valores legacy enviados por compatibilidad se ignoran o se contrastan; nunca elevan privilegios.

### 4. Compatibilidad funcional, no réplica insegura

La respuesta debe conservar el shape que el frontend ya procesa. No se exige reproducir decisiones internas inseguras ni marcar todas las filas eliminables por el solo hecho de recibir un módulo válido.

### 5. Capacidades por fila

`CanDelete` debe reflejar una evaluación autorizada para esa fila o una preevaluación segura equivalente. No puede calcularse únicamente con `ID > 0`, gabinete no vacío y módulo válido.

La autorización definitiva continúa en el `DELETE`; entre listado y eliminación pueden cambiar estado o permisos. Por tanto, el `DELETE` siempre revalida.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ARQUITECTURA OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

```text
ListaDocumentosRadicadosOperacionalController
  -> IListaDocumentosRadicadosOperacionalService
     -> IOperationalDocumentContextResolver
        -> resolución/revalidación RADICACION
        -> resolución/revalidación WORKFLOW
        -> resolución/revalidación DOCUARCHI/PRODUCCION si aplica
     -> núcleo compartido de ListaDocumentosRadicados
        -> IListaDocumentosRadicadosRepository existente
     -> IDocumentRowCapabilityEvaluator
        -> permisos por módulo/recurso
        -> reglas de identidad
        -> preevaluación segura de eliminación
     -> constructor Dynamic UI compartido
```

El diseño final puede ajustar nombres a las convenciones reales, pero debe conservar esas responsabilidades y evitar:

- controller con lógica funcional;
- servicio operacional que copie el servicio de consulta;
- repository nuevo con el mismo SQL;
- dependencia de Services hacia API;
- uso de `DeleteSourceModuleCatalog` como catálogo general de módulos;
- evaluación del pipeline de borrado con efectos laterales durante el listado.

Ruta física canónica del controller:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
```

Regla literal del borde HTTP: no SQL, no acceso directo a repositorios y delegar a service/use case.

Si el pipeline actual no tiene modalidad pura de evaluación, extraer una política de preautorización sin mutación o devolver `CanDelete=false` hasta tener evidencia suficiente. Nunca ejecutar eliminación, auditoría de borrado ni mutaciones para decidir una capacidad visual.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO HTTP PROPUESTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Endpoint

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query
Authorization: Bearer <JWT>
Content-Type: application/json
Accept: application/json
X-Request-Id: <identificador-opcional>
```

### Request

Mantener los campos comunes que ya construye el frontend y agregar contexto explícito de resolución de forma aditiva:

```json
{
  "ViewMode": "flatDocuments",
  "Page": 1,
  "PageSize": 25,
  "SortDir": "ASC",
  "ColumnMode": 2,
  "EstadoTramite": "",
  "SearchType": 1,
  "Search": "",
  "SortField": "ID",
  "StructuredFilters": [],
  "IncludeConfig": true,
  "EnablePagination": false,
  "EnableColumnFilters": false,
  "ParentRowId": null,
  "ParentNodeType": null,
  "Level": 1,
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

### Reglas del request

- `SourceModule` expresa el módulo operacional solicitado; no autoriza.
- `ResolutionSource` expresa el resolver de datos; no se infiere desde `SourceModule`.
- `CampoRadicado` efectivo es `ENLASE`, conforme a la política vigente; el valor recibido se contrasta o ignora.
- `NombreGabinete` recibido se contrasta con el gabinete canónico; un mismatch se rechaza, no se corrige silenciosamente.
- `DocumentRelationScope` debe conservar los valores históricos sólo donde exista semántica repository probada:

```text
documentsOnly
includeResponseAttachments
responseAttachmentsOnly
```

- El alcance inicial del endpoint puede habilitar solamente `documentsOnly` si los otros dos carecen de caracterización suficiente, pero el rechazo debe ser explícito y documentado; no afirmar paridad total en ese caso.
- Para `WORKFLOW`, usar identificadores confiables y positivos. Si el frontend no dispone de `IdRutaWorkflow`, primero localizar su fuente real. Puede resolverse en servidor desde una relación inequívoca y autorizada; está prohibido inventar `0`, inferir una tabla o confiar en un nombre de ruta libre.
- Para Radicación operacional, definir `ResolutionSource=RADICACION` y `Tipo` según el contrato canónico existente.
- No recibir `usuarioid`, alias de conexión, login ni permisos en el body.

### Respuesta exitosa

Conservar `AppResponses<T>` y el modelo Dynamic UI que acepta el frontend:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "TableId": "InboxListaDocumentosRadicado",
    "Columns": [],
    "Rows": [
      {
        "RowId": "doc-9906",
        "Values": {
          "ID": 9906,
          "ID_ALMACEN": 9906,
          "NOMBRE_GABINETE": "CORRESPO",
          "SOURCE_MODULE": "WORKFLOW",
          "TIPODOCUMENTO": "Oficio"
        },
        "Meta": {
          "NodeType": "documento",
          "HasChildren": false,
          "CanAddChild": false,
          "CanDelete": true,
          "DocumentId": 9906,
          "IdAlmacen": 9906,
          "NombreGabinete": "CORRESPO",
          "SourceModule": "WORKFLOW"
        }
      }
    ],
    "RowActions": [
      { "ActionId": "ver_documento" },
      { "ActionId": "agregar_item" },
      { "ActionId": "eliminar_item" }
    ],
    "Pagination": {
      "Page": 1,
      "PageSize": 25,
      "Total": 1
    }
  },
  "meta": {
    "status": "success",
    "requestId": "<trace-id-real>",
    "responseVersion": "1.0"
  },
  "errors": []
}
```

El contrato real puede ubicar la tabla dinámica directamente en `data` o en `data.Config`, porque el mapper existente soporta ambos. Elegir una representación canónica, probarla y no devolver simultáneamente shapes divergentes.

### Regla de acciones

- `ver_documento`: presente cuando el usuario pueda consultar el documento.
- `agregar_item`: presente sólo si existe una operación real soportada o un flujo UI documentado; no anunciar una capacidad ficticia.
- `eliminar_item`: presente únicamente si existen filas potencialmente eliminables.
- Cada fila no autorizada debe llevar `CanDelete=false`, aun cuando otras filas de la misma respuesta sean eliminables.
- Para una fila con `CanDelete=true` son obligatorios `IdAlmacen > 0`, `NombreGabinete` canónico y `SourceModule` en `DOCUARCHI|WORKFLOW|PRODUCCION`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REUTILIZACIÓN BACKEND OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de crear una clase, elaborar una matriz `reutilizar / extraer / crear` sobre al menos:

| Pieza | Decisión esperada |
|---|---|
| `ListaDocumentosRadicadoController` | Mantener API CONSULTA; compartir traducción HTTP sólo mediante helper seguro si aporta valor. |
| `ListaDocumentosRadicadosDtos` | Reutilizar DTOs comunes; extender mediante contexto operacional focal, sin duplicar filas/tabla. |
| `ListaDocumentosRadicadoService` | Extraer núcleo de query/mapeo si es necesario; conservar política CONSULTA. |
| `IListaDocumentosRadicadosRepository` | Reutilizar consulta y semántica de scopes; no crear SQL gemelo. |
| `ContextoDocumentalService` y resolvers | Reutilizar resolución canónica, separando la política CONSULTA de la resolución de datos. |
| `AuditModuleCatalog` | Reutilizar normalización general. |
| `DeleteSourceModuleCatalog` | Reutilizar sólo para fuentes de delete. |
| `StorageDeleteRestrictionPipeline` | Reutilizar en el DELETE; extraer preevaluación pura sólo si es seguro. |
| `ErrorCatalog/ErrorResponseFactory` | Seguir patrón existente con códigos operacionales propios. |
| DI de Gestor Documental | Extender módulo canónico; no registrar lista dispersa en `Program.cs`. |

La extensión DI nueva o ajustada debe residir en:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` queda limitado a una llamada de alto nivel equivalente a:

```csharp
builder.Services.Add<Modulo>(builder.Configuration);
```

No cambiar la firma repository únicamente para satisfacer una duplicación del servicio. Preferir un request interno canónico que reciba contexto ya resuelto.

El SQL debe continuar parametrizando valores. Los identificadores de gabinete/tabla deben provenir del resolver canónico y pasar allowlist/metadata. No usar `NombreGabinete` libre en interpolación.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## AUTORIZACIÓN Y SEGURIDAD OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Frontera HTTP

- `[ApiController]` y `[Authorize]` obligatorios.
- Obtener `usuarioid`, `defaulalias` y `defaulaliaswf` exclusivamente de claims confiables.
- Aplicar autorización por recurso, no sólo autenticación.
- No aceptar alias, usuario, rol o permiso declarados por el cliente.

### Resolución contextual

- Resolver un único contexto canónico.
- Cero coincidencias: `404` sin revelar recursos ajenos.
- Contextos ambiguos o mismatch: `409`.
- Contexto existente pero no autorizado: `403` o respuesta no enumerable según política vigente.
- No usar `FirstOrDefault`, `LIMIT 1`, registro más reciente ni fallback silencioso para ocultar ambigüedad.
- No ejecutar cascada entre `RADICACION` y `WORKFLOW`.

### Capacidades

- `SourceModule` válido no implica `CanDelete=true`.
- La capacidad se calcula con identidad autenticada, contexto canónico, pertenencia del documento y permiso efectivo.
- La preevaluación no sustituye al pipeline transaccional del `DELETE`.
- El frontend no es frontera de seguridad.

### Eliminación

Conservar sin bifurcar:

```http
DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}
  ?nombreGabinete=<canónico>
  &sourceModule=<DOCUARCHI|WORKFLOW|PRODUCCION>
```

El endpoint debe continuar revalidando, según aplique:

- permisos y ownership;
- existencia y snapshot;
- documento previamente eliminado;
- firma y versiones firmadas;
- expediente/estado;
- Workflow;
- documento compartido;
- Producción/radicado;
- consistencia antes de la mutación;
- auditoría y compensación.

No crear un segundo endpoint de borrado para la nueva lista.

### Datos sensibles

No registrar tokens, passwords, connection strings, SQL sensible, contenido documental, JWT, `Authorization`, rutas físicas, secretos ni tokens temporales. Sanitizar errores y no devolver `Exception.Message` crudo.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ERRORES Y SEMÁNTICA HTTP

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Usar el patrón vigente `ErrorCatalog -> ErrorDescriptor -> ErrorResponseFactory -> Tests -> Sanitizacion`.

Todo error debe conservar `AppResponses<T>` con `Code` funcional, `UserMessage` seguro y `requestId`. No ex.Message crudo hacia frontend; usar mensaje sanitizado y `UserMessage`. La Sanitizacion debe retirar SQL, rutas, secretos, stack trace y cualquier detalle técnico sensible.

Como mínimo:

| HTTP | Código sugerido | Caso |
|---:|---|---|
| 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` | Request o combinación inválida. |
| 401 | estándar de autenticación vigente | JWT ausente/inválido. |
| 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` | Sin acceso al contexto. |
| 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` | Contexto seleccionado inexistente. |
| 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` | Ambigüedad o mismatch. |
| 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` | Scope conocido pero no soportado en el módulo. |
| 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` | Error inesperado sanitizado. |

No convertir indiscriminadamente fallos repository en lista vacía o `400`. Diferenciar `empty` legítimo de error de infraestructura.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CAMBIOS FRONTEND OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Repositorio:

```text
D:/imagenesda/React/DocuArchiCore.react
```

### Estrategia

No duplicar `DocumentalWorkbench`, `useDocumentalTableController`, mappers, tabla, visor, servicio de eliminación ni guards.

Introducir una selección explícita de contrato, por ejemplo:

```ts
type DocumentalQueryMode = "consulta" | "operacional";
```

Implementar uno de estos diseños, prefiriendo el de menor duplicación comprobada:

1. factory/configuración de datasource con endpoint inyectado; o
2. dos exports del datasource que comparten toda la implementación interna.

Resultado esperado:

```text
listaDocumentosRadicadosConsultaDataSource
  -> /ListaDocumentosRadicados/query

listaDocumentosRadicadosOperacionalDataSource
  -> /ListaDocumentosRadicadosOperacional/query
```

No seleccionar endpoint basándose únicamente en un string manipulable `sourceModule`. El componente/pantalla debe declarar el modo permitido por diseño.

### Contexto TypeScript

Extender de forma focal `DocumentalBusinessContext` o introducir un subtipo operacional con:

```ts
resolutionSource: "RADICACION" | "WORKFLOW";
tipo?: "entrante" | "saliente" | null;
idRutaWorkflow?: number | null;
idTareaWorkflow?: number | null;
```

No hacer obligatorios estos campos para consumidores de consulta que no los requieren. La factory/datasource operacional sí debe validar su combinación antes de llamar a la API.

### Consumidores

Revisar y adaptar al menos:

```text
GestionRespuestaDocumentosWorkbenchSharedAdapter
RadicacionDocumentosPanel
CapDocument
ConsultaPreviaRadicadoDocumentosPanel
```

Reglas:

- Gestión de Respuesta y Radicación con acciones usan datasource operacional sólo cuando disponen de contexto confiable completo.
- Consulta previa/global conserva datasource CONSULTA.
- No cambiar automáticamente todas las pantallas que hoy envían `WORKFLOW`; clasificar su intención real.
- Si falta `idRutaWorkflow` en Gestión de Respuesta, localizar la fuente real en provider/hook/backend. No fijar constantes, no enviar `0` y no degradar validación.
- Conservar comportamiento de visor, búsqueda local, refresco, selección y promoción de documentos recién cargados.

### Respuesta

El mapper existente debe seguir aceptando el resultado sin bifurcaciones por endpoint. Conservar:

```text
Rows
Config o tabla dinámica directa
Columns
Pagination
TableId
RowActions/MenuActions/CellActions
```

No relajar `storage-engine-strict`. Una fila sólo elimina si conserva metadata completa y autorizada.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SWAGGER Y DOCUMENTACIÓN DE INTEGRACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Documentar en OpenAPI:

- método, ruta y Bearer JWT;
- request operacional y reglas condicionales;
- respuesta Dynamic UI tipada;
- ejemplos para `WORKFLOW`, `PRODUCCION` y `DOCUARCHI` sólo si están implementados;
- HTTP/códigos funcionales;
- diferencia explícita frente a la API CONSULTA;
- que `CanDelete` es una capacidad informativa revalidada al ejecutar;
- endpoint real de eliminación.

Verificar inclusión en el documento/tag correcto de Gestor Documental. No cambiar configuración Swagger global si la clasificación actual funciona.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar de forma estructurada y sanitizada:

```text
requestId
usuarioId
fase/stage
endpoint/mode
sourceModule normalizado
resolutionSource
idRutaWorkflow/idTareaWorkflow cuando aplique
gabinete canónico cuando la política lo permita
hash o versión minimizada del radicado
scope
rowsCount
capableToDeleteCount
durationMs
httpStatus
errorCode
metaStatus
```

Registrar mismatch entre valores declarados y contexto canónico como Warning de seguridad, sin exponer detalles sensibles al cliente.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Caracterización histórica

Crear fixtures contractuales derivados de los commits pre-SCRUM-404, sin acoplar pruebas a métodos privados. Comparar la experiencia observable:

- columnas y filas;
- metadata documental;
- acciones dinámicas;
- scopes soportados;
- visualización;
- ejecución del `DELETE` especializado.

La equivalencia es funcional y de contrato; no exige igualdad de implementación ni `CanDelete=true` cuando el usuario real no tiene permiso.

### Backend unitario/contractual

Cubrir como mínimo:

1. API CONSULTA conserva `CONSULTA`, `documentsOnly` y ausencia de mutaciones.
2. API operacional exige JWT y contexto válido.
3. `WORKFLOW` autorizado devuelve filas con contrato compatible.
4. `SourceModule` manipulado no eleva privilegios.
5. gabinete/campo/radicado con mismatch se rechazan.
6. scope inválido se rechaza.
7. cero documentos devuelve éxito vacío, no error.
8. fallo repository conserva error de infraestructura.
9. fila autorizada devuelve identidad estricta completa.
10. fila no autorizada devuelve `CanDelete=false`.
11. mezcla de filas autorizadas/no autorizadas calcula capacidades individualmente.
12. `eliminar_item` sólo se anuncia cuando corresponde.
13. el listado no produce efectos laterales.
14. el `DELETE` revalida aunque el listado hubiera devuelto `CanDelete=true`.
15. DI resuelve ambos servicios sin ciclos ni duplicados.
16. Swagger publica el contrato correcto.

### Repository/integración

- Reutilización del repository existente demostrada por pruebas/DI.
- Query parametrizada.
- Campo `ENLASE` canónico.
- Identificador físico de gabinete validado.
- Cada scope implementado produce la semántica histórica esperada.
- Alias de Radicación/Workflow proveniente de claims.
- Conflictos y ambigüedad no se ocultan.

### Frontend

Conservar y ampliar las pruebas existentes:

```text
listaDocumentosRadicados.dataSource.test.ts
listaDocumentosTable.mapper.test.ts
dynamicUiActionGuard.test.ts
eliminarDocumentoStorageEngine.service.test.ts
```

Agregar casos para:

- datasource consulta usa endpoint actual;
- datasource operacional usa endpoint nuevo;
- request operacional transporta contexto completo;
- consumidor de consulta no migra accidentalmente al endpoint operacional;
- `CanDelete=false` oculta/bloquea eliminar;
- metadata incompleta bloquea sin invocar HTTP;
- metadata completa invoca el `DELETE` real con parámetros canónicos;
- `RADICACION` no se acepta como fuente de delete;
- visualización y `agregar_item` no se rompen;
- respuesta en `data.Config` y tabla directa mantienen compatibilidad si ambos shapes siguen soportados.

### E2E

Antes de crear runner nuevo, ejecutar `e2e:inventory` o una exploración E2E sobre `Tools/e2e-agent` y registrar la evidencia de la decisión. Reutilizar un flow existente si aplica.

Escenarios mínimos:

1. consulta global: listar/visualizar sin mutaciones;
2. Workflow autorizado: listar, visualizar y eliminar documento elegible con confirmación;
3. Workflow sin ownership: listar pero no habilitar/eliminar;
4. cambio malicioso de gabinete/source/radicado: rechazo sin enumeración cruzada;
5. carrera: `CanDelete=true` en listado y regla cambia antes de DELETE; DELETE rechaza de forma segura;
6. Gestión de Respuesta y Radicación conservan carga, visor y refresco;
7. trazabilidad por `requestId` entre frontend, query y delete.

No declarar compatibilidad completa si solamente pasan pruebas unitarias. Si el entorno E2E está impedido, documentar el impedimento, riesgo residual y evidencia alternativa.

Comandos mínimos, ajustados a las soluciones/scripts reales:

```powershell
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~ContextoDocumental|FullyQualifiedName~DeleteDocumento"

npm.cmd test -- src/modules/documentalWorkbench/dataSources/listaDocumentosRadicados.dataSource.test.ts src/modules/documentalWorkbench/adapters/listaDocumentosTable.mapper.test.ts src/app/Components/UI/AppTable/tests/dynamicUiActionGuard.test.ts src/modules/documentalWorkbench/services/eliminarDocumentoStorageEngine.service.test.ts
```

Reportar comando, exit code, totales y fallos preexistentes demostrados.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACIÓN TÉCNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ruta enterprise canónica de referencia:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Crear con el Jira real:

```text
Docs/ListaDocumentosRadicado/Operacional/Core/
  SCRUM-XXX-lista-documentos-radicado-operacional/
    01-Resumen.md
    02-Cambios-Tecnicos.md
    02-Modelo-De-Requerimientos.md
    03-Cambios-Tecnicos.md
    04-Funciones.md
    05-Contratos-Api.md
    05-Pruebas.md
    06-Documento-Tecnico-Frontend.md
    07-Pruebas.md
    08-Observabilidad.md
    09-Riesgos-Y-Compatibilidad.md
    Diagramas/01-Casos-De-Uso.md
    Diagramas/02-Secuencia.md
    Diagramas/03-Estados.md
    Diagramas/04-Clases.md
```

En esta implementación end-to-end, `03-Cambios-Tecnicos.md` y `07-Pruebas.md` son los documentos canónicos ampliados. Si el validador documental exige además `02-Cambios-Tecnicos.md` y `05-Pruebas.md`, éstos deben actuar como índices breves hacia los canónicos, sin duplicar contenido divergente.

La documentación debe incluir:

- matriz `reutilizado / extraído / nuevo` por repositorio;
- comparación API CONSULTA vs operacional;
- contrato exacto y ejemplos;
- procedencia y confianza de cada campo;
- matriz de capacidades por módulo;
- seguridad por borde;
- compatibilidad frontend;
- caracterización pre-SCRUM-404;
- estrategia de rollout y rollback;
- evidencia de pruebas con exit codes;
- riesgos residuales reales.

Documentar funciones, parámetros, retorno y errores. Para cada función pública nueva o modificada registrar ruta, repositorio, namespace, firma, responsabilidad, validaciones, dependencias, retorno, errores, observabilidad y pruebas asociadas.

Ubicar documentación existente y actualizarla. Si no se encuentra la ubicación canónica de un documento afectado, solicitar ruta al usuario antes de crear una ubicación alternativa. No modificar evidencia histórica archivada salvo una nota de referencia no destructiva.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRATEGIA DE ROLLOUT

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

1. Publicar backend operacional sin cambiar consumidores.
2. Validar Swagger, contrato y seguridad.
3. Publicar frontend con datasource operacional explícito detrás del mecanismo de configuración/feature flag vigente, si existe.
4. Migrar primero un flujo caracterizado de Workflow.
5. Comparar telemetría y resultado contra la experiencia histórica.
6. Migrar consumidores restantes uno por uno.
7. Mantener siempre la API CONSULTA como fail-closed.

El rollback del frontend debe devolver el consumidor al datasource CONSULTA sin eliminar datos ni modificar contratos. El rollback backend debe retirar/deshabilitar únicamente la nueva ruta, sin revertir SCRUM-404.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRÍTICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Prohibido:

- revertir SCRUM-404;
- volver operacional la API CONSULTA;
- duplicar repository, SQL, tabla dinámica o workbench;
- copiar archivos completos desde commits históricos;
- autorizar por `SourceModule`, gabinete o campo enviados por frontend;
- marcar `CanDelete=true` solamente por identidad sintáctica;
- confiar en que ocultar el botón protege el backend;
- omitir la revalidación del `DELETE`;
- crear otro endpoint de eliminación;
- aceptar `CONSULTA` o `RADICACION` como fuente de delete;
- inventar `idRutaWorkflow`, tarea, gabinete o tipo;
- usar nombres de tabla/columna libres del cliente;
- concatenar valores SQL;
- agregar registros DI dispersos directamente a `Program.cs`;
- devolver excepciones, SQL, rutas o secretos;
- cambiar serialización JSON global;
- romper consumidores de consulta;
- afirmar paridad sin pruebas contractuales y E2E.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Existe una ruta operacional separada y autenticada.
- La ruta CONSULTA conserva exactamente su política fail-closed.
- La implementación comparte repository, DTOs dinámicos y núcleo de mapeo; no existe consulta paralela duplicada.
- El contexto operacional se resuelve/revalida en servidor.
- Manipular `SourceModule`, gabinete, campo, ruta, tarea o radicado no eleva privilegios.
- La respuesta es compatible con el mapper y tabla frontend existentes.
- `CanDelete` se calcula por fila y requiere metadata estricta.
- El frontend selecciona datasource por intención de pantalla, no por parámetro manipulable.
- El `DELETE` especializado existente sigue siendo la única ruta de eliminación y revalida todas las reglas.
- Gestión de Respuesta, Radicación y Consulta Previa quedan clasificadas y probadas.
- Swagger, errores, observabilidad, documentación y diagramas están completos.
- Builds, pruebas focales, integración, seguridad, regresión y E2E pasan, o el impedimento queda formalmente evidenciado sin declarar terminado.
- `git diff --check` está limpio y no se alteran cambios ajenos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL DEL AGENTE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entregar:

1. resumen funcional;
2. decisión final de arquitectura;
3. matriz real de reutilización por repositorio;
4. archivos modificados y creados;
5. contrato HTTP final;
6. consumidores frontend migrados/no migrados;
7. seguridad implementada por borde;
8. pruebas ejecutadas con resultados y exit codes;
9. documentación generada;
10. riesgos o pendientes verificables.

No presentar como terminado un resultado que sólo crea la ruta, devuelve acciones estáticas, reutiliza valores confiados del frontend o carece de pruebas de autorización y compatibilidad.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementa la lista operacional como una nueva frontera que reutiliza el núcleo documental existente. Conserva la API CONSULTA y SCRUM-404 intactos; recupera la experiencia observable anterior sólo cuando el contexto y los permisos reales lo autoricen; preserva el contrato dinámico requerido por React; mantén el `DELETE` endurecido como única operación de eliminación. La compatibilidad debe demostrarse mediante caracterización histórica, pruebas contractuales, seguridad y E2E, no mediante similitud visual o copia de código antiguo.
