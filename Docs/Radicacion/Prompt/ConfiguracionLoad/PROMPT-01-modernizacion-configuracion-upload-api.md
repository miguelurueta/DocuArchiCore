# PROMPT ARQUITECTONICO - MODERNIZACION API CONFIGURACION UPLOAD

# RADICACION / GESTOR DOCUMENTAL - ConfiguracionUpload

# Enterprise update - DTO publico + contrato estable + E2E real con retorno

## ROL ESPERADO

Actua como arquitecto senior backend .NET/C# y agente implementador enterprise para DocuArchi.

Debes trabajar sobre un sistema legacy migrado parcialmente a arquitectura por capas. Tu responsabilidad es modernizar una API antigua con cambios minimos, seguros y verificables, preservando compatibilidad funcional con el frontend actual.

Antes de modificar codigo debes leer el contexto real del repo. No asumas nombres de clases, namespaces, rutas, contratos ni convenciones si ya existen en:

- `DocuArchi.Api`
- `MiApp.DTOs`
- `MiApp.Models`
- `MiApp.Services`
- `MiApp.Repository`
- `DocuArchiCore/tests`
- `Tools/e2e-agent`

Usa los patrones mas recientes del repo como referencia, especialmente APIs bajo `api/gestor-documental/*` que usan:

- `[ApiController]`
- `[Authorize]`
- `AppResponses<T>`
- DTOs publicos
- `ProducesResponseType`
- validacion de claims
- logging estructurado cuando aplique
- pruebas unitarias, contract y E2E real
- documentacion tecnica con impacto frontend

Este trabajo es un FIX/actualizacion sobre una API existente. Si es FIX, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## CONTEXTO

Existe una integracion frontend/backend para consultar configuracion de upload por proceso.

El frontend envia exactamente:

```http
GET /DocuArchiApi/api/gestor-documental/configuracion-upload?nameProceso=CORRESPO
Authorization: Bearer <token>
```

En Axios:

```ts
clienteApi.get("/api/gestor-documental/configuracion-upload", {
  params: {
    nameProceso: "CORRESPO",
  },
  signal,
});
```

No se envia body.

Parametros enviados:

| Campo | Ubicacion | Valor | Obligatorio |
| --- | --- | --- | --- |
| `nameProceso` | Query string | `CORRESPO` | Si |

El JWT real contiene:

```text
defaulalias = DA
```

En el servidor publicado se valido:

```text
C:\inetpub\DocuArchiApi
```

Tambien se valido:

- La ruta `/api/gestor-documental/configuracion-upload` existe.
- El alias `DA` apunta a la BD `docuarchi`.
- La tabla `ra_config_upload_gestion` existe.
- La fila `CORRESPO` existe con datos correctos.

Datos reales esperados:

```text
ID_CONFIG_UPLOAD_GESTION = 3
EXTENSION_UPLOAD = .PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX
LENG_UPLOAD = 600000000
NAME_PROCESO = CORRESPO
ESTADO_PROCESO = 1
```

Respuesta actual defectuosa:

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdConfigUploadGestion": null,
      "ExtensionUpload": null,
      "LengUpload": null,
      "NameProceso": null,
      "EstadoProceso": null
    }
  ],
  "meta": null,
  "errors": []
}
```

Diagnostico tecnico:

- El frontend envia correctamente el request.
- El token contiene el claim requerido.
- El alias resuelve BD correctamente.
- La tabla y la fila existen.
- El backend encuentra una fila, porque `data` trae un elemento.
- El fallo esta en backend, en el mapeo/proyeccion hacia el contrato de salida.
- La API antigua usa `RaConfiguracionUploadModel`, un modelo de persistencia, como contrato publico.
- El uso de `SELECT *` o de columnas con nombres `UPPER_SNAKE_CASE` puede no mapear automaticamente hacia propiedades PascalCase.

Endpoint y piezas candidatas:

```text
DocuArchi.Api/Controllers/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadController.cs
MiApp.Services/Service/GestorDocumental/ConfiguracionUpload/ServiceSolicitaEstructuraConfiguracionUpload.cs
MiApp.Repository/Repositorio/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadNameProcesoRepository.cs
MiApp.Models/Models/GestorDocumental/ConfiguracionUpload/RaConfiguracionUploadModel.cs
tests/TramiteDiasVencimiento.Tests/SolicitaEstructuraConfiguracionUploadControllerTests.cs
tests/TramiteDiasVencimiento.Tests/SolicitaEstructuraConfiguracionUploadNameProcesoRepositoryTests.cs
Tools/e2e-agent/test/
```

La API es antigua frente al estandar reciente. Cumple parcialmente:

- Tiene `[ApiController]`.
- Usa ruta kebab-case.
- Usa `GET` con query string.
- Devuelve `AppResponses<T>`.
- Valida `defaulalias`.

No cumple completamente:

- Falta `[Authorize]`.
- Expone un `Model` de tabla como contrato publico.
- Falta DTO publico.
- Falta `ProducesResponseType`.
- Valida claim solo con `ClaimValue == null` en vez de `string.IsNullOrWhiteSpace`.
- No tiene trazabilidad con `TraceIdentifier`.
- No tiene `ILogger` ni logs estructurados.
- Service y repository tambien propagan el modelo de persistencia.
- La validacion no llena `meta`.
- No existe E2E real especifico que pruebe este endpoint con retorno poblado.

## OBJETIVO

Modernizar la API antigua de configuracion de upload para que cumpla el estandar de APIs recientes del repo, preserve el contrato funcional del frontend y corrija definitivamente el problema de propiedades en `null`.

El resultado debe garantizar que este request real:

```http
GET /DocuArchiApi/api/gestor-documental/configuracion-upload?nameProceso=CORRESPO
Authorization: Bearer <token>
```

retorne:

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdConfigUploadGestion": 3,
      "ExtensionUpload": ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
      "LengUpload": 600000000,
      "NameProceso": "CORRESPO",
      "EstadoProceso": 1
    }
  ],
  "meta": null,
  "errors": []
}
```

Tambien debe entregar una prueba E2E real con retorno, persistiendo evidencia del response real y validando que ningun campo requerido venga `null`.

## ALCANCE

Incluye:

- Modernizar controller.
- Introducir DTO publico de respuesta.
- Ajustar service para retornar DTO publico.
- Ajustar repository para proyectar columnas con aliases explicitos.
- Mantener uso de `DapperCrudEngine + QueryOptions`.
- Agregar o ajustar DI solo si el repo lo requiere.
- Agregar pruebas unitarias y contract.
- Crear prueba E2E real en `Tools/e2e-agent`.
- Documentar contrato, impacto frontend y evidencia de pruebas.

No incluye:

- Cambiar el request del frontend.
- Cambiar la ruta publica.
- Cambiar el nombre del query param `nameProceso`.
- Crear una API paralela.
- Migrar todo el modulo de configuracion.
- Refactor amplio de `DapperCrudEngine`.
- Cambiar la tabla `ra_config_upload_gestion`.
- Cambiar autenticacion JWT global.
- Tocar IIS o publicar en `C:\inetpub\DocuArchiApi` salvo que el usuario lo pida explicitamente.

## RESTRICCIONES CRITICAS

Prohibido:

- No romper el contrato usado por frontend.
- No cambiar `GET /api/gestor-documental/configuracion-upload`.
- No cambiar `nameProceso`.
- No requerir body.
- No quitar `AppResponses<T>`.
- No exponer `RaConfiguracionUploadModel` como contrato publico.
- No SQL en controller.
- No acceso directo a repositories desde controller.
- No introducir Entity Framework.
- Prohibido SQL concatenado.
- SQL parametrizado obligatorio.
- No registrar servicios nuevos directamente en `Program.cs` si existe extension modular de DI.
- No agregar dependencias nuevas salvo necesidad justificada.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- No registrar el JWT completo.
- No crear mocks como E2E.
- No marcar la prueba E2E como pasada si solo prueba controller/service con mocks.
- No modificar frontend.
- No revertir cambios ajenos.

Obligatorio:

- Controller debe delegar a service/use case.
- Repository debe usar `DapperCrudEngine + QueryOptions`.
- La proyeccion debe usar aliases explicitos compatibles con DTO.
- Si se toca repository/repositorio/persistencia, exigir `DapperCrudEngine + QueryOptions`.
- Usar DTO publico en `MiApp.DTOs`.
- Mantener respuesta compatible con el JSON actual esperado por frontend.
- Agregar `[Authorize]` si el endpoint realmente es protegido por JWT como las APIs recientes.
- Agregar `[ProducesResponseType]`.
- Validar `defaulalias` con `string.IsNullOrWhiteSpace`.
- Validar `nameProceso` con error funcional claro.
- Usar `TraceIdentifier` como `requestId`.
- Agregar logs estructurados sin datos sensibles.
- Actualizar Swagger/OpenAPI si el contrato documentado cambia o si faltan annotations.
- Actualizar documentacion tecnica existente o crearla si no existe.
- Crear E2E real con login real, token real, API real y BD real.

## ESTRUCTURA AFECTADA ESPERADA

### API

Revisar y adaptar:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadController.cs
```

Responsabilidades:

- Boundary HTTP.
- `[ApiController]`.
- `[Authorize]`.
- `[Route("api/gestor-documental/configuracion-upload")]`.
- `[HttpGet]`.
- `[FromQuery] string nameProceso`.
- `ActionResult<AppResponses<List<ConfiguracionUploadResponseDto>>>`.
- `ProducesResponseType` para 200 y 400.
- Validacion de `defaulalias`.
- Validacion de `nameProceso`.
- Logging estructurado con `requestId`, `nameProceso`, `stage`, `metaStatus`, `rows`.
- Delegar a service.

No debe:

- Consultar BD.
- Usar repository directamente.
- Construir SQL.
- Mapear columnas SQL.
- Exponer stack trace.

### DTOs

Crear si no existe:

```text
MiApp.DTOs/DTOs/GestorDocumental/ConfiguracionUpload/ConfiguracionUploadResponseDto.cs
```

Contrato esperado:

```csharp
namespace MiApp.DTOs.DTOs.GestorDocumental.ConfiguracionUpload;

public sealed class ConfiguracionUploadResponseDto
{
    public int? IdConfigUploadGestion { get; set; }
    public string? ExtensionUpload { get; set; }
    public long? LengUpload { get; set; }
    public string? NameProceso { get; set; }
    public int? EstadoProceso { get; set; }
}
```

Si existe una convencion local de DTO no nullable para respuestas ya validadas, seguirla y justificarla con pruebas.

### Models

Mantener entidad de persistencia:

```text
MiApp.Models/Models/GestorDocumental/ConfiguracionUpload/RaConfiguracionUploadModel.cs
```

Regla:

- Puede seguir representando la tabla.
- No debe ser el contrato publico del controller.
- No debe filtrarse en Swagger como response DTO.

### Services

Revisar y adaptar:

```text
MiApp.Services/Service/GestorDocumental/ConfiguracionUpload/ServiceSolicitaEstructuraConfiguracionUpload.cs
```

Interfaz esperada:

```csharp
Task<AppResponses<List<ConfiguracionUploadResponseDto>>> SolicitaEstructuraConfiguracionUploadNameProcesoAsync(
    string nameProceso,
    string defaultDbAlias,
    string? requestId = null);
```

Si cambiar firma afecta demasiadas piezas, aplicar el minimo cambio compatible, pero el retorno publico debe ser DTO.

Responsabilidades:

- Validar `nameProceso`.
- Validar `defaultDbAlias`.
- Normalizar trim.
- Delegar a repository.
- Mapear model interno a DTO publico si repository retorna model.
- Preservar `message = "YES"` cuando hay resultado exitoso.
- Retornar `AppResponses<List<ConfiguracionUploadResponseDto>>`.
- No acceder a HttpContext.
- No acceder a controller.

### Repository

Revisar y adaptar:

```text
MiApp.Repository/Repositorio/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadNameProcesoRepository.cs
```

Debe usar:

```text
DapperCrudEngine + QueryOptions
```

Proyeccion requerida:

```sql
SELECT
  ID_CONFIG_UPLOAD_GESTION AS IdConfigUploadGestion,
  EXTENSION_UPLOAD AS ExtensionUpload,
  LENG_UPLOAD AS LengUpload,
  NAME_PROCESO AS NameProceso,
  ESTADO_PROCESO AS EstadoProceso
FROM ra_config_upload_gestion
WHERE NAME_PROCESO = @NAME_PROCESO;
```

Con `QueryOptions`:

```csharp
var queryOptions = new QueryOptions
{
    TableName = "ra_config_upload_gestion",
    RawSelect = string.Join(", ",
    [
        "ID_CONFIG_UPLOAD_GESTION AS IdConfigUploadGestion",
        "EXTENSION_UPLOAD AS ExtensionUpload",
        "LENG_UPLOAD AS LengUpload",
        "NAME_PROCESO AS NameProceso",
        "ESTADO_PROCESO AS EstadoProceso"
    ]),
    Filters = new Dictionary<string, object>
    {
        ["NAME_PROCESO"] = nameProceso.Trim()
    },
    DefaultAlias = defaultDbAlias.Trim()
};
```

No usar:

- Dapper directo.
- `SELECT *`.
- SQL concatenado.
- Alias de BD hardcodeado fuera de `DefaultAlias`.

### Dependency Injection

Revisar si ya existe registro de:

```text
IServiceSolicitaEstructuraConfiguracionUpload
ISolicitaEstructuraConfiguracionUploadNameProcesoRepository
```

Si falta DI:

- Registrar en extension modular existente.
- No agregar `AddScoped` directo en `Program.cs` salvo que el repo no tenga alternativa y quede documentado.
- Preferir archivo bajo:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Program.cs debe limitarse, si aplica, a:

```csharp
builder.Services.Add<Modulo>(builder.Configuration);
```

## CONTRATO API

### Request

```http
GET /api/gestor-documental/configuracion-upload?nameProceso=CORRESPO
Authorization: Bearer <token>
Accept: application/json
```

Query params:

| Parametro | Tipo | Obligatorio | Descripcion |
| --- | --- | --- | --- |
| `nameProceso` | string | Si | Nombre del proceso de configuracion upload. Ejemplo: `CORRESPO`. |

No body.

### Response 200 esperado

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdConfigUploadGestion": 3,
      "ExtensionUpload": ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
      "LengUpload": 600000000,
      "NameProceso": "CORRESPO",
      "EstadoProceso": 1
    }
  ],
  "meta": null,
  "errors": []
}
```

### Response 400 por parametro faltante

```json
{
  "success": false,
  "message": "NameProceso requerido",
  "data": [],
  "meta": {
    "Status": "validation"
  },
  "errors": [
    {
      "Type": "Validation",
      "Field": "nameProceso",
      "Message": "NameProceso requerido"
    }
  ]
}
```

### Response 400 por claim faltante o invalido

Debe seguir el contrato de `IClaimValidationService` existente.

Regla:

- Si `defaulalias` falta, esta vacio o es whitespace, retornar `BadRequest(validation.Response)`.
- No continuar hacia service.

## MANEJO DE ERRORES Y OBSERVABILIDAD

Si el modulo ya tiene `ErrorCatalog`, `ErrorDescriptor` o `ErrorResponseFactory`, reutilizarlo o extenderlo.

Si no existe y el cambio se mantiene focalizado, usar `AppResponses<T>` consistente con el repo, pero documentar la deuda tecnica.

Para API critica o validacion expuesta al frontend, el patron deseado es:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests de catalogo
Tests de controller
Sanitizacion
```

La observabilidad debe incluir cuando aplique:

- `requestId`
- `usuarioId`
- `nameProceso`
- `stage`
- `durationMs`
- `metaStatus`
- `rows`
- `errorCode`
- `Code`
- `UserMessage`

No registrar:

- JWT completo.
- Header `Authorization`.
- passwords.
- connection strings.
- SQL sensible.
- stack trace en respuesta publica.

## SWAGGER / OPENAPI

El controller debe documentar:

- Ruta.
- Metodo GET.
- Query param `nameProceso`.
- Response 200 `AppResponses<List<ConfiguracionUploadResponseDto>>`.
- Response 400 `AppResponses<List<ConfiguracionUploadResponseDto>>`.
- Requerimiento de auth Bearer si el Swagger global lo soporta.

Agregar:

```csharp
[ProducesResponseType(typeof(AppResponses<List<ConfiguracionUploadResponseDto>>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(AppResponses<List<ConfiguracionUploadResponseDto>>), StatusCodes.Status400BadRequest)]
```

Si el repo usa annotations adicionales, aplicarlas.

## IMPACTO FRONTEND

El frontend no debe cambiar el request.

Debe seguir llamando:

```ts
clienteApi.get("/api/gestor-documental/configuracion-upload", {
  params: {
    nameProceso: "CORRESPO",
  },
  signal,
});
```

Despues de publicar backend, frontend debe validar:

- HTTP 200.
- `success === true`.
- `data.length > 0`.
- `data[0].IdConfigUploadGestion === 3`.
- `data[0].ExtensionUpload === ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX"`.
- `data[0].LengUpload === 600000000`.
- `data[0].NameProceso === "CORRESPO"`.
- `data[0].EstadoProceso === 1`.
- Ningun campo requerido viene `null`.

## PRUEBAS OBLIGATORIAS

Implementar y ejecutar pruebas focalizadas.

### 1. Controller contract test - request frontend

Archivo candidato:

```text
tests/TramiteDiasVencimiento.Tests/SolicitaEstructuraConfiguracionUploadControllerTests.cs
```

Caso:

```text
Get_CuandoFrontendEnviaNameProcesoCorrespoPorQuery_RetornaContratoUsable
```

Validar:

- `defaulalias = DA`.
- Se llama service con `nameProceso = CORRESPO` y alias `DA`.
- Retorna `OkObjectResult`.
- Response type `AppResponses<List<ConfiguracionUploadResponseDto>>`.
- `success = true`.
- `data` tiene una fila.
- Los cinco campos esperados vienen poblados.

### 2. Controller validation test - nameProceso faltante

Validar:

- `nameProceso = null`, vacio o whitespace retorna 400.
- No llama service.
- Error apunta a `nameProceso`.

### 3. Controller validation test - defaulalias faltante

Validar:

- Claim invalido retorna 400.
- No llama service.

### 4. Repository test - aliases SQL

Archivo candidato:

```text
tests/TramiteDiasVencimiento.Tests/SolicitaEstructuraConfiguracionUploadNameProcesoRepositoryTests.cs
```

Validar que `QueryOptions.RawSelect` contiene:

```text
ID_CONFIG_UPLOAD_GESTION AS IdConfigUploadGestion
EXTENSION_UPLOAD AS ExtensionUpload
LENG_UPLOAD AS LengUpload
NAME_PROCESO AS NameProceso
ESTADO_PROCESO AS EstadoProceso
```

Validar:

- `TableName = ra_config_upload_gestion`.
- `Filters["NAME_PROCESO"] = "CORRESPO"`.
- `DefaultAlias = "DA"`.
- No se usa `SELECT *`.

### 5. Service test - DTO publico

Validar:

- Service retorna `AppResponses<List<ConfiguracionUploadResponseDto>>`.
- Mapea correctamente desde repository.
- Preserva `message = "YES"`.
- No retorna modelo de persistencia.

### 6. E2E real con retorno

Crear prueba real en:

```text
Tools/e2e-agent/test/configuracionUpload.live.e2e.test.js
```

Usar patron de otros E2E live:

- `node:test`.
- `login(config, httpClient)`.
- `loadConfig`.
- `createHttpClient`.
- `joinUrl`.
- Variable de activacion:

```text
RUN_CONFIG_UPLOAD_LIVE_E2E=1
```

Defaults:

```text
E2E_DEFAULT_ALIAS=DA
CONFIG_UPLOAD_NAME_PROCESO=CORRESPO
```

Flujo:

1. Cargar config real.
2. Hacer login real.
3. Obtener token real.
4. Llamar:

```http
GET /api/gestor-documental/configuracion-upload?nameProceso=CORRESPO
Authorization: Bearer <token>
Accept: application/json
```

5. Validar:

- Status HTTP 200.
- `response.data.success === true`.
- `response.data.message === "YES"` o mensaje exitoso compatible.
- `data` es array.
- `data.length > 0`.
- Encontrar fila con `NameProceso === "CORRESPO"`.
- `IdConfigUploadGestion` es numero positivo.
- `ExtensionUpload` contiene `.PDF`.
- `LengUpload` es numero mayor a 0.
- `EstadoProceso === 1`.
- Ninguno de los cinco campos viene `null` o `undefined`.

6. Persistir evidencia en:

```text
Tools/e2e-agent/reports/configuracion-upload-live/summary.json
```

Contenido minimo de evidencia:

```json
{
  "status": "passed",
  "baseUrl": "...",
  "request": {
    "method": "GET",
    "path": "/api/gestor-documental/configuracion-upload",
    "query": {
      "nameProceso": "CORRESPO"
    }
  },
  "login": {
    "statusCode": 200,
    "hasToken": true
  },
  "response": {
    "statusCode": 200,
    "success": true,
    "message": "YES",
    "rows": 1,
    "sample": {
      "IdConfigUploadGestion": 3,
      "ExtensionUpload": ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
      "LengUpload": 600000000,
      "NameProceso": "CORRESPO",
      "EstadoProceso": 1
    }
  },
  "assertions": {
    "noNullFields": true,
    "frontendRequestCompatible": true
  }
}
```

No guardar:

- JWT completo.
- Header Authorization.
- password.
- connection strings.

Comando esperado:

```powershell
$env:RUN_CONFIG_UPLOAD_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:CONFIG_UPLOAD_NAME_PROCESO='CORRESPO'
npm.cmd --prefix Tools/e2e-agent test -- test/configuracionUpload.live.e2e.test.js
```

### 7. Build/test focal

Ejecutar:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~SolicitaEstructuraConfiguracionUpload"
```

Si falla por lock de DLL:

- Reportar el bloqueo exacto.
- No borrar `bin/obj` sin autorizacion.
- Indicar proceso probable o comando recomendado despues de cerrar API/test runner.

### 8. Validacion prompt-review

Antes de usar este prompt para implementar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- Docs/Radicacion/Prompt/ConfiguracionLoad/PROMPT-01-modernizacion-configuracion-upload-api.md
```

Tambien se puede ejecutar la prueba de la herramienta:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
```

Nota:

- `opsxj:test-prompt-review` valida la herramienta con fixtures internos.
- `opsxj:prompt-review -- <ruta>` valida este prompt especifico.

## DOCUMENTACION TECNICA

Antes de crear documentacion nueva:

1. Buscar documentacion existente:

```powershell
rg "configuracion-upload|ConfiguracionUpload|ra_config_upload_gestion|SolicitaEstructuraConfiguracionUpload" Docs -n
```

2. Si existe, actualizarla.
3. Si no existe, crear documentacion en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/ConfiguracionUpload/Core/SCRUM-000-modernizacion-configuracion-upload-api/
```

Documentos requeridos:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

La documentacion debe incluir:

- Documentar funciones, parametros, retorno y errores.
- Diagnostico del fallo de nulls.
- Causa raiz: proyeccion/mapeo y exposicion de modelo de persistencia.
- Contrato API.
- Request exacto del frontend.
- Response esperado.
- DTO publico.
- Repository y aliases.
- Claims requeridos.
- Errores.
- Swagger/OpenAPI.
- Impacto frontend: no cambia request.
- Pruebas unitarias, contract y E2E.
- Evidencia E2E real con retorno.
- Riesgos residuales.

Diagramas Mermaid requeridos:

- Caso de uso frontend -> API -> service -> repository -> BD.
- Secuencia de request con JWT y alias.
- Estados del response: validacion, sin resultados, success, error.
- Clases/componentes principales.

## COMANDOS SUGERIDOS

Buscar contexto:

```powershell
rg "configuracion-upload|ConfiguracionUpload|SolicitaEstructuraConfiguracionUpload|ra_config_upload_gestion" -n
```

Revisar APIs recientes:

```powershell
Get-Content ..\DocuArchi.Api\Controllers\GestorDocumental\TipologiasDocumentales\SolicitaListaTipologiasDocumentalesController.cs
Get-Content ..\DocuArchi.Api\Controllers\GestorDocumental\PermisosVisorPdf\PermisosVisorPdfController.cs
```

Ejecutar tests focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~SolicitaEstructuraConfiguracionUpload" --logger "console;verbosity=minimal"
```

Ejecutar E2E real:

```powershell
$env:RUN_CONFIG_UPLOAD_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:CONFIG_UPLOAD_NAME_PROCESO='CORRESPO'
npm.cmd --prefix Tools/e2e-agent test -- test/configuracionUpload.live.e2e.test.js
```

Validar prompt:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- Docs/Radicacion/Prompt/ConfiguracionLoad/PROMPT-01-modernizacion-configuracion-upload-api.md
```

Probar herramienta prompt-review:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
```

## CRITERIOS DE ACEPTACION

Debe cumplirse:

- El endpoint conserva ruta publica `GET /api/gestor-documental/configuracion-upload`.
- El request del frontend no cambia.
- El query param sigue siendo `nameProceso`.
- El endpoint exige JWT con `[Authorize]`.
- El endpoint valida `defaulalias`.
- El endpoint valida `nameProceso`.
- El controller retorna DTO publico, no model de BD.
- El service retorna DTO publico o mapea antes de llegar a API.
- El repository usa `DapperCrudEngine + QueryOptions`.
- La consulta usa aliases explicitos.
- No hay `SELECT *` en esta consulta.
- La respuesta real para `CORRESPO` trae campos poblados.
- No hay nulls en `IdConfigUploadGestion`, `ExtensionUpload`, `LengUpload`, `NameProceso`, `EstadoProceso`.
- `ExtensionUpload` contiene `.PDF`.
- `LengUpload > 0`.
- `EstadoProceso = 1`.
- Swagger/OpenAPI documenta 200 y 400.
- Documentacion tecnica actualizada o creada.
- Documento frontend indica que no requiere cambio de request.
- Tests unitarios y contract pasan.
- E2E real pasa contra API/BD real o queda justificacion formal si el ambiente no esta disponible.
- E2E real persiste evidencia del retorno.
- No se registran secretos.

## ENTREGABLE FINAL

Entregar:

- Archivos modificados.
- Resumen de causa raiz.
- Resumen de modernizacion aplicada.
- Contrato API final.
- Confirmacion de impacto frontend.
- Ruta del DTO publico.
- Ruta del controller actualizado.
- Ruta del repository actualizado.
- Ruta de pruebas unitarias/contract.
- Ruta de prueba E2E real.
- Ruta de evidencia E2E.
- Ruta de documentacion tecnica.
- Comandos ejecutados.
- Resultado de `dotnet test` focal.
- Resultado de E2E real.
- Resultado de `opsxj:prompt-review`.
- Resultado de build si se ejecuto.
- Riesgos residuales.

Si algun comando no pudo ejecutarse:

- Explicar causa exacta.
- Copiar error relevante.
- Dejar comando listo para reintento.
