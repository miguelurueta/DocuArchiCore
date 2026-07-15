# SCRUM-338 - Fix RawSelect actividad inicio flujo

## SCRUM

SCRUM-338

## Modulo

Workflow / Flujo, consumido desde el flujo de radicacion.

## Objetivo

Corregir el error SQL en la funcion migrada `Solicita_datos_actividad_inicio_flujo` sin cambiar contratos publicos ni comportamiento legacy.

## Repos impactados

| Repo | Impacto |
|---|---|
| `MiApp.Repository` | Ajuste quirurgico en `SolicitaDatosActividadInicioFlujoRepository`. |
| `DocuArchiCore` | Prueba unitaria focal y documentacion tecnica. |

## Alcance

- Cambiar la proyeccion de columnas de `Columns` a `RawSelect` para conservar `COALESCE(ID_USUARIO_WORKFLOW, 0)`.
- Mantener filtros, tabla, alias, `Limit` y manejo de respuesta.
- Validar `QueryOptions` con prueba unitaria.

## Fuera de alcance

- No se modifica `DapperCrudEngine`.
- No se modifican controllers, services, DTOs, models ni DI.
- No se crea API nueva.

## Riesgos residuales

La prueba focal puede quedar bloqueada si existe un proceso `DocuArchi.Api` ejecutandose y bloqueando DLLs de salida. En ese caso debe registrarse el proceso y reintentar con el host detenido.
