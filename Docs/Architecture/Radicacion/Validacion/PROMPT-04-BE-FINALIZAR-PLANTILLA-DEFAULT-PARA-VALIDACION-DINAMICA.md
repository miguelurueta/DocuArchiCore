# PROMPT-04-BE-FINALIZAR-PLANTILLA-DEFAULT-PARA-VALIDACION-DINAMICA

Ruta absoluta de este prompt:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\Validacion\PROMPT-04-BE-FINALIZAR-PLANTILLA-DEFAULT-PARA-VALIDACION-DINAMICA.md
```

## Objetivo

Terminar la implementacion backend del endpoint que el frontend necesita consumir:

```http
GET /api/PlantillaRadicado/plantilla-default
```

## Estado Actual Confirmado

Ya existen piezas parciales implementadas:

```text
MiApp.DTOs/DTOs/Radicacion/PlatillaRadicado/PlantillaRadicacionDefaultDto.cs
MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionDefaultService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs
tests/TramiteDiasVencimiento.Tests/PlantillaRadicacionDefaultServiceTests.cs
Tools/e2e-agent/test/scrum345PlantillaDefaultRadicacion.live.e2e.test.js
```

La fuente de datos correcta ya existe:

```text
ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault(defaultDbAlias)
```

Pero falta exponer el endpoint HTTP en:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
```

Evidencia del faltante:

```text
tests/TramiteDiasVencimiento.Tests/PlantillaRadicacionDefaultServiceTests.cs
```

contiene tests de controller omitidos con el mensaje:

```text
PlantillaRadicacionController no expone SolicitaPlantillaDefaultRadicacion en la firma actual.
```

## CONTEXTO

Este prompt es una correccion/finalizacion de implementacion. No crea una capacidad funcional nueva desde cero: completa la exposicion HTTP de un service, DTO, repository y E2E que ya existen parcialmente.

La necesidad concreta del frontend es consumir:

```http
GET /api/PlantillaRadicado/plantilla-default
```

para obtener la plantilla default activa sin depender del menu del dashboard ni de `GET /api/PlantillaRadicado/listaPlantilla`.

## RESTRICCIONES CRITICAS

- No cambiar comportamiento funcional observable de `GET /api/PlantillaRadicado/listaPlantilla`.
- No mover DTOs existentes ni corregir el typo historico de namespace/carpeta `PlatillaRadicado`.
- No crear un segundo service para plantilla default.
- No crear SQL nuevo si `ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault(defaultDbAlias)` ya cubre la consulta.
- No exponer `SystemPlantillaRadicado` completo en la respuesta HTTP.
- Controller: No SQL, no repository directo, delegar a service/use case.
- Repository: si se modifica persistencia, debe usar DapperCrudEngine + QueryOptions.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- Mantener errores publicos sanitizados, con requestId, Code funcional, UserMessage y metaStatus.
- Program.cs no debe recibir registros directos nuevos para este caso; usar extension method modular.
- Si una ruta o documento tecnico existente no se encuentra, solicitar ruta exacta antes de inventar ubicacion.

## Rol Esperado

Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en:

- ASP.NET Core Web API.
- Controllers con `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Arquitectura por capas `Controller -> Service -> Repository`.
- Inyeccion de dependencias modular.
- Contratos consumibles por React.
- Pruebas unitarias, contract tests y E2E reales.
- Correcciones quirurgicas sin aumentar deuda legacy.

## Contrato Backend Requerido

### Endpoint

```http
GET /api/PlantillaRadicado/plantilla-default
```

### Entrada

No recibe body.

Debe usar el claim:

```text
defaulalias
```

### Salida

Debe retornar:

```csharp
AppResponses<PlantillaRadicacionDefaultDto>
```

Contrato TypeScript esperado por frontend:

```ts
type PlantillaRadicacionDefaultDto = {
  idPlantillaRadicado: number;
  nombrePlantilla: string;
  tipoPlantilla: string;
};
```

Ejemplo de exito:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "idPlantillaRadicado": 77,
    "nombrePlantilla": "RAD_GESTION",
    "tipoPlantilla": "RADICACION ENTRANTE"
  },
  "errors": []
}
```

## Implementacion Obligatoria

### 1. Controller

Agregar al controller existente:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
```

Ruta fisica canonica exigida por el estandar:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
```

Para este caso:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/
```

un metodo publico:

```csharp
[HttpGet("plantilla-default")]
[ProducesResponseType(typeof(AppResponses<PlantillaRadicacionDefaultDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(AppResponses<PlantillaRadicacionDefaultDto>), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(AppResponses<PlantillaRadicacionDefaultDto>), StatusCodes.Status500InternalServerError)]
public async Task<ActionResult<AppResponses<PlantillaRadicacionDefaultDto>>> SolicitaPlantillaDefaultRadicacion()
```

Responsabilidades del metodo:

- validar claim `defaulalias`;
- retornar `BadRequest(validation.Response)` si falta el claim;
- delegar a `IPlantillaRadicacionDefaultService.SolicitarPlantillaDefaultAsync`;
- pasar `HttpContext.TraceIdentifier` como `requestId`;
- retornar `Ok(result)` si `success=true`;
- retornar `BadRequest(result)` si `success=false` y el error es funcional;
- retornar `500` solo para error tecnico inesperado ya sanitizado;
- no contener SQL;
- no acceder directamente a repositories;
- no exponer `SystemPlantillaRadicado` completo;
- no modificar el contrato de `GET /api/PlantillaRadicado/listaPlantilla`.

### 2. Inyeccion En Controller

Agregar `IPlantillaRadicacionDefaultService` al constructor de `PlantillaRadicacionController`.

Mantener compatibilidad con los parametros existentes del constructor. Actualizar solo los tests afectados.

### 3. Usings

Validar que el controller tenga los namespaces necesarios:

```csharp
using MiApp.DTOs.DTOs.Radicacion.PlatillaRadicado;
using MiApp.Services.Service.Radicacion.PlantillaRadicado;
```

No mover DTOs en este prompt. La ruta actual contiene el typo historico `PlatillaRadicado`; mantenerlo para evitar cambios multi-repo innecesarios.

### 4. Service Existente

Reutilizar:

```text
MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionDefaultService.cs
```

No crear un segundo service.

Validar que el service:

- retorna `message = "YES"` en exito;
- mapea solo `id_Plantilla`, `Nombre_Plantilla_Radicado`, `Tipo_Plantilla`;
- no expone campos internos;
- usa codigos funcionales:

```text
PLANTILLA_RADICACION_DEFAULT_CLAIM_REQUIRED
PLANTILLA_RADICACION_DEFAULT_NOT_FOUND
PLANTILLA_RADICACION_DEFAULT_UNEXPECTED
```

### 5. Patron De Errores

La API debe mantener o completar el patron enterprise de errores:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Sanitizacion
Tests
```

Si el service actual usa constantes internas, evaluar si para esta API critica corresponde extraer o alinear a:

```text
MiApp.Services/Service/Radicacion/PlantillaRadicado/Errors/
```

El contrato de error debe incluir:

- `requestId`;
- `Code` funcional;
- `UserMessage`;
- `meta.Status` o `metaStatus`;
- respuesta sin stack trace, SQL, rutas fisicas, tokens, passwords ni connection strings.

### 6. Repository

Reutilizar:

```text
MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs
```

No crear repository nuevo salvo bloqueo tecnico demostrado.

Si se toca repository, debe:

- usar `DapperCrudEngine`;
- usar `QueryOptions`;
- filtrar por `util_default_radicado = 1`;
- usar `defaultDbAlias`;
- retornar solo la estructura necesaria para que el service mapee el DTO publico.

### 7. Dependency Injection

La DI debe permanecer en extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Program.cs debe limitarse a llamada de alto nivel con el patron:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
```

Para este caso, reutilizar la llamada de alto nivel ya existente:

```csharp
builder.Services.AddRadicacionCore(builder.Configuration)
```

No agregar `AddScoped` directo en `Program.cs` para este service.

## Observabilidad

Registrar eventos sanitizados cuando aplique, sin datos sensibles.

Los logs y metadata deben permitir correlacionar:

- `requestId`;
- `usuarioId`;
- `fase` o `stage`;
- `durationMs`;
- `errorCode`;
- `metaStatus`.

Prohibido registrar:

- tokens;
- passwords;
- connection strings;
- contenido documental;
- SQL sensible.

## DOCUMENTACION TECNICA

Actualizar documentacion existente o crearla bajo la ruta tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Ruta concreta esperada para este caso:

```text
Docs/Radicacion/Validacion/Core/SCRUM-000-plantilla-default-radicacion/
```

Si ya existe carpeta SCRUM real para plantilla default, actualizar esa carpeta en vez de duplicar documentacion. Si no se encuentra, solicitar ruta al responsable antes de crear una nueva.

Documentos minimos esperados:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
```

Tambien actualizar o crear diagramas renderizables:

```text
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

`04-Funciones.md` debe documentar funciones, parametros, retorno y errores:

- controller `SolicitaPlantillaDefaultRadicacion`;
- service `SolicitarPlantillaDefaultAsync`;
- repository `SolicitaEstructuraPlantillaRadicacionDefault`.

`05-Contratos-Api.md` debe documentar:

- ruta HTTP;
- autenticacion;
- claim `defaulalias`;
- `AppResponses<PlantillaRadicacionDefaultDto>`;
- ejemplo de exito;
- errores funcionales;
- codigos HTTP;
- sanitizacion.

`06-Documento-Tecnico-Frontend.md` debe documentar como consumir el endpoint desde React, sin exigir cambios frontend dentro de este prompt.

## Pruebas Obligatorias

### Unitarias / Controller

Reactivar o reemplazar los tests omitidos en:

```text
tests/TramiteDiasVencimiento.Tests/PlantillaRadicacionDefaultServiceTests.cs
```

Casos minimos:

- controller con claim valido delega al service y retorna `Ok`;
- controller sin claim retorna `BadRequest`;
- controller con service `success=false` retorna `BadRequest`;
- service con plantilla existente mapea solo campos publicos;
- service sin plantilla retorna `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND`;
- service con alias vacio no consulta repository;
- DI registra `IPlantillaRadicacionDefaultService`.

Comando focal:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "PlantillaRadicacionDefault"
```

### Build

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

### Swagger / API Run

Validar que Swagger expone el endpoint:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser -Output json -SkipDoctor -Urls http://localhost:5022
```

### E2E Real

Ejecutar el E2E ya existente:

```powershell
$env:RUN_SCRUM345_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum345PlantillaDefaultRadicacion.live.e2e.test.js
```

El E2E debe validar:

- login real;
- `GET /api/PlantillaRadicado/plantilla-default` retorna HTTP 200;
- `success=true`;
- `data.idPlantillaRadicado > 0`;
- `nombrePlantilla` no vacio;
- `tipoPlantilla` no vacio.

## Criterios De Aceptacion

- Existe `GET /api/PlantillaRadicado/plantilla-default`.
- El endpoint usa `[Authorize]` por herencia del controller.
- El endpoint valida claim `defaulalias`.
- El endpoint retorna `AppResponses<PlantillaRadicacionDefaultDto>`.
- El endpoint delega en `IPlantillaRadicacionDefaultService`.
- El controller no consulta repositories directamente para este caso.
- No se rompe `GET /api/PlantillaRadicado/listaPlantilla`.
- Tests de controller ya no quedan omitidos por falta de metodo.
- Swagger muestra la ruta.
- E2E real SCRUM-345 queda ejecutado o se documenta bloqueo ambiental concreto.

## Fuera De Alcance

No implementar en este prompt:

- cambios frontend React;
- refactor general de `PlantillaRadicacionController`;
- migracion de `PlatillaRadicado` a `PlantillaRadicado`;
- cambios de esquema de base de datos;
- reemplazo de `listaPlantilla`;
- logica de validacion dinamica fuente/destino.

## Entregable Esperado

Al cerrar el ticket, entregar:

- archivos modificados por repo;
- contrato final del endpoint;
- evidencia de tests focales;
- evidencia de build;
- evidencia Swagger/API run;
- evidencia E2E real o bloqueo reproducible;
- confirmacion explicita de que el frontend puede llamar:

```http
GET /api/PlantillaRadicado/plantilla-default
```

## ENTREGABLE FINAL

El cierre debe incluir:

- resumen tecnico de archivos modificados por repo;
- confirmacion de endpoint final `GET /api/PlantillaRadicado/plantilla-default`;
- contrato `AppResponses<PlantillaRadicacionDefaultDto>`;
- evidencia de `dotnet test` focal;
- evidencia de build;
- evidencia Swagger/API run;
- evidencia E2E real o bloqueo ambiental concreto;
- documentacion tecnica actualizada en `Docs/Radicacion/Validacion/Core/...`;
- confirmacion de controller sin SQL y sin repository directo;
- confirmacion de DI modular sin registros directos nuevos en `Program.cs`;
- confirmacion de logs sanitizados;
- riesgos residuales y rollback.
