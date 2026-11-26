# Seguridad

## Ampliación vigente SCRUM-503

Se conserva autenticación, aislamiento y los controles WF/RA existentes. PR/DA/MIG acreditan referencias persistidas de su origen sin agregar concesiones nuevas de firma, versiones o reemplazo en el listado. El menú no es autoridad; cada módulo valida y ejecuta su operación. Producción parte del contexto con expediente de su módulo, sin duplicar aquí reglas de niveles o estados.

El predicado canónico ENLASE (WF/RA) o ID (PR/DA/MIG) queda fijado en servidor para filas y total. Campos internos `IdDocumentoResuelto/CamposGabineteResueltos` no se enlazan desde JSON y se limpian antes de resolver. No confiar en filtros, gabinete, origen o IDs del cliente como prueba de acceso. Mantener ID/gabinete/origen/contexto aunque `CanDelete=false`; no usar ese valor para ocultar otras opciones.

Se preserva la causa interna con exclusión de serialización y se publican únicamente códigos/detalles controlados conforme a ERR-01..08. [Contrato vigente](05-Contratos-Api.md), [referencias propias](../SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md) y [evidencia de aislamiento/sanitización](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/025-resolutores-referencias-pruebas.json).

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
- Los logs no contienen JWT, Authorization, contraseñas, SQL, contenido documental ni radicado completo. Las evidencias compartibles omiten secretos/contenido; el manifiesto y los reportes acotados pueden conservar las referencias técnicas y radicados expresamente acordados para reproducir la corrida.
