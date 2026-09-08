# SCRUM-345 / SCRUM-346 - Plantilla default de radicacion

## Objetivo

Exponer un endpoint backend liviano para consultar la plantilla default de radicacion sin depender del menu del dashboard y sin modificar el contrato existente de `GET /api/PlantillaRadicado/listaPlantilla`.

## Alcance

| Area | Decision |
|---|---|
| API | Agrega `GET /api/PlantillaRadicado/plantilla-default`. |
| DTO | Agrega `PlantillaRadicacionDefaultDto` con solo id, nombre y tipo. |
| Service | Encapsula la consulta de plantilla default y normaliza errores. |
| Repository | Reutiliza `ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault`. |
| DI | Registra el service en `AddRadicacionCore`. |
| E2E | Valida login real, API real, DB real y reutilizacion del id en validacion dinamica. |
| SCRUM-346 | Finaliza la exposicion HTTP y reactiva pruebas de controller que estaban omitidas por firma anterior. |

## Resultado funcional

El frontend puede llamar directamente `GET /api/PlantillaRadicado/plantilla-default` y obtener `idPlantillaRadicado`, `nombrePlantilla` y `tipoPlantilla` desde la fuente real `system_plantilla_radicado.util_default_radicado = 1`.

## Cierre SCRUM-346

SCRUM-346 no introduce un nuevo DTO, service ni repository. El cierre confirma que el endpoint esta expuesto en `PlantillaRadicacionController`, que usa `defaulalias`, delega en `IPlantillaRadicacionDefaultService` y mantiene `GET /api/PlantillaRadicado/listaPlantilla` sin cambios funcionales.
