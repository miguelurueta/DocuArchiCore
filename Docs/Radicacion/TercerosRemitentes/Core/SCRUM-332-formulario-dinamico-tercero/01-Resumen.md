# SCRUM-332 - Formulario dinamico de tercero

## Resumen

SCRUM: SCRUM-332
Modulo: Radicacion / TercerosRemitentes
Objetivo: exponer una API REST para obtener la estructura dinamica del formulario de tercero/remitente asociado a un `idScript`.

## Actualizacion SCRUM-356

El formulario dinamico de terceros ahora expone metadata normalizada por campo: `MaxLength` y `ValidaCapitalText`. El cambio es aditivo y conserva el contrato existente de `Campos[]`, `Valor`, `Obligatorio`, `Permisos` y `Ubicacion`.

## Alcance

- API nueva: `POST /api/PlantillaRadicado/terceros/formulario`.
- Modo crear: retorna metadata de campos sin valores actuales.
- Modo editar: retorna metadata de campos y valores actuales por primary key.
- Campos del formulario: retorna solo `Campos[]` con `Visible_Campo = 1` para la plantilla resuelta por `IdScript`.
- Primary key: retorna `CampoPrimaryKey` como metadata tecnica aunque la columna este oculta y no venga dentro de `Campos[]`.
- No se hardcodea `plantilla_validacion_id_plantilla_validacion`; la plantilla se resuelve por `relacion_script_plantilla`.
- Contrato publico con `AppResponses<TerceroFormularioResponseDto>`.
- Seguridad por `[Authorize]` y claim `defaulalias`.
- Repository con `DapperCrudEngine` y `QueryOptions`.
- E2E real contra API local y MySQL.

## Endpoint

Metodo: `POST`
Ruta: `/api/PlantillaRadicado/terceros/formulario`
Controller: `TercerosPlantillaValidacionController`
Autenticacion: Bearer JWT
Claim requerido: `defaulalias`

## Repos Impactados

- `DocuArchi.Api`
- `MiApp.DTOs`
- `MiApp.Services`
- `MiApp.Repository`
- `DocuArchiCore`

## Rutas Principales

- `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs`
- `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`
- `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionRepositoryDtos.cs`
- `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
- `MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/`
- `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
- `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs`
- `Tools/e2e-agent/test/scrum332TercerosFormulario.live.e2e.test.js`

## Evidencia Principal

- Build: `dotnet build .\DocuArchiCore.sln --no-restore` => 0 errores.
- Unit/controller/repository/service tests focales: 35/35 pasaron.
- E2E real: 1/1 paso contra `http://localhost:5000`.
- E2E real confirmo `totalCampos=16`, `totalCamposVisibles=8`, `crear.fieldsCount=8` y `editar.fieldsCount=8`.
- Evidencia E2E: `Tools/e2e-agent/reports/scrum-332-terceros-formulario-live/summary.json`.
