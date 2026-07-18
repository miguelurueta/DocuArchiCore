# Cambios Tecnicos

## Tabla General

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs` | Controller | Expone endpoint de asignacion dinamica y valida claim `defaulalias`. | JSON request, JWT, `defaulalias` | `AppResponses<AsignacionCamposValidacionDinamicaResponseDto>` | API |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs` | DI | Registra service nuevo en composicion modular. | `IServiceCollection`, `IConfiguration` | `IServiceCollection` | Composicion |
| MiApp.DTOs | `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs` | DTOs | Contratos request/response para asignacion. | JSON frontend | DTOs publicos | Contrato |
| MiApp.DTOs | `DTOs/General/GeneralDtos.cs` | Metadata | Extiende `Class_config_general_service`. | `listaPlantilla` | Campos aditivos de validacion dinamica | Frontend |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs` | Service | Orquesta validacion request, script, relacion, fuente y normalizacion. | Request, `defaultDbAlias`, `requestId` | `AppResponses<T>` | Caso de uso |
| MiApp.Services | `Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs` | Metadata service | Marca destinos dinamicos como no editables. | Scripts activos, relaciones | `validacionDinamicaDestino`, `disable_campo=1` | Metadata |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/IPlantillaValidacionR.cs` | Repository | Consulta relaciones y datos fuente. | `IdScript`, tabla fuente, primary key | Relaciones/fila fuente | Persistencia |
| MiApp.Repository | `Repositorio/Radicador/PlantillaRadicado/DetallePlantillaRadicadoR.cs` | Repository | Resuelve tipo y longitud del campo destino. | Id plantilla, campo destino | `DetallePlantillaRadicado` | Persistencia |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests | Cubre service, DI y contratos controller. | Mocks y filtros test | PASS/FAIL | Pruebas |
| DocuArchiCore | `Tools/e2e-agent/test/scrum341ValidacionDinamicaRadicacion.live.e2e.test.js` | E2E | Prueba real contra API, DB y JWT. | Config live, MySQL, API local | Evidencia JSON | E2E |

## Controller/API

Nombre: `PlantillaRadicacionController.AsignarCamposValidacionDinamica`

Repo: `DocuArchi.Api`

Ruta: `Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs`

Metodo HTTP:

```http
POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos
```

Responsabilidad:

- Validar claim `defaulalias` con el mecanismo existente.
- Obtener `requestId` desde `HttpContext.TraceIdentifier`.
- Delegar al service.
- Mapear errores funcionales a `BadRequest`.
- Responder errores inesperados de forma sanitizada.

Fuera de alcance:

- No SQL.
- No acceso directo a repositories.
- No normalizacion de valores.
- No reglas de negocio.

## Service / Caso De Uso

Nombre: `AsignacionCamposValidacionDinamicaService`

Repo: `MiApp.Services`

Ruta: `Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs`

Responsabilidad:

1. Validar request y alias.
2. Verificar script activo en `ra_script_actividades`.
3. Verificar que `CampoRadicacion` corresponde al script.
4. Resolver relaciones fuente/destino.
5. Resolver plantilla de validacion y primary key.
6. Consultar fila fuente por `IdRegistroValidacion`.
7. Validar que cada destino existe en `detalle_plantilla_radicado`.
8. Normalizar valores por `Tipo_Campo` y `tam_campo`.
9. Retornar destinos con `SoloLectura=true` y `Origen=VALIDACION_DINAMICA`.

## Metadata De listaPlantilla

Nombre: `PlantillaRadicacionL.ConstruirMetadataDestinosValidacionDinamica`

Responsabilidad:

- Tomar scripts activos asociados a la plantilla.
- Consultar `rel_campos_val_radic`.
- Construir destinos dinamicos para marcar en la estructura.
- Filtrar la marca visual a relaciones donde `Campo_Destino_Plan_Radic` coincide con el campo del script activo.

Resultado validado:

```json
{
  "dynamicDestinationNames": ["CODIGOCLIENTE"]
}
```

Nombre: `PlantillaRadicacionL.AplicarMetadataDestinosValidacionDinamica`

Responsabilidad:

- Aplicar sobre cada `Class_config_general_service`:
  - `disable_campo = 1`.
  - `validacionDinamicaDestino = true`.
  - `validacionDinamicaOrigen`.
  - `idScriptOrigen`.

## Persistencia

No se creo repositorio nuevo. Se extendieron repositorios existentes.

| Repository | Tabla | Columnas/Filtros | Mecanismo |
|---|---|---|---|
| `IPlantillaValidacionR.SolicitaRelacionCamposValidacionDinamica` | `rel_campos_val_radic` | `Script_actividades_Id_Script = idScript` | `QueryOptions` |
| `IPlantillaValidacionR.SolictaDatosFuenteDestinoPlantillaValidacionRemitennte` | Tabla fisica de plantilla validacion | Primary key de plantilla + columnas fuente | `QueryOptions` |
| `DetallePlantillaRadicadoR.RetornaDetalleCampoPlantillaRadicacion` | `detalle_plantilla_radicado` | `System_Plantilla_Radicado_id_Plantilla`, `Campo_Plantilla` | `QueryOptions` |
| `RaScriptActividadesR.SolicitaEstructuraScripValidacion` | `ra_script_actividades` | `Id_Script`, `Estado_Script` | Repository existente |

## DTOs

| DTO | Responsabilidad |
|---|---|
| `AsignacionCamposValidacionDinamicaRequestDto` | Entrada del POST. |
| `AsignacionCamposValidacionDinamicaResponseDto` | Salida del POST con campos asignados. |
| `CampoAsignadoValidacionDinamicaDto` | Representa cada campo destino. |
| `Class_config_general_service` | Metadata aditiva para inactivar destinos desde frontend. |

## Configuracion / DI

`RadicacionServiceCollectionExtensions` registra:

```csharp
services.AddScoped<IAsignacionCamposValidacionDinamicaService, AsignacionCamposValidacionDinamicaService>();
```

No se agregaron registros directos en `Program.cs`.

## Rollback

- Retirar el endpoint y el registro DI revierte la API nueva.
- Retirar metadata aditiva en `Class_config_general_service` y `PlantillaRadicacionL` revierte inactivacion frontend.
- No hay migraciones ni cambios de tabla.
