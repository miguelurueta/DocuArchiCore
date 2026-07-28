# PROMPT ARQUITECTONICO - Backend Terceros/Remitentes
# BE-11 - Metadata de reglas para formulario dinamico de tercero

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Extiende quirurgicamente el contrato del formulario dinamico de terceros/remitentes respetando Controller -> Service -> Repository, `AppResponses<T>`, seguridad por claims/permisos, `DapperCrudEngine`, `QueryOptions`, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion de errores, Swagger/OpenAPI, extension method modular de DI, pruebas focales, E2E real y documentacion enterprise.

## RESTRICCIONES CRITICAS

- No hardcodear `plantilla_validacion_id_plantilla_validacion`.
- No hardcodear nombres productivos de campos como `Nombre_Remitente`, `IDENTIFICACION` o `CORREO_ELECTRONICO` en codigo productivo.
- No crear endpoint paralelo para resolver metadata que ya pertenece al formulario.
- No mover logica de metadata al controller.
- No ejecutar SQL ni acceder a repositories desde controller.
- No romper el wrapper `AppResponses<T>`.
- No renombrar propiedades existentes del contrato.
- No remover `TipoCampo`, `Obligatorio`, `Control`, `Autocomplete`, `Valor`, `Permisos` ni `Ubicacion`.
- No cambiar el flujo de resolucion por `IdScript`.
- No retornar campos no visibles para que el frontend los filtre.
- No parsear `TipoCampo` en frontend como fuente principal de `MaxLength`.
- No duplicar consultas SQL si `CamposPlantillaValidacionR` ya trae la metadata necesaria.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible en logs.
- No exponer excepciones crudas, rutas fisicas, connection strings, SQL o datos sensibles en `message`, `errors` o metadata.
- Todo error nuevo debe pasar por ErrorCatalog, ErrorDescriptor y ErrorResponseFactory con `requestId`, `UserMessage` sanitizado y `meta.Status`.

## Cambio

Extender el contrato de la API de formulario dinamico de terceros/remitentes para que cada campo retorne metadata de reglas de UI y validacion:

- `MaxLength`
- `ValidaCapitalText`
- `Obligatorio` confirmado desde metadata real

Este cambio aplica sobre:

```text
POST /api/PlantillaRadicado/terceros/formulario
```

Controller:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\PlantillaRadicado\TercerosPlantillaValidacionController.cs
```

Rutas canonicas esperadas por capa:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

Rutas fisicas canonicas concretas del cambio:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
```

El controller debe conservar obligatoriamente:

- `[ApiController]`.
- `[Authorize]`.
- `ActionResult<AppResponses<TerceroFormularioResponseDto>>`.
- claim `defaulalias`.
- `requestId` desde `HttpContext.TraceIdentifier`.
- validacion de permisos mediante `ITercerosPlantillaValidacionPermissionService`.
- delegacion a `ITercerosPlantillaValidacionService`.
- Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

El controller tiene prohibido ejecutar SQL, usar `DapperCrudEngine` directamente o acceder a repositories. La unica frontera valida es Controller -> Service/use case.

No SQL, no acceso directo a repositories, delegar a service/use case.

## INYECCION DE DEPENDENCIAS

El cambio no deberia requerir DI nueva. Si una prueba demuestra que se necesita registrar un componente, debe hacerse solo mediante extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a una llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration)
```

Prohibido agregar `AddScoped`, `AddTransient`, `AddSingleton` o `AddHostedService` directos en `Program.cs`.

## Objetivo funcional

El frontend necesita pintar y validar el formulario de terceros/remitentes sin interpretar reglas tecnicas de base de datos. La API debe entregar reglas normalizadas por campo para evitar que la UI tenga que parsear `TipoCampo` o conocer columnas legacy como `valida_capital_text`.

Actualmente el endpoint retorna por campo:

```json
{
  "NombreCampo": "Nombre_Remitente",
  "AliasCampo": "Nombre peticionario",
  "TipoCampo": "VARCHAR(100)",
  "Orden": 0,
  "Visible": true,
  "Obligatorio": true,
  "EsPrimaryKey": false,
  "EsCampoNombre": true,
  "EsCampoIdentificacion": false,
  "Control": "autocomplete",
  "Autocomplete": true,
  "Valor": null
}
```

Debe retornar:

```json
{
  "NombreCampo": "Nombre_Remitente",
  "AliasCampo": "Nombre peticionario",
  "TipoCampo": "VARCHAR(100)",
  "MaxLength": 100,
  "Orden": 0,
  "Visible": true,
  "Obligatorio": true,
  "ValidaCapitalText": true,
  "EsPrimaryKey": false,
  "EsCampoNombre": true,
  "EsCampoIdentificacion": false,
  "Control": "autocomplete",
  "Autocomplete": true,
  "Valor": null
}
```

## Contexto tecnico actual

La informacion requerida ya existe en la metadata consultada por backend.

DTO interno:

```text
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
```

Clase:

```csharp
public class CAMPOS_PLANTILLA_VALIDACION_PQR
{
    public string Tipo_Campo { get; set; }
    public int Visible_Campo { get; set; }
    public int Obligatorio_Campo { get; set; }
    public int valida_capital_text { get; set; }
}
```

Repositorio de metadata:

```text
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs
```

Consulta existente:

```text
cpv.Tipo_Campo
cpv.Visible_Campo AS Visible_Campo
cpv.Obligatorio_Campo AS Obligatorio_Campo
cpv.valida_capital_text
```

Service que arma el contrato:

```text
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
```

Metodo relevante:

```csharp
private static TerceroCampoFormularioDto MapCampo(
    CAMPOS_PLANTILLA_VALIDACION_PQR campo,
    string campoPrimaryKey,
    IDictionary<string, object?> valores)
```

El service ya filtra campos visibles:

```csharp
Campos = camposMetadata
    .Where(x => x.Visible_Campo == 1)
    .OrderBy(x => x.Orden_Campos)
    .Select(x => MapCampo(x, campoPrimaryKey, valores))
    .ToList()
```

Por lo tanto, este cambio no debe hardcodear `plantilla_validacion_id_plantilla_validacion` ni cambiar la forma de resolver la plantilla. El flujo correcto parte de `IdScript`, resuelve la plantilla por `relacion_script_plantilla`, y luego usa `SolicitaCamposPlantillaValidacionPqr`.

## Alcance requerido

### 1. Contrato DTO

Agregar propiedades al DTO publico:

```text
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
```

Clase:

```csharp
public sealed class TerceroCampoFormularioDto
```

Propiedades nuevas:

```csharp
public int? MaxLength { get; set; }
public bool ValidaCapitalText { get; set; }
```

Mantener `Obligatorio` como propiedad existente y confirmar que sigue mapeando desde `Obligatorio_Campo == 1`.

### 2. Mapeo de metadata

Actualizar `MapCampo` para incluir:

```csharp
MaxLength = ResolveMaxLength(campo.Tipo_Campo),
ValidaCapitalText = campo.valida_capital_text == 1,
```

Agregar helper privado y focalizado en el service:

```csharp
private static int? ResolveMaxLength(string? tipoCampo)
```

Reglas esperadas:

| Tipo_Campo | MaxLength |
|---|---:|
| `VARCHAR(100)` | `100` |
| `varchar(135)` | `135` |
| `CHAR(40)` | `40` |
| `NVARCHAR(80)` | `80` |
| `TEXT` | `null` |
| `INT` | `null` |
| `DECIMAL(10,2)` | `null` |
| `DATE` | `null` |
| `DATETIME` | `null` |
| vacio/null | `null` |

No usar defaults inventados. Si el tipo no declara longitud textual confiable, retornar `null`.

### 2.1 Repository y acceso a datos

No se espera crear nuevo repository ni nueva consulta. Si una prueba demuestra que falta metadata, cualquier ajuste de repository debe respetar:

- `DapperCrudEngine`.
- `QueryOptions`.
- `DefaultAlias` desde claim `defaulalias`.
- filtros parametrizados.
- nombres de tabla/columna permitidos por metadata o whitelists.
- sin SQL concatenado con input del usuario.

Antes de tocar repository, verificar `CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr`, porque hoy ya selecciona `Tipo_Campo`, `Obligatorio_Campo`, `Visible_Campo` y `valida_capital_text`.

### 3. Compatibilidad

El cambio debe ser backward compatible:

- No remover propiedades existentes.
- No renombrar propiedades existentes.
- No cambiar `Control`.
- No cambiar `Autocomplete`.
- No cambiar `Valor`.
- No cambiar `Permisos`.
- No cambiar `Ubicacion`.
- No cambiar ruta HTTP.
- No cambiar el wrapper `AppResponses<TerceroFormularioResponseDto>`.

### 4. Validacion real de datos

Validar con datos reales de `campos_plantilla_validacion`, usando el flujo de API por `IdScript`. No consultar la plantilla por valor hardcodeado en codigo productivo.

Consulta manual de referencia para comparar metadata:

```sql
SELECT *
FROM campos_plantilla_validacion
WHERE plantilla_validacion_id_plantilla_validacion = <id_resuelto_desde_idScript>
  AND Visible_campo = 1;
```

Ejemplo esperado con plantilla de terceros/remitentes:

| Nombre_Campo | Tipo_Campo | Obligatorio_Campo | valida_capital_text | MaxLength esperado | ValidaCapitalText esperado |
|---|---|---:|---:|---:|---|
| Nombre_Remitente | VARCHAR(100) | 1 | 1 | 100 | true |
| Direccion_Dest | VARCHAR(100) | 0 | 0 | 100 | false |
| Pais | VARCHAR(100) | 1 | 0 | 100 | false |
| Departemento | VARCHAR(100) | 1 | 0 | 100 | false |
| Municipio | VARCHAR(100) | 1 | 0 | 100 | false |
| Telefono | VARCHAR(100) | 0 | 0 | 100 | false |
| IDENTIFICACION | VARCHAR(40) | 0 | 0 | 40 | false |
| CORREO_ELECTRONICO | VARCHAR(135) | 0 | 0 | 135 | false |

## CONTRATO DE ERRORES

No se espera crear nuevos errores funcionales para este cambio porque el endpoint ya existe y el ajuste es de enriquecimiento de DTO. Si aparece un caso no cubierto, debe implementarse con el patron existente:

```text
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorDescriptor.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorResponseFactory.cs
```

Requisitos obligatorios:

- `requestId` en `meta.RequestId`.
- `meta.Status` con codigo funcional estable.
- `UserMessage` orientado a usuario cuando aplique.
- detalle tecnico sanitizado.
- HTTP `400` para validaciones funcionales.
- HTTP `401/403` segun seguridad cuando aplique.
- HTTP `500` solo para inesperados sanitizados.

Prohibido exponer:

- SQL crudo.
- connection strings.
- rutas fisicas internas.
- tokens/JWT.
- passwords.
- contenido documental.
- stack traces completos.

## OBSERVABILIDAD

Mantener o agregar logs estructurados solo si la modificacion lo requiere. La observabilidad minima esperada del flujo debe permitir rastrear:

- `requestId`.
- `usuarioId`.
- `idScript`.
- `modo`.
- `durationMs`.
- `errorCode` cuando falle.
- `metaStatus` cuando aplique.

Los logs deben ser sanitizados. Esta prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible.

## Criterios de aceptacion

### Contrato

Cuando se consuma:

```http
POST /api/PlantillaRadicado/terceros/formulario
```

con:

```json
{
  "IdScript": 1,
  "Modo": "crear"
}
```

entonces cada item de `data.Campos` debe incluir:

```json
{
  "MaxLength": 100,
  "ValidaCapitalText": true
}
```

segun metadata real del campo.

### Crear

En modo `crear`:

- `Valor` debe seguir saliendo `null`.
- `MaxLength` y `ValidaCapitalText` deben salir poblados desde metadata.
- `Obligatorio` debe seguir reflejando `Obligatorio_Campo == 1`.

### Editar

En modo `editar`:

- `Valor` debe seguir saliendo desde el registro existente.
- `MaxLength` y `ValidaCapitalText` no dependen del valor del registro; deben salir desde metadata.
- No debe alterarse la resolucion de `CampoPrimaryKey`.

### Campos no visibles

Los campos con `Visible_Campo != 1` no deben aparecer en `data.Campos`, aunque tengan `Obligatorio_Campo == 1`, `Tipo_Campo` o `valida_capital_text`.

## PRUEBAS OBLIGATORIAS

### Unitarias/focales

Actualizar o crear pruebas en:

```text
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs
```

Casos minimos:

1. `ObtenerFormularioAsync` retorna `MaxLength` para `VARCHAR(100)`.
2. `ObtenerFormularioAsync` retorna `MaxLength` para `VARCHAR(135)`.
3. `ObtenerFormularioAsync` retorna `MaxLength` para `CHAR(40)`.
4. `ObtenerFormularioAsync` retorna `null` para `TEXT`, `INT`, `DECIMAL(10,2)`, `DATE`.
5. `ObtenerFormularioAsync` retorna `ValidaCapitalText=true` cuando `valida_capital_text == 1`.
6. `ObtenerFormularioAsync` retorna `ValidaCapitalText=false` cuando `valida_capital_text == 0`.
7. `Obligatorio` sigue saliendo `true` solo cuando `Obligatorio_Campo == 1`.
8. Campos invisibles no aparecen, aunque tengan reglas de longitud o capitalizacion.

Comando sugerido:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion"
```

Ejecutar build segun impacto antes del cierre:

```powershell
dotnet build DocuArchiCore.sln
```

### E2E real

Debe existir prueba real contra API local, JWT real y DB real, similar a los E2E existentes de terceros/remitentes.

Buscar contexto en:

```text
Tools/e2e-agent/test/scrum332TercerosFormulario.live.e2e.test.js
Tools/e2e-agent/test/scrum349TercerosObligatorioOculto.live.e2e.test.js
```

La prueba E2E debe:

1. Levantar o usar API local.
2. Consumir `POST /api/PlantillaRadicado/terceros/formulario`.
3. Usar un `IdScript` real.
4. Confirmar que `data.Campos` trae campos visibles reales.
5. Confirmar al menos estos campos si existen en la metadata real:
   - `Nombre_Remitente`: `MaxLength=100`, `Obligatorio=true`, `ValidaCapitalText=true`.
   - `IDENTIFICACION`: `MaxLength=40`.
   - `CORREO_ELECTRONICO`: `MaxLength=135`.
6. Guardar evidencia JSON con request, response resumido, conteo de campos y assertions.

No se acepta E2E mockeado como evidencia final.

## DOCUMENTACION TECNICA

Ruta obligatoria de documentacion tecnica:

Este cambio es una actualizacion del contrato de una API existente. Por tanto, la regla principal es ubicar documentacion existente y actualizar documentacion existente de la API `POST /api/PlantillaRadicado/terceros/formulario` antes de crear una carpeta nueva. Si no se encuentra la documentacion base, solicitar ruta al usuario.

Documentacion base que debe actualizarse obligatoriamente:

```text
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/
```

Como minimo actualizar, si existen, estos archivos de la documentacion tecnica existente:

```text
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/01-Resumen.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/02-Cambios-Tecnicos.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/04-Funciones.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/05-Contratos-Api.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/06-Documento-Tecnico-Frontend.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/07-Pruebas.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/08-Observabilidad.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/09-Riesgos-Y-Compatibilidad.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/Diagramas/02-Secuencia.md
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/Diagramas/04-Clases.md
```

Si el flujo OpenSpec/Jira del nuevo ticket exige carpeta propia para evidencia del delta, crear tambien documentacion enterprise en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-metadata-reglas-formulario-tercero/
```

La carpeta nueva, si se crea, no reemplaza la documentacion base de la API. Debe enlazar a `SCRUM-332-formulario-dinamico-tercero` y describir solamente el delta de contrato `MaxLength` y `ValidaCapitalText`.

La documentacion nueva o actualizada debe contener o conservar:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `03-Modelo-De-Requerimientos.md`
- `04-Funciones.md`
- `05-Pruebas.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `07-Documento-Tecnico-Frontend.md`
- `08-Observabilidad.md`
- `09-Riesgos-Y-Compatibilidad.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

La documentacion tecnica existente de la API debe declarar que el frontend no debe parsear `TipoCampo` para obtener longitud maxima; debe usar `MaxLength`.

Tambien revisar y actualizar referencias cruzadas si el cambio afecta reglas de obligatoriedad visible:

```text
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-349-validacion-obligatorios-visibles-tercero/
```

La documentacion de funciones, parametros, retorno y errores debe incluir:

- funcion/metodo.
- parametros.
- retorno.
- errores.
- dependencias.
- pruebas asociadas.

## OpenSpec requerido

Crear cambio OpenSpec para el ticket Jira que corresponda.

El proposal/design/spec/tasks debe dejar trazabilidad con:

- API: `POST /api/PlantillaRadicado/terceros/formulario`
- DTO: `TerceroCampoFormularioDto`
- Service: `TercerosPlantillaValidacionService.MapCampo`
- Metadata fuente: `CAMPOS_PLANTILLA_VALIDACION_PQR`
- Pruebas focales y E2E real

Requerimiento sugerido:

```text
The system SHALL expose normalized field validation metadata in terceros/remitentes dynamic form fields.
```

Escenarios minimos:

```text
Scenario: Visible text field exposes max length
GIVEN a visible field has Tipo_Campo VARCHAR(100)
WHEN the terceros/remitentes form is requested
THEN the field includes MaxLength 100

Scenario: Capital text validation flag is exposed
GIVEN a visible field has valida_capital_text = 1
WHEN the terceros/remitentes form is requested
THEN the field includes ValidaCapitalText true

Scenario: Non textual field does not invent max length
GIVEN a visible field has Tipo_Campo DATE
WHEN the terceros/remitentes form is requested
THEN the field includes MaxLength null
```

## Deuda tecnica prohibida

No implementar:

- Parseo de `TipoCampo` en frontend como fuente principal de `MaxLength`.
- Hardcode de `plantilla_validacion_id_plantilla_validacion`.
- Hardcode de campos como `Nombre_Remitente`, `IDENTIFICACION` o `CORREO_ELECTRONICO` en codigo productivo.
- Duplicar consultas SQL si `CamposPlantillaValidacionR` ya trae la metadata.
- Cambiar semantics de `Obligatorio`.
- Retornar campos invisibles para que frontend los filtre.
- Crear un endpoint paralelo para resolver lo mismo.
- Cambiar nombres existentes del contrato.

## Resultado esperado

El endpoint debe seguir funcionando igual para consumidores actuales, pero con metadata enriquecida por campo:

```json
{
  "NombreCampo": "CORREO_ELECTRONICO",
  "AliasCampo": "Correo electronico",
  "TipoCampo": "VARCHAR(135)",
  "MaxLength": 135,
  "Orden": 10,
  "Visible": true,
  "Obligatorio": false,
  "ValidaCapitalText": false,
  "EsPrimaryKey": false,
  "EsCampoNombre": false,
  "EsCampoIdentificacion": false,
  "Control": "autocomplete",
  "Autocomplete": true,
  "Valor": null
}
```

## ENTREGABLE FINAL

El entregable final debe incluir:

- DTO publico extendido con `MaxLength` y `ValidaCapitalText`.
- Mapeo en `TercerosPlantillaValidacionService.MapCampo`.
- Helper focalizado para resolver `MaxLength` desde tipos textuales.
- Pruebas unitarias/focales PASS.
- Build PASS segun impacto.
- E2E real PASS con API/JWT/DB reales.
- Evidencia JSON del E2E.
- Swagger/OpenAPI actualizado si el generador no refleja automaticamente el DTO.
- Documentacion tecnica enterprise actualizada.
- OpenSpec con proposal/design/spec/tasks trazables.
- Sin cambios innecesarios en controller, repository o frontend.

## Validacion final antes de merge

Antes de publicar o mergear:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion"
openspec validate <change-name>
```

Ademas, ejecutar E2E real y registrar evidencia en:

```text
Tools/e2e-agent/reports/
```

El cierre solo es aceptable si:

- Pruebas focales pasan.
- E2E real pasa con datos reales.
- La documentacion tecnica queda actualizada.
- OpenSpec queda trazable.
- No hay cambios innecesarios en repositorios no impactados.
