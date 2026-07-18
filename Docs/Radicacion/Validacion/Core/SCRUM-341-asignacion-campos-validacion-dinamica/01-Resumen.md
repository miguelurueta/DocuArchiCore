# SCRUM-341 - Asignacion de campos por validacion dinamica

## Objetivo

Exponer una API backend para asignar campos destino de radicacion desde una seleccion de validacion dinamica y marcar dichos destinos como solo lectura desde la carga de `listaPlantilla`.

El cambio migra la regla legacy que partia de un campo con `ID_SCRIPT` activo, resolvia la relacion fuente/destino, leia los datos fuente del registro seleccionado y asignaba valores a campos destino respetando tipo y longitud.

## Identificacion

| Campo | Valor |
|---|---|
| Jira | `SCRUM-341` |
| Modulo | Radicacion / Validacion |
| Tipo de cambio | API nueva + metadata para frontend + E2E real |
| Endpoint | `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos` |
| OpenSpec | `openspec/changes/scrum-341-implementacion-api-validacion-campos-rad` |

## Repos Impactados

| Repo | Responsabilidad |
|---|---|
| `DocuArchi.Api` | Controller HTTP y DI modular. |
| `MiApp.DTOs` | DTOs request/response y metadata aditiva de plantilla. |
| `MiApp.Services` | Caso de uso y metadata de destinos dinamicos. |
| `MiApp.Repository` | Consultas con `DapperCrudEngine` + `QueryOptions`. |
| `DocuArchiCore` | OpenSpec, documentacion, pruebas y E2E. |

## Decision Tecnica

- No se cambia `autoCompleteTercero`.
- No se cambia `solicitaAutoCompleteDestinatarioRestriccion`.
- No se acepta `defaultDbAlias` desde frontend; se toma del claim `defaulalias`.
- No se consume ASMX legacy.
- No se usa Session legacy.
- No se hardcodean campos destino.
- La metadata vigente de base de datos es la fuente de verdad.

## Resultado Validado

La E2E real contra API, DB y JWT confirmo que para la plantilla viva solo `CODIGOCLIENTE` queda como destino de validacion dinamica:

```json
{
  "dynamicDestinationNames": ["CODIGOCLIENTE"]
}
```

## Rutas Relacionadas

- Controller: `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs`.
- Service: `MiApp.Services/Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs`.
- Metadata de plantilla: `MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs`.
- DTOs: `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`.
- E2E: `Tools/e2e-agent/test/scrum341ValidacionDinamicaRadicacion.live.e2e.test.js`.
