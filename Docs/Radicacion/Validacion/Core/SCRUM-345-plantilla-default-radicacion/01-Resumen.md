# SCRUM-345 - Plantilla default de radicacion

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

## Resultado funcional

El frontend puede obtener `idPlantillaRadicado` de la fuente real `system_plantilla_radicado.util_default_radicado = 1` y luego consumir `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`.

