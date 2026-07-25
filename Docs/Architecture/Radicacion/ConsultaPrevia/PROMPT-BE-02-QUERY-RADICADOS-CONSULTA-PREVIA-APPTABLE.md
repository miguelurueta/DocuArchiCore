# PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado
# BE-02 - Query radicados consulta previa compatible AppTable

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa la busqueda paginada de radicados previos para el workbench de radicacion, respetando Controller -> Service -> Repository, `AppResponses<T>`, `DapperCrudEngine`, `QueryOptions`, seguridad por claims, errores sanitizados, Swagger/OpenAPI, pruebas unit/focal, E2E real y documentacion enterprise.

## CONTEXTO ARQUITECTONICO

Este prompt migra la accion legacy de consultar radicados desde `Button_consulta_val_radicacion` y presentar resultados en `GridView_val_radicacion`.

Contexto obligatorio:

```text
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\README.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\consulta-previa-radicacion-ui.html
```

Evidencia legacy:

```text
Button_consulta_val_radicacion
GridView_val_radicacion
titulo_label_val_radicacion
pagination-ys
Sort$CONSECUTIVO_RADICADO
Page$2
```

Rutas legacy revisadas para campos fijos vs dinamicos:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRaConsultaRadicados.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_detalle_plantilla_radicado.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaProducionDocumental.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion_correspondencia\WebForm_interface_gestion_tramite.aspx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\java_general\ubicacion_code_java.js
```

Hallazgo legacy obligatorio:

- `ClassRadicador.vb::Lista_Campos_Adicionales_pre_consulta_radicacion` inyecta `Campos_estaticos` antes de leer `detalle_plantilla_radicado`.
- Para consulta entrante el legacy incluye como estaticos `Consecutivo_Rad`, `Consecutivo_CodBarra`, `Fecha_Radicado`, `REMITENTE_COR`, `Destinatario_Cor`, `CARGO_DESTINATARIO`, `Area_remit_dest_interno`, `ASUNTO`, `Expediente` y `Descripcion_Documento`.
- Para consulta saliente cambia `CARGO_DESTINATARIO` por `CARGO_REMITENTE` y reetiqueta `Area_remit_dest_interno` como area remitente.
- Luego suma campos de `detalle_plantilla_radicado` ordenados por `Orden_Campo`.
- `ClassRaConsultaRadicados.vb::Genera_Interface_consulta_radicados` solo pinta campos con `Estado_Campo = 1`.
- `Class_ra_detalle_plantilla_radicado.vb::Lista_Campos_Adicionales_Plantilla` tambien inyecta campos estaticos para registro/edicion antes de sumar dinamicos.
- `ClassGaProducionDocumental.vb::Genera_Interface_Radicacion_Entrante` pinta dinamicos cuando `Estado_Campo = 1`, `campo_sistema <> 1` y `Campo_rad_interno = 1`.
- Ubicacion legacy (`pais`, `departamento`, `municipio`) aparece como controles HTML/JS fijos en gestion de tramite y cascada por `ubicacion_code_java.js`; no asumir que siempre pertenece a consulta previa ni que siempre existe en todas las plantillas.

No migrar `GridView`, `__doPostBack`, paginacion WebForms, sorting por postback, HTML de tabla, ids `REE_*`, `Hidden`, `UpdatePanel`, `FindControl` ni funciones JS legacy como contrato backend.

## COMPATIBILIDAD CON CONSULTAS DE GESTIONRESPUESTA

Este prompt es compatible como base para una consulta equivalente en `GestionRespuesta`, pero no debe copiar deuda ni contratos parciales. Para adaptar el patron, tomar como referencia quirurgica las consultas paginadas ya existentes:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/DocumentosAdjuntosRespuestaController.cs
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/DocumentoAdjuntoRespuestaRadicadoDto.cs
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs
```

Compatibilidades validas para reutilizar:

- controller con `[Authorize]`, `IClaimValidationService`, claims `defaulalias` y `usuarioid`;
- contrato paginado con `QueryDto`, `ListDto`, `Page`, `PageSize`, `SortField`, `SortDir`, `IncludeTotal`;
- respuesta envuelta en `AppResponses<T>`;
- repository con `DapperCrudEngine`, `QueryOptions`, `Limit`, `Offset`, `OrderByFields` y conteo total separado;
- normalizacion de paginacion y sort en service antes de ejecutar repository;
- rutas de service/repository bajo subcarpeta `Core/` cuando el componente sea una fachada o pieza principal del modulo.

Diferencias que deben resolverse al adaptar a `GestionRespuesta`:

- `GestionRespuesta` expone paginacion actual como `GET api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos` con query string; `ConsultaPrevia` requiere `POST /api/radicacion/consulta-previa/query` porque recibe filtros dinamicos compuestos.
- `GestionRespuesta` retorna `data.items` y `data.totalRecords` en algunos endpoints de documentos; `ConsultaPrevia` debe retornar `AppResponses<DynamicUiTableDto>` para que el frontend reutilice `useDynamicUiTableQuery` y `AppTable` sin adapter de dominio fragil.
- El controller legacy `SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs` no es referencia para nuevas consultas paginadas porque conserva endpoint historico y retorna lista simple. Usar `DocumentosAdjuntosRespuestaController.cs` como referencia moderna.
- El repository de `GestionRespuesta` aun retorna `AppResponses<T>` desde repository; para ConsultaPrevia se permite un modelo interno si el patron local del modulo lo soporta. No forzar esa deuda en nuevos prompts si se puede mantener separacion repository-model/service-response.
- Cualquier sort o filtro de `GestionRespuesta` debe pasar por whitelist. No aceptar `SortField`, columna, tabla, alias, `where` ni SQL arbitrario desde frontend.

## COMPATIBILIDAD OBLIGATORIA CON APP TABLE REACT

El componente React que consumira esta API es el mismo patron usado por `WorkflowInboxGestion` y `RadicacionPendientes`: `useDynamicUiTableQuery` + adapters de `DynamicUiTableDto`. Por tanto, el contrato publico de respuesta de este prompt debe ser:

```text
AppResponses<DynamicUiTableDto>
```

Referencias obligatorias:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\WorkflowInboxGestion\WorkflowInboxController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\UI\MuiTable\DynamicUiTableDtos.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\UI\MuiTable\DynamicUiTableService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Workflow\BandejaCorrespondencia\WorkflowInboxService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\app\Components\UI\AppTable\hooks\useDynamicUiTableQuery.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\app\Components\UI\AppTable\types\dynamicUiTable.types.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\hooks\useRadicacionPendientesTable.ts
```

El backend debe construir:

```text
DynamicUiTableDto.TableId = "consultaPreviaRadicados"
DynamicUiTableDto.Title = "Consulta previa de radicados"
DynamicUiTableDto.Columns = List<UiColumnDto>
DynamicUiTableDto.Rows = List<UiRowDto>
DynamicUiTableDto.CellActions = List<UiCellActionDto>
DynamicUiTableDto.MenuActions = List<UiActionDto>
DynamicUiTableDto.UserClaims = permisos/claims disponibles del usuario
DynamicUiTableDto.Pagination = PaginationDto { Page, PageSize, Total }
DynamicUiTableDto.Sorting = SortingDto { SortField, SortDir }
```

Prohibido retornar como contrato publico principal un DTO plano con `rows`, `total`, `page`, `pageSize`. Esos valores deben viajar dentro de `DynamicUiTableDto.Rows` y `DynamicUiTableDto.Pagination`.

### Acciones dinamicas obligatorias

La tabla debe exponer una columna `acciones` compatible con `AppTable`:

```text
Key/DataIndex/Field/ColumnName = acciones
HeaderName/Title = Acciones
DataType = custom
RenderType = grid_actions
Visible = true
Sortable = false
Filterable = false
FilterType = none
AgGridFilterType = none
Pinned = right
LockPinned = true
IsActionColumn = true
```

Debe existir una accion de celda que abra el menu de acciones:

```text
CellActions[0].ColumnKey = acciones
CellActions[0].Action.ActionId = acciones_consulta_previa
CellActions[0].Action.Label = Acciones
CellActions[0].Action.Placement = row
CellActions[0].Action.Presentation = icon_button
CellActions[0].Action.Behavior = client_event
CellActions[0].Action.Icon = more_horizontal
CellActions[0].Action.BehaviorConfig.menuItems = [
  detalle_radicado,
  copiar_datos_radicado,
  anexar_expediente,
  relacionar_radicado
]
```

El catalogo `MenuActions` debe incluir exactamente estas acciones ejecutables de fila:

```text
detalle_radicado         -> Label: Detalle radicado
copiar_datos_radicado   -> Label: Copiar datos del radicado
anexar_expediente       -> Label: Anexar a expediente
relacionar_radicado     -> Label: Relacionar al radicado
```

Todas deben usar:

```text
Placement = row
Presentation = menu_item
Behavior = client_event
```

`PayloadFields` minimo por accion:

```text
idRadicado -> idRadicado
radicado -> radicado
idPlantilla -> idPlantilla
tipo -> tipo
codigoBarras -> codigoBarras
```

Si una accion requiere `idExpedienteActual`, `idTarea`, `idEstadoRadicado` u otro identificador operativo, debe incluirlo en `UiRowDto.Values` y declararlo explicitamente en `PayloadFields`. No resolver ids por parsing de texto visible.

## OBJETIVO

Crear API de consulta paginada server-side para resultados de consulta previa.

Endpoint objetivo:

```text
POST /api/radicacion/consulta-previa/query
```

Debe permitir filtros dinamicos, paginacion, ordenamiento y total de registros para `AppTable`, reutilizando la estructura de campos validada por BE-01 y retornando `DynamicUiTableDto`. El frontend no debe enviar SQL, tablas, columnas, alias ni condiciones.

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
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/IConsultaPreviaRadicadoQueryService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs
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
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoQueryOptionsTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoDependencyInjectionTests.cs
```

E2E real:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-query/
```

## INVENTARIO EXPLICITO DE CLASES Y FUNCIONES

El agente implementador debe crear o modificar estas piezas concretas. No basta crear archivos vacios ni clases sin cobertura.

### Organizacion anti-deuda de services

La raiz de:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/
```

no puede contener archivos `.cs` directos. Solo puede contener subcarpetas.

La fachada/orquestador del componente debe quedar en:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
```

La logica de este prompt debe quedar en:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/
```

`Errors/` queda reservado para catalogo, descriptor y factory de errores. Prohibido crear archivos `.cs` directamente en `MiApp.Services/Service/Radicacion/ConsultaPrevia/`. No crear helpers, validadores, mappers ni servicios especificos en la raiz. Si se necesita mapping o validacion dedicada, crear `Mapping/` o `Validation/` y documentarlo.

### Controller

Ruta:

```text
DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
```

Accion publica esperada:

```csharp
Task<ActionResult<AppResponses<DynamicUiTableDto>>> QueryAsync(
    ConsultaPreviaRadicadoQueryRequestDto request,
    CancellationToken cancellationToken)
```

Responsabilidad:

- usar `[ApiController]`;
- usar `[Authorize]`;
- validar body no null;
- validar claims `defaulalias` y `usuarioid`;
- resolver `requestId` desde `HttpContext.TraceIdentifier`;
- iniciar observabilidad;
- delegar a service/use case;
- no SQL;
- no acceso directo a repositories;
- no construir errores manuales fuera de `ConsultaPreviaRadicadoErrorResponseFactory`;
- exponer Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

### DTOs

Ruta:

```text
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
```

DTOs publicos obligatorios:

```text
ConsultaPreviaRadicadoQueryRequestDto
ConsultaPreviaRadicadoFiltroDto
ConsultaPreviaRadicadoSortDto
ConsultaPreviaRadicadoQueryLimitsDto
```

DTOs UI reutilizados obligatorios:

```text
MiApp.DTOs/DTOs/UI/MuiTable/DynamicUiTableDto
MiApp.DTOs/DTOs/UI/MuiTable/UiColumnDto
MiApp.DTOs/DTOs/UI/MuiTable/UiRowDto
MiApp.DTOs/DTOs/UI/MuiTable/UiActionDto
MiApp.DTOs/DTOs/UI/MuiTable/UiCellActionDto
MiApp.DTOs/DTOs/UI/MuiTable/PaginationDto
MiApp.DTOs/DTOs/UI/MuiTable/SortingDto
MiApp.DTOs/DTOs/UI/MuiTable/DynamicUiActionRequestDto
```

Reglas:

- `Filtros`, `Columns`, `Rows`, `CellActions` y `MenuActions` deben retornar arrays vacios, no `null`.
- `page`, `pageSize`, `total` deben ser numericos y coherentes en `DynamicUiTableDto.Pagination`.
- No incluir ids WebForms ni nombres de controles legacy como contrato publico.
- `nombreCanonico` es el identificador publico de campo; `nombreCampo` solo puede viajar si se requiere compatibilidad interna documentada.
- Las columnas y valores de negocio no son una lista fija: deben derivarse de la estructura de BE-01 para la plantilla/tipo consultado.
- Los campos canonicos listados en este prompt son aliases operativos conocidos, no un contrato cerrado de columnas.

### Models internos

Ruta:

```text
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
```

Modelos esperados:

```text
ConsultaPreviaRadicadoQuery
ConsultaPreviaRadicadoFiltroNormalizado
ConsultaPreviaRadicadoSortNormalizado
ConsultaPreviaRadicadoCampoPermitido
ConsultaPreviaRadicadoRowModel
ConsultaPreviaRadicadoQueryResult
```

Responsabilidad:

- transportar filtros validados desde service a repository;
- separar modelos internos de DTOs publicos;
- evitar que el repository dependa del contrato HTTP.

### Service

Rutas:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/IConsultaPreviaRadicadoQueryService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs
```

Firma publica esperada en la fachada:

```csharp
Task<AppResponses<DynamicUiTableDto>> QueryAsync(
    ConsultaPreviaRadicadoQueryRequestDto request,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken)
```

Firma publica esperada en el servicio especifico:

```csharp
Task<AppResponses<DynamicUiTableDto>> QueryAsync(
    ConsultaPreviaRadicadoQueryRequestDto request,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken)
```

Regla:

- `ConsultaPreviaRadicadoService` es fachada y delega a `IConsultaPreviaRadicadoQueryService`.
- `ConsultaPreviaRadicadoQueryService` contiene las reglas de query paginado, filtros y sort.
- No duplicar validaciones entre fachada y servicio especifico; la fachada solo coordina.

Funciones privadas o internas esperadas:

```text
ValidateQueryRequest
NormalizeTipo
NormalizePagination
ValidateFiltrosAgainstEstructura
NormalizeFiltro
NormalizeSort
BuildQueryModel
BuildUiColumns
BuildUiRows
BuildDynamicFieldProjection
BuildOperationalFields
BuildCellActions
BuildMenuActions
BuildDynamicTable
BuildEmptyTable
```

Responsabilidad:

- validar `idPlantilla`, `tipo`, `page`, `pageSize`, filtros y sort;
- consultar/reutilizar estructura de BE-01 para validar campos permitidos;
- construir columnas dinamicas desde la metadata visible/consultable de la plantilla;
- rechazar campos no visibles o no consultables;
- validar operadores permitidos por campo;
- validar rangos de fecha;
- construir modelo interno seguro para repository;
- construir `AppResponses<DynamicUiTableDto>`;
- construir columnas, filas, acciones y paginacion compatibles con `DynamicUiTableDto`;
- incluir en `UiRowDto.Values` los campos dinamicos visibles/consultables segun plantilla y los identificadores operativos necesarios para acciones;
- usar `ConsultaPreviaRadicadoErrorResponseFactory` para errores.

### Repository

Rutas:

```text
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs
```

Firmas publicas esperadas:

```csharp
Task<ConsultaPreviaRadicadoQueryResult> QueryRadicadosAsync(
    ConsultaPreviaRadicadoQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken)
```

Responsabilidad:

- usar `DapperCrudEngine + QueryOptions`;
- construir filtros parametrizados desde campos ya validados;
- no concatenar valores de usuario;
- no aceptar tabla, columna, alias SQL, order by, where ni SQL desde frontend;
- mapear nombres canonicos a columnas permitidas mediante whitelist dinamica derivada de BE-01 y de la plantilla/tipo consultado;
- proyectar unicamente columnas explicitas resueltas por metadata de plantilla mas campos operativos requeridos para acciones; no usar una lista fija global de campos de negocio;
- calcular `total` con consulta parametrizada equivalente;
- aplicar paginacion server-side;
- documentar cualquier `RawSelect` usado por necesidad de alias o expresiones;
- no devolver DTOs HTTP;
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
ConsultaPreviaRadicadoErrorResponseFactory.Repository
ConsultaPreviaRadicadoErrorResponseFactory.Unexpected
ConsultaPreviaRadicadoErrorResponseFactory.FromDescriptor
```

### DI

Ruta:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Extension method esperado:

```csharp
public static IServiceCollection AddConsultaPreviaRadicado(
    this IServiceCollection services,
    IConfiguration configuration)

builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddConsultaPreviaRadicado(builder.Configuration);
```

`Program.cs` solo puede contener la llamada de alto nivel al extension method. No registrar repositories, services, factories ni options sueltos directamente en `Program.cs`.

Registros minimos:

```text
IConsultaPreviaRadicadoService -> ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoQueryService -> ConsultaPreviaRadicadoQueryService
IConsultaPreviaRadicadoRepository -> ConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoErrorResponseFactory si aplica segun patron local
```

## DOCUMENTACION TECNICA

Crear o modificar la documentacion tecnica del ticket en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/ConsultaPrevia/Core/<SCRUM>-query-radicados-consulta-previa-apptable/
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

`03-Funciones.md` debe documentar funciones, parametros, retorno, errores funcionales, errores tecnicos, tablas/columnas relevantes, dependencias y pruebas que cubren cada funcion.

## CONTRATO DEL CONTROLLER

El controller debe:

- usar `[ApiController]`;
- usar `[Authorize]`;
- retornar `ActionResult<AppResponses<DynamicUiTableDto>>`;
- validar request;
- validar `idPlantilla > 0`;
- validar `tipo` en `entrante|saliente`;
- validar `page >= 1`;
- validar `pageSize` contra limite configurado;
- validar claim `defaulalias`;
- validar claim `usuarioid` para observabilidad;
- resolver `requestId`;
- delegar toda la logica al service/use case;
- delegar a service/use case;
- no contener SQL;
- no SQL;
- no acceder directo a repositories;
- no acceso directo a repositories;
- exponer Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

Codigos HTTP esperados:

- `200 OK`: consulta resuelta, incluso sin resultados.
- `400 BadRequest`: request invalido, filtro invalido, sort invalido, pagina invalida.
- `401 Unauthorized`: token ausente o invalido.
- `500 InternalServerError`: error tecnico sanitizado.

## CONTRATO

Request:

```ts
type ConsultaPreviaRadicadoQueryRequestDto = {
  idPlantilla: number;
  tipo: 'entrante' | 'saliente';
  filtros: ConsultaPreviaRadicadoFiltroDto[];
  search?: string | null;
  searchType?: number | null;
  page: number;
  pageSize: number;
  sortField?: string | null;
  sortDir?: 'ASC' | 'DESC' | 'asc' | 'desc' | null;
  sort?: ConsultaPreviaRadicadoSortDto | null;
  includeConfig?: boolean | null;
};

type ConsultaPreviaRadicadoFiltroDto = {
  nombreCanonico: string;
  nombreCampo?: string | null;
  operador: 'contains' | 'equals' | 'range';
  valor?: string | number | null;
  valorDesde?: string | null;
  valorHasta?: string | null;
};

type ConsultaPreviaRadicadoSortDto = {
  nombreCanonico: string;
  direction: 'asc' | 'desc';
};
```

Response:

```ts
type DynamicUiTableDto = {
  tableId: 'consultaPreviaRadicados';
  title: 'Consulta previa de radicados';
  columns: UiColumnDto[];
  rows: UiRowDto[];
  toolbarActions: UiActionDto[];
  bulkActions: UiActionDto[];
  rowActions: UiActionDto[];
  menuActions: UiActionDto[];
  cellActions: UiCellActionDto[];
  userClaims: string[];
  pagination: PaginationDto;
  sorting: SortingDto;
};

type PaginationDto = {
  page: number;
  pageSize: number;
  total: number;
};

type SortingDto = {
  sortField: string;
  sortDir: 'ASC' | 'DESC' | 'asc' | 'desc';
};

type UiRowDto = {
  id: string;
  values: Record<string, string | number | boolean | null | undefined> & {
    idRadicado: number;
    radicado: string;
    idPlantilla: number;
    tipo: 'entrante' | 'saliente';
    codigoBarras?: string | null;
    idExpedienteActual?: string | number | null;
    acciones?: null;
  };
  meta?: Record<string, unknown> | null;
};
```

`values` debe contener todas las columnas visibles/consultables resultantes de BE-01 para la plantilla/tipo consultado, usando `nombreCanonico` como key publica. Ejemplos frecuentes como `fechaRadicacion`, `remitente`, `destinatario`, `asunto`, `placa` o campos propios de la plantilla solo se incluyen si existen y estan configurados para esa plantilla.

La respuesta debe estar envuelta en:

```text
AppResponses<DynamicUiTableDto>
```

Errores publicos deben incluir `requestId`, `Code`, `UserMessage` y `metaStatus`.

## REGLAS FUNCIONALES

- `idPlantilla > 0` obligatorio.
- `tipo` solo acepta `entrante` o `saliente`.
- `page >= 1`.
- `pageSize` limitado por configuracion o maximo razonable.
- Filtros deben validarse contra la estructura de BE-01.
- No aceptar filtros de campos que no pertenezcan a la plantilla.
- No aceptar filtros de campos invisibles o no consultables.
- Fechas deben validarse como rango cuando `operador = range`.
- Si no hay filtros, permitir consulta inicial solo si el negocio lo aprueba; si no, retornar error funcional controlado.
- Retornar `DynamicUiTableDto.Pagination.Total` para paginacion.
- Retornar `DynamicUiTableDto.Rows=[]` con `success=true` cuando no haya coincidencias.
- Retornar siempre columna `acciones`, `CellActions` y las cuatro `MenuActions` requeridas aunque `Rows=[]`.
- El backend debe ignorar cualquier `nombreCampo` enviado por frontend si contradice el `nombreCanonico` validado.

## CAMPOS DINAMICOS, WHITELIST Y ORDENAMIENTO

El service/repository debe mapear `nombreCanonico` a columnas permitidas mediante whitelist generada desde la estructura de BE-01 y la metadata real de la plantilla/tipo consultado. La whitelist no puede ser una lista hardcoded global.

El legacy tiene listas `Campos_estaticos`, pero en el backend moderno no deben migrarse como columnas visibles globales. Deben traducirse asi:

- campos de identidad/acciones: viajan en `Values` o `Meta` aunque no sean visibles;
- campos canonicos frecuentes: solo se devuelven como columnas si BE-01 y la metadata de plantilla/tipo los resuelven como visibles/consultables;
- campos dinamicos propios de plantilla: se proyectan desde `detalle_plantilla_radicado` y no desde arrays hardcoded;
- campos de ubicacion (`pais`, `departamento`, `municipio`/`ciudad`): solo existen si la configuracion moderna de ubicacion y la plantilla/tipo los habilitan; no son columnas obligatorias globales.

Campos operativos base que pueden existir como aliases canonicos si la metadata los resuelve:

```text
radicado
codigoBarras
fechaRadicacion
remitente
destinatario
cargoDestinatario
areaDestinatario
asunto
expedienteRelacionado
descripcionTramite
identificacionRemitente
citaRadicado
fechaLimiteRespuesta
tipoPoblacion
tipoRecepcion
codigoCliente
placa
```

Reglas:

- La fuente de verdad para columnas de negocio es BE-01: campos visibles, consultables, orden, etiqueta, tipoDato, sortable/filterable.
- Los aliases anteriores son nombres canonicos recomendados para campos frecuentes, no obligan a que todas las plantillas los tengan.
- `Estado_Campo`/visibilidad debe excluir campos no visibles de columnas, filtros, sort y validaciones de consulta.
- `Campo_rad_interno`, `Campo_rad_externo` y `Campo_rad_simple` deben aplicarse segun el tipo de plantilla/radicacion solicitado antes de proyectar columnas.
- `Campo_Obligatorio` no convierte un campo invisible/no consultable en filtro requerido ni en columna visible.
- Si una plantilla define campos dinamicos adicionales, el backend debe crear `UiColumnDto` y `UiRowDto.Values[nombreCanonico]` para esos campos si son visibles/consultables.
- Si una plantilla no tiene un campo frecuente, no devolver columna vacia artificial salvo que sea campo operativo requerido por acciones.
- `idRadicado`, `radicado`, `idPlantilla`, `tipo`, `codigoBarras` e `idExpedienteActual` son campos operativos para acciones; deben viajar en `Values` o `Meta` cuando existan, pero no deben forzar columnas visibles.
- Sort y filtros solo pueden apuntar a campos presentes en la whitelist dinamica de la plantilla.

No usar en codigo productivo nombres como `GridView_val_radicacion`, `pagination-ys`, `Sort$`, `Page$`, `Button_consulta_val_radicacion`, `Hidden_resultado_consulta_previa` o `REE_*`.

## REPOSITORY Y DATOS

El repository debe:

- usar `DapperCrudEngine + QueryOptions`;
- construir filtros parametrizados a partir de campos validados;
- no concatenar valores de usuario;
- no aceptar tabla, columna, order by ni where desde frontend;
- mapear nombres canonicos a columnas permitidas mediante whitelist dinamica derivada de BE-01;
- proyectar columnas explicitas de la plantilla/tipo, no una lista fija de columnas globales;
- calcular `total` con consulta parametrizada equivalente;
- documentar cualquier `RawSelect` usado por necesidad de alias o expresiones.

## PATRON DE ERRORES

Implementar y usar el patron enterprise completo:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
ConsultaPreviaRadicadoErrorCatalog
ConsultaPreviaRadicadoErrorDescriptor
ConsultaPreviaRadicadoErrorResponseFactory
Sanitizacion de errores publicos
Tests del catalogo/factory
```

Codigos funcionales minimos:

```text
CONSULTA_PREVIA_QUERY_REQUEST_INVALIDO
CONSULTA_PREVIA_QUERY_ID_PLANTILLA_INVALIDO
CONSULTA_PREVIA_QUERY_TIPO_INVALIDO
CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO
CONSULTA_PREVIA_QUERY_CAMPO_NO_VISIBLE
CONSULTA_PREVIA_QUERY_OPERADOR_INVALIDO
CONSULTA_PREVIA_QUERY_FECHA_INVALIDA
CONSULTA_PREVIA_QUERY_PAGE_SIZE_INVALIDO
CONSULTA_PREVIA_QUERY_SORT_INVALIDO
CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED
CONSULTA_PREVIA_QUERY_REPOSITORY_ERROR
CONSULTA_PREVIA_QUERY_UNEXPECTED
```

No exponer excepciones internas, SQL, nombres de tabla sensibles, rutas fisicas, connection strings ni payloads internos en mensajes publicos.

## OBSERVABILIDAD Y SANITIZACION

Agregar logs estructurados con:

```text
requestId
usuarioId
defaultDbAlias
idPlantilla
tipo
page
pageSize
cantidadFiltros
sortField
fase/stage
durationMs
errorCode
metaStatus
total
rowsCount
```

Prohibido registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
rutas fisicas
valores completos de identificacion personal
```

Los logs deben diagnosticar validacion, normalizacion, construccion de QueryOptions, consulta, conteo total y errores sin filtrar datos sensibles.

## PRUEBAS OBLIGATORIAS

Cubrir con pruebas build, unit y focal:

- request valido con un filtro texto;
- request valido con rango de fecha;
- request valido con campo dinamico propio de la plantilla;
- campo no permitido;
- campo invisible rechazado si BE-01 lo marca no visible;
- campo visible/consultable dinamico aparece en `columns` y `rows.values`;
- campo frecuente ausente en la plantilla no se devuelve como columna artificial;
- operador invalido;
- page/pageSize invalidos;
- sin resultados retorna `data.rows=[]`, `data.pagination.total=0`, `success=true` y conserva columnas/acciones;
- total correcto;
- ordenamiento permitido;
- ordenamiento no permitido;
- response contiene `DynamicUiTableDto` con `columns`, `rows`, `pagination`, `sorting`, `cellActions`, `menuActions` y `userClaims`;
- response contiene columna `acciones` con `isActionColumn=true`, `pinned=right`, `sortable=false`, `filterable=false`;
- `CellActions` contiene `acciones_consulta_previa` apuntando a `BehaviorConfig.menuItems`;
- `MenuActions` contiene exactamente `detalle_radicado`, `copiar_datos_radicado`, `anexar_expediente`, `relacionar_radicado` sin duplicados;
- cada accion declara `PayloadFields` para `idRadicado`, `radicado`, `idPlantilla`, `tipo` y `codigoBarras`;
- repository usa `QueryOptions` y parametros;
- repository no acepta tabla, columna, alias, SQL ni order by desde request;
- repository construye proyeccion desde metadata BE-01 y no desde lista hardcoded global;
- controller sin repository directo;
- contrato `AppResponses<DynamicUiTableDto>`;
- Swagger/OpenAPI;
- DI modular;
- `ConsultaPreviaRadicadoErrorCatalog` tiene codigos unicos y descriptores completos;
- `ConsultaPreviaRadicadoErrorResponseFactory` sanitiza SQL, paths, tokens, passwords y stack traces;
- controller devuelve error catalogado cuando falta `defaulalias`.

Comandos minimos a ejecutar y reportar en `05-Pruebas.md`:

```text
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" # unit/focal
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
```

## PRUEBA E2E REAL OBLIGATORIA

Por ser API nueva consumida por frontend de radicacion y por manejar filtros dinamicos, debe quedar prueba E2E real en:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js
```

La prueba debe ejecutarse contra API real con JWT real o fixture de autenticacion real del agente E2E. No basta mockear controller/service.

Variables sugeridas:

```text
RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E=1
CONSULTA_PREVIA_BASE_URL=http://localhost:5000
CONSULTA_PREVIA_ID_PLANTILLA=<idPlantilla real con campos configurados>
CONSULTA_PREVIA_TIPO=entrante
CONSULTA_PREVIA_FILTRO_CAMPO=radicado
CONSULTA_PREVIA_FILTRO_VALOR=<valor real o prefijo controlado>
```

Comando esperado:

```text
npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoQuery.live.e2e.test.js
```

Escenarios E2E obligatorios:

- `200 OK` con `success=true` para request real valido;
- response contiene `data.columns[]`, `data.rows[]`, `data.pagination.total`, `data.pagination.page`, `data.pagination.pageSize`, `data.sorting`;
- `rows` puede ser vacio, pero el contrato, columnas, acciones y paginacion deben ser coherentes;
- response contiene columna `acciones`;
- response contiene `cellActions` para `acciones_consulta_previa`;
- response contiene `menuActions` con `detalle_radicado`, `copiar_datos_radicado`, `anexar_expediente`, `relacionar_radicado`;
- al menos una fila real contiene en `values` o `meta` los campos operativos requeridos para acciones: `idRadicado`, `radicado`, `idPlantilla`, `tipo` y `codigoBarras` cuando exista en la fuente;
- si la plantilla tiene un campo dinamico visible/consultable configurado para la prueba, ese campo aparece como `column` y como key en `row.values`;
- filtro por texto retorna contrato estable;
- rango de fecha valido retorna contrato estable si existe campo fecha configurado;
- campo no permitido retorna `400` con codigo `CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO`;
- `pageSize` invalido retorna `400` con codigo `CONSULTA_PREVIA_QUERY_PAGE_SIZE_INVALIDO`;
- sort no permitido retorna `400` con codigo `CONSULTA_PREVIA_QUERY_SORT_INVALIDO`;
- si falta token, retorna `401`;
- si falta `defaulalias`, retorna error catalogado y sanitizado;
- no aparece `GridView`, `UpdatePanel`, `Hidden`, `Button_`, `REE_`, `FindControl`, `__doPostBack` ni HTML WebForms en payload;
- no aparece SQL, tabla fisica, ruta fisica ni connection string en payload o errores.

Evidencia obligatoria:

```text
Tools/e2e-agent/reports/consulta-previa-radicado-query/evidence-<timestamp>.json
```

La evidencia debe incluir:

```text
endpoint
baseUrl
idPlantilla
tipo
statusCode
success
page
pageSize
total
rowsCount
columnsCount
cellActionsCount
menuActions
filtrosProbados
sortProbado
requestId
resultadoValidacionesNegativas
```

Si no existe ambiente para E2E real, no marcar el ticket como cerrado. Debe quedar en `05-Pruebas.md`:

- razon tecnica concreta;
- comandos intentados;
- evidencia del fallo de ambiente;
- riesgo residual;
- plan de reejecucion.

## CRITERIOS DE ACEPTACION

- Existe endpoint `POST /api/radicacion/consulta-previa/query`.
- Es compatible con tabla paginada del frontend.
- Retorna `AppResponses<DynamicUiTableDto>` compatible con `useDynamicUiTableQuery`.
- No arrastra paginacion ni postbacks WebForms.
- No permite inyeccion por filtros, columnas u ordenamiento.
- Retorna `Rows`, `Columns`, `Pagination.Total`, `Pagination.Page`, `Pagination.PageSize` y `Sorting`.
- Retorna columna `acciones`, `CellActions` y `MenuActions` con las cuatro acciones: detalle, copiar datos, anexar a expediente y relacionar radicado.
- Retorna columnas y valores dinamicos derivados de la metadata de plantilla/tipo, no una lista hardcoded global.
- No inventa columnas frecuentes que no esten configuradas en la plantilla.
- Retorna errores con `requestId`, `Code`, `UserMessage` y `metaStatus`.
- Repository usa acceso parametrizado con `DapperCrudEngine + QueryOptions`.
- Documentacion tecnica queda creada o modificada con contratos, funciones, pruebas, observabilidad y diagramas.
- DI queda modular y `Program.cs` solo invoca `AddConsultaPreviaRadicado(builder.Configuration)`.
- `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` quedan completos para consumo frontend.

## RESTRICCIONES CRITICAS

- No crear endpoint paralelo de consulta historica.
- No recibir SQL, tabla, columna ni alias desde frontend.
- No concatenar SQL.
- No devolver HTML.
- No omitir `AppResponses<T>`.
- No omitir `ErrorDescriptor`, `ErrorResponseFactory` ni Sanitizacion.
- No omitir Swagger/OpenAPI.
- No omitir documentacion tecnica ni diagramas cuando se cree o modifique API.
- No migrar `GridView`, `UpdatePanel`, `Hidden`, `Button_*`, `REE_*`, `FindControl`, postbacks ni SQL concatenado.

## ENTREGABLE FINAL

El agente implementador debe entregar:

- listado de archivos creados/modificados por repo;
- resumen de cambios tecnicos;
- contrato del endpoint `POST /api/radicacion/consulta-previa/query`;
- detalle de DTOs, `DynamicUiTableDto`, columnas, filas, acciones, services, repositories, errores y DI implementados;
- evidencia de build, pruebas unit/focal y E2E real;
- ruta de documentacion tecnica creada o modificada;
- riesgos residuales y decisiones tomadas;
- confirmacion explicita de que no se migraron `GridView`, `UpdatePanel`, `Hidden`, `Button_*`, `REE_*`, `FindControl`, postbacks ni SQL concatenado.
