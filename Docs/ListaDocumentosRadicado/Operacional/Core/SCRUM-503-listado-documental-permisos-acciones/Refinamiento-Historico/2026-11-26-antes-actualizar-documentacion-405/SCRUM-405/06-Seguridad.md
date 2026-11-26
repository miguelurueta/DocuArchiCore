# Seguridad

## Fronteras de confianza

| Dato/decisión | Fuente confiable | Tratamiento |
|---|---|---|
| Identidad, login y aliases | claims del JWT validados por el controller | no se aceptan desde el body |
| Radicado, ruta, tarea y tipo | request no confiable | normalizar y contrastar en Repository |
| Gabinete y campo | contexto canónico del backend | valores del browser no autorizan; conflicto produce 409 |
| Acceso RADICACION | `IdUsuarioRadicador` y propiedad persistida | 403 si el radicado existe pero no pertenece al usuario |
| Acceso WORKFLOW | `usuarioid` autenticado → identidad Workflow; asignación y estados vigentes de la tarea | 403 si ruta, actividad, estados o asignación no cumplen el modo |
| `CanDelete` | pipeline de restricciones por fila | fail-closed; no sustituye la validación DELETE |

El controller está protegido con `[Authorize]`. Un token ausente o inválido termina en 401; claims obligatorios ausentes o inválidos producen 403. La diferenciación 403/404 ocurre sin devolver SQL, tablas, aliases, claims o datos sensibles.

## Persistencia y salida

Las consultas usan `IDapperCrudEngine` y `QueryOptions`; los valores se parametrizan. El único identificador dinámico de Workflow se valida antes de formar el nombre de tabla. Las respuestas se encapsulan en `AppResponses<object>` con código funcional, mensaje seguro y `requestId`; `ex.Message`, stack traces y cadenas de conexión quedan fuera del contrato.

## Controles negativos

- No hay fallback silencioso entre RADICACION y WORKFLOW.
- `wf_gestion_tarea_usuario` no autoriza: un historial propio sobre una tarea actualmente ajena continúa denegado.
- CONSULTA no acepta módulos operacionales ni anuncia eliminación.
- Una fila incompleta, una evaluación fallida o una política desconocida produce `CanDelete=false`.
- El listado no ejecuta borrado y no existe un segundo endpoint DELETE.
- Logs y evidencia no deben contener JWT, Authorization, contraseñas, SQL, contenido documental ni radicado completo.
