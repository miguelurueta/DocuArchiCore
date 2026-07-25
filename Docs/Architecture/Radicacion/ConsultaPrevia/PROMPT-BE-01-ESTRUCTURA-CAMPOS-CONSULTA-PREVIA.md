# PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado
# BE-01 - Estructura dinamica de campos consultables

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa la API REST que entrega los campos consultables de `ConsultaPreviaRadicado`, respetando Controller -> Service -> Repository, `AppResponses<T>`, seguridad por claims, `DapperCrudEngine`, `QueryOptions`, ErrorCatalog, Swagger/OpenAPI y documentacion enterprise.

## CONTEXTO ARQUITECTONICO

Este prompt migra la capacidad legacy de construir los campos de busqueda del panel `Panel_Val_Radicacion` dentro de radicacion.

Contexto obligatorio:

```text
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\README.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\consulta-previa-radicacion-ui.html
```

Evidencia legacy:

```text
Panel_Val_Radicacion
_ValidacionConsulta_val_radicacion
Button_consulta_val_radicacion
Button_lipiar_val_radicacion
Hidden_resultado_consulta_previa
```

Campos legacy observados:

```text
CONSECUTIVO RADICADO
CODIGO BARRAS
FECHA RADICACION
REMITENTE
DESTINATARIO
CARGO DESTINATARIO
AREA DESTINATARIO
ASUNTO
EXPEDIENTE RELACIONADO
DESCRIPCION TRAMITE
IDENTIFICACION REMITENTE
CITARADICADO
FECHALIMITERESPUESTA
Tipo de Poblacion
Tipo de Recepcion
CODIGOCLIENTE
CAMPO PLACA
```

No migrar tabla HTML, ids `REE_*`, eventos `onkeypress`, validaciones JS legacy ni calendario WebForms.

## OBJETIVO

Crear API para entregar al frontend la estructura dinamica de campos consultables por plantilla de radicacion.

Endpoint objetivo:

```text
GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo=entrante|saliente
```

Debe retornar metadata suficiente para que React renderice filtros dinamicos sin hardcodear campos.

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
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/IConsultaPreviaRadicadoEstructuraService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs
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
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoDependencyInjectionTests.cs
```

E2E real:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoEstructura.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-estructura/
```

## INVENTARIO EXPLICITO DE CLASES Y FUNCIONES

El agente implementador debe crear o actualizar estas piezas concretas. No basta crear archivos vacios ni clases sin cobertura.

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
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/
```

`Errors/` queda reservado para catalogo, descriptor y factory de errores. Prohibido crear archivos `.cs` directamente en `MiApp.Services/Service/Radicacion/ConsultaPrevia/`. No crear helpers, validadores, mappers ni servicios especificos en la raiz. Si se necesita mapping o validacion dedicada, crear `Mapping/` o `Validation/` y documentarlo.

### Controller

Ruta:

```text
DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
```

Clase:

```text
ConsultaPreviaRadicadoController
```

Accion publica esperada:

```csharp
Task<ActionResult<AppResponses<ConsultaPreviaRadicadoEstructuraDto>>> GetEstructuraAsync(
    long idPlantilla,
    string tipo,
    CancellationToken cancellationToken)
```

Responsabilidad:

- validar route/query params;
- validar claims `defaulalias` y `usuarioid`;
- resolver `requestId`;
- iniciar observabilidad;
- delegar a `IConsultaPreviaRadicadoService`;
- mapear `AppResponses<T>` a status HTTP sin exponer errores internos.

### DTOs

Ruta:

```text
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
```

DTOs publicos obligatorios:

```text
ConsultaPreviaRadicadoEstructuraDto
ConsultaPreviaRadicadoCampoDto
ConsultaPreviaRadicadoSelectOptionDto
ConsultaPreviaRadicadoLimitsDto
```

Campos esperados:

```text
ConsultaPreviaRadicadoEstructuraDto.IdPlantilla
ConsultaPreviaRadicadoEstructuraDto.NombrePlantilla
ConsultaPreviaRadicadoEstructuraDto.Tipo
ConsultaPreviaRadicadoEstructuraDto.Campos
ConsultaPreviaRadicadoEstructuraDto.Limits
ConsultaPreviaRadicadoCampoDto.NombreCampo
ConsultaPreviaRadicadoCampoDto.NombreCanonico
ConsultaPreviaRadicadoCampoDto.Etiqueta
ConsultaPreviaRadicadoCampoDto.TipoDato
ConsultaPreviaRadicadoCampoDto.Operador
ConsultaPreviaRadicadoCampoDto.Orden
ConsultaPreviaRadicadoCampoDto.Visible
ConsultaPreviaRadicadoCampoDto.Requerido
ConsultaPreviaRadicadoCampoDto.PermiteRango
ConsultaPreviaRadicadoCampoDto.LongitudMaxima
ConsultaPreviaRadicadoCampoDto.Opciones
```

Regla:

- `Campos`, `Opciones` y colecciones similares deben retornar arrays vacios, no `null`.
- No incluir ids WebForms ni nombres de controles legacy como contrato publico.

### Models internos

Ruta:

```text
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
```

Modelos esperados:

```text
ConsultaPreviaRadicadoCampoMetadata
ConsultaPreviaRadicadoEstructuraQuery
ConsultaPreviaRadicadoCampoNormalizado
```

Responsabilidad:

- transportar metadata interna desde repository a service;
- separar modelos internos de DTOs publicos;
- evitar que el repository dependa del contrato HTTP.

### Service

Rutas:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/IConsultaPreviaRadicadoEstructuraService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs
```

Firma publica esperada en la fachada:

```csharp
Task<AppResponses<ConsultaPreviaRadicadoEstructuraDto>> GetEstructuraAsync(
    long idPlantilla,
    string tipo,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken)
```

Firma publica esperada en el servicio especifico:

```csharp
Task<AppResponses<ConsultaPreviaRadicadoEstructuraDto>> GetEstructuraAsync(
    long idPlantilla,
    string tipo,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken)
```

Regla:

- `ConsultaPreviaRadicadoService` es fachada y delega a `IConsultaPreviaRadicadoEstructuraService`.
- `ConsultaPreviaRadicadoEstructuraService` contiene las reglas de estructura de campos.
- No duplicar validaciones entre fachada y servicio especifico; la fachada solo coordina.

Funciones privadas o internas esperadas:

```text
NormalizeTipo
ValidateEstructuraRequest
NormalizeCampoLegacy
MapToDto
BuildEmptyOrNotConfiguredResponse
```

Responsabilidad:

- aplicar validaciones funcionales;
- normalizar `tipo`;
- normalizar nombres legacy a `nombreCanonico`;
- decidir `tipoDato`, `operador`, `visible`, `requerido`, `permiteRango`;
- llamar repository;
- construir `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`;
- usar `ConsultaPreviaRadicadoErrorResponseFactory` para errores.

### Repository

Rutas:

```text
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs
```

Firma publica esperada:

```csharp
Task<IReadOnlyList<ConsultaPreviaRadicadoCampoMetadata>> GetCamposEstructuraAsync(
    ConsultaPreviaRadicadoEstructuraQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken)
```

Responsabilidad:

- usar `DapperCrudEngine + QueryOptions`;
- proyectar columnas explicitas;
- parametrizar `idPlantilla` y `tipo`;
- no recibir tabla/columna/orderBy/where desde frontend;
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
```

Extension method esperado:

```csharp
public static IServiceCollection AddConsultaPreviaRadicado(
    this IServiceCollection services,
    IConfiguration configuration)
```

Registros minimos:

```text
IConsultaPreviaRadicadoService -> ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoEstructuraService -> ConsultaPreviaRadicadoEstructuraService
IConsultaPreviaRadicadoRepository -> ConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoErrorResponseFactory si aplica segun patron local
```

## RUTA OBLIGATORIA DE DOCUMENTACION TECNICA

Crear o actualizar la documentacion tecnica del ticket en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/ConsultaPrevia/Core/<SCRUM>-estructura-campos-consulta-previa/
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

`03-Funciones.md` debe documentar funciones, parametros, retorno, errores funcionales, errores tecnicos y dependencias.

## CONTRATO DEL CONTROLLER

El controller debe:

- usar `[ApiController]`;
- usar `[Authorize]`;
- retornar `ActionResult<AppResponses<ConsultaPreviaRadicadoEstructuraDto>>`;
- validar `idPlantilla > 0`;
- validar claim `defaulalias` cuando el acceso a datos lo requiera;
- validar claim `usuarioid` para observabilidad y trazabilidad cuando exista en el JWT;
- resolver `requestId` desde `HttpContext.TraceIdentifier`;
- delegar toda la logica al service/use case;
- delegar a service/use case;
- no contener SQL;
- no SQL;
- no acceder directo a repositories;
- no acceso directo a repositories;
- no instanciar servicios manualmente;
- no construir respuestas de negocio fuera del patron `AppResponses<T>` y del factory de errores;
- exponer Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

Codigos HTTP esperados:

- `200 OK`: estructura resuelta.
- `400 BadRequest`: plantilla invalida o tipo invalido.
- `401 Unauthorized`: token ausente o invalido.
- `500 InternalServerError`: error tecnico sanitizado.

## CONTRATO

Response:

```ts
type ConsultaPreviaRadicadoEstructuraDto = {
  idPlantilla: number;
  nombrePlantilla: string;
  tipo: 'entrante' | 'saliente';
  campos: ConsultaPreviaRadicadoCampoDto[];
};

type ConsultaPreviaRadicadoCampoDto = {
  nombreCampo: string;
  nombreCanonico: string;
  etiqueta: string;
  tipoDato: 'text' | 'date' | 'number' | 'select';
  operador: 'contains' | 'equals' | 'range';
  orden: number;
  visible: boolean;
  requerido: boolean;
  permiteRango: boolean;
  longitudMaxima?: number | null;
  opciones: ConsultaPreviaRadicadoSelectOptionDto[];
};

type ConsultaPreviaRadicadoSelectOptionDto = {
  value: string;
  label: string;
};

type ConsultaPreviaRadicadoLimitsDto = {
  maxCampos: number;
  truncated: boolean;
};
```

La respuesta debe estar envuelta en:

```text
AppResponses<ConsultaPreviaRadicadoEstructuraDto>
```

## NORMALIZACION DE NOMBRES

El backend debe exponer nombres canonicos modernos:

```text
CONSECUTIVO_RADICADO -> radicado
CODIGO_BARRAS -> codigoBarras
FECHA_RADICACION -> fechaRadicacion
REMITENTE -> remitente
DESTINATARIO -> destinatario
CARGO_DESTINATARIO -> cargoDestinatario
AREA_DESTINATARIO -> areaDestinatario
ASUNTO -> asunto
EXPEDIENTE_RELACIONADO -> expedienteRelacionado
DESCRIPCION_TRAMITE -> descripcionTramite
IDENTIFICACION_REMITENTE -> identificacionRemitente
CITARADICADO -> citaRadicado
FECHALIMITERESPUESTA -> fechaLimiteRespuesta
Tipo_de_Poblacion -> tipoPoblacion
Tipo_de_Recepcion -> tipoRecepcion
CODIGOCLIENTE -> codigoCliente
CAMPO_PLACA -> placa
```

Preservar `nombreCampo` legacy cuando sea necesario para consultar datos, pero el contrato publico debe usar `nombreCanonico` para frontend.

## REPOSITORY Y DATOS

El repository debe:

- usar `DapperCrudEngine` y `QueryOptions`;
- consultar metadata de plantilla desde fuentes modernas existentes si ya estan disponibles;
- no aceptar tabla, columna ni SQL desde frontend;
- parametrizar `idPlantilla` y `tipo`;
- proyectar columnas explicitas;
- ordenar por configuracion de plantilla;
- devolver lista vacia controlada si no hay campos configurados.

## INYECCION DE DEPENDENCIAS

La DI debe implementarse mediante extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
```

Nombre esperado:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddConsultaPreviaRadicado(builder.Configuration);
```

`Program.cs` solo puede contener la llamada de alto nivel al extension method. No registrar repositories, services, factories ni options sueltos directamente en `Program.cs`.

## PATRON DE ERRORES

Implementar y usar el patron enterprise completo:

```text
ConsultaPreviaRadicadoErrorCatalog
ConsultaPreviaRadicadoErrorDescriptor
ConsultaPreviaRadicadoErrorResponseFactory
Sanitizacion de errores publicos
Tests del catalogo/factory
```

Codigos funcionales minimos:

```text
CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO
CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO
CONSULTA_PREVIA_ESTRUCTURA_NO_CONFIGURADA
CONSULTA_PREVIA_ESTRUCTURA_CLAIM_REQUIRED
CONSULTA_PREVIA_ESTRUCTURA_REPOSITORY_ERROR
CONSULTA_PREVIA_ESTRUCTURA_UNEXPECTED
```

Errores publicos con `requestId`, `Code`, `UserMessage` y `metaStatus`.

No exponer excepciones internas, SQL, nombres de tabla sensibles, rutas fisicas, connection strings ni payloads internos en mensajes publicos.

## OBSERVABILIDAD Y SANITIZACION

Agregar logs estructurados con:

```text
requestId
usuarioId
defaultDbAlias
idPlantilla
tipo
fase/stage
durationMs
errorCode
metaStatus
cantidadCampos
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

Los logs deben servir para diagnosticar validacion, consulta de metadata, mapeo y errores sin filtrar datos sensibles.

## PRUEBAS OBLIGATORIAS

Cubrir:

- `idPlantilla <= 0`;
- tipo invalido;
- estructura entrante exitosa;
- estructura sin campos retorna error funcional o lista vacia documentada;
- normalizacion de nombres legacy a canonicos;
- controller sin repository directo;
- repository con `QueryOptions`;
- contrato `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`;
- DI modular;
- Swagger/OpenAPI.
- `ConsultaPreviaRadicadoErrorCatalog` tiene codigos unicos y descriptores completos;
- `ConsultaPreviaRadicadoErrorResponseFactory` sanitiza SQL, paths, tokens, passwords y stack traces;
- `ConsultaPreviaRadicadoService` retorna arrays vacios y no `null`;
- `ConsultaPreviaRadicadoService` no devuelve campos invisibles como requeridos para frontend si la metadata los marca no visibles;
- `ConsultaPreviaRadicadoRepository` no acepta tabla, columna, alias, SQL ni order by desde request;
- `ConsultaPreviaRadicadoController` devuelve `400` para tipo invalido con codigo funcional;
- `ConsultaPreviaRadicadoController` devuelve error catalogado cuando falta `defaulalias`;
- `ConsultaPreviaRadicadoDependencyInjectionTests` valida que el extension method registre service, repository y factory.

Comandos minimos a ejecutar y reportar en `05-Pruebas.md`:

```text
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" # unit/focal
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
```

## PRUEBA E2E REAL OBLIGATORIA

Por ser API nueva consumida por frontend de radicacion, debe quedar prueba E2E real en:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoEstructura.live.e2e.test.js
```

La prueba debe ejecutarse contra API real con JWT real o fixture de autenticacion real del agente E2E. No basta mockear controller/service.

Variables sugeridas:

```text
RUN_CONSULTA_PREVIA_ESTRUCTURA_LIVE_E2E=1
CONSULTA_PREVIA_BASE_URL=http://localhost:5000
CONSULTA_PREVIA_ID_PLANTILLA=<idPlantilla real con campos configurados>
CONSULTA_PREVIA_TIPO=entrante
```

Comando esperado:

```text
npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoEstructura.live.e2e.test.js
```

Escenarios E2E obligatorios:

- `200 OK` con `success=true` para plantilla real configurada;
- response contiene `data.idPlantilla`, `data.tipo`, `data.campos[]`;
- cada campo contiene `nombreCanonico`, `etiqueta`, `tipoDato`, `operador`, `visible`, `requerido`, `permiteRango`;
- no aparece `GridView`, `UpdatePanel`, `Hidden`, `Button_`, `REE_`, `FindControl`, `__doPostBack` ni HTML WebForms en el payload;
- no aparece SQL, tabla fisica, ruta fisica ni connection string en payload o errores;
- `idPlantilla <= 0` retorna `400` con codigo `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO`;
- `tipo` invalido retorna `400` con codigo `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO`;
- si falta token, retorna `401`;
- si falta `defaulalias`, retorna error catalogado y sanitizado.

Evidencia obligatoria:

```text
Tools/e2e-agent/reports/consulta-previa-radicado-estructura/evidence-<timestamp>.json
```

La evidencia debe incluir:

```text
endpoint
baseUrl
idPlantilla
tipo
statusCode
success
cantidadCampos
nombresCanonicos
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

- Existe endpoint de estructura.
- Retorna campos consultables normalizados.
- No expone ids HTML ni nombres de controles legacy.
- No hay SQL en controller.
- Repository usa acceso parametrizado.
- Errores estan sanitizados.
- Documentacion tecnica queda creada o actualizada.
- DI queda modular y `Program.cs` solo invoca `AddConsultaPreviaRadicado(builder.Configuration)`.
- `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` quedan actualizados con request, response, errores y notas de consumo frontend.

## RESTRICCIONES CRITICAS

- No crear una pantalla backend de consulta historica.
- No migrar `GridView`, `UpdatePanel`, `Hidden`, `Button_*`, `REE_*` ni WebForms.
- No hardcodear todos los campos en controller.
- No recibir columnas desde frontend.
- No omitir `AppResponses<T>`.
- No omitir `ErrorDescriptor`, `ErrorResponseFactory` ni sanitizacion.
- No omitir documentacion tecnica ni diagramas cuando se cree o modifique API.

## ENTREGABLE FINAL

El agente implementador debe entregar:

- listado de archivos creados/modificados por repo;
- resumen de cambios tecnicos;
- contrato del endpoint `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo=entrante|saliente`;
- evidencia de build y pruebas ejecutadas;
- ruta de documentacion tecnica creada o actualizada;
- riesgos residuales y decisiones tomadas;
- confirmacion explicita de que no se migraron `GridView`, `UpdatePanel`, `Hidden`, `Button_*`, `REE_*`, `FindControl`, postbacks ni SQL concatenado.
