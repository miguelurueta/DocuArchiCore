# SCRUM-336 - Autocomplete Campos Tercero

SCRUM: SCRUM-336
Modulo: Radicacion / Terceros Remitentes
Objetivo: exponer una API REST para consultar opciones de autocomplete de un campo dinamico de tercero/remitente.

## Decision

Se crea endpoint nuevo:

```text
POST /api/PlantillaRadicado/terceros/campos/autocomplete
```

La API no reutiliza `rowTomSelect`, `ReturnAutoComplete` ni `ParameterAutoComplete`. Usa DTO especifico de dominio para evitar acoplamiento a contratos legacy y para impedir que frontend envie tabla/campo libre como fuente de datos.

## Repos Impactados

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Accion HTTP en `TercerosPlantillaValidacionController`. |
| MiApp.DTOs | Request y option DTO de autocomplete. |
| MiApp.Services | Validacion de request, claims, metadata y orquestacion del caso de uso. |
| MiApp.Repository | Consulta acotada con `DapperCrudEngine` y `QueryOptions`. |
| DocuArchiCore | Pruebas, OpenSpec y documentacion tecnica. |

## Compatibilidad

No modifica `autoCompleteTercero` legacy ni los endpoints CRUD de terceros creados en SCRUM-333, SCRUM-334 y SCRUM-335.
