# SQL y rollback

## Impacto de datos

SCRUM-405 no agrega tablas, columnas, índices, procedimientos ni migraciones; tampoco ejecuta DML de negocio durante el listado. Las consultas se realizan mediante `IDapperCrudEngine` y `QueryOptions` sobre estructuras existentes.

| Fuente | Propósito | Filtros relevantes |
|---|---|---|
| Radicación | Resolver radicado y gabinete autorizado | `consecutivo_radicado`, `id_usuario_radicado`, tipo opcional |
| Workflow | Resolver ruta, tarea vigente, estados y gabinete | ruta validada, `idTareaWorkflow`, radicado; identidad y modo se evalúan en Service |

La consulta SCRUM-407 une `estados_tarea_workflow etw` con `DAT_ADIC_TAR{Nombre_Ruta} DAT` por `Inicio_Tareas_Workflow_id_Tarea`. Lee `Fecha_Seleccion`, `Fecha_Fin`, `estado_tarea`, `Id_Actividad`, `Id_Usuario` y `ESTADO_ACTIVIDA_MODULO_RAD` desde `etw`; lee `RADICADO`, `ID_GABINETE` y `estado_modulo_radicado` desde `DAT`. El nombre de tabla proviene exclusivamente de `rutas_workflow` y pasa la expresión segura antes de formar el identificador; la tarea se filtra mediante parámetros y no se aplica `LIMIT 1`.
| `configuracion_gabinete` / `detalle_gabienete` | Resolver gabinete y confirmar `ENLASE` | configuración única y campo canónico |
| Gabinete documental | Listar filas y total | gabinete validado, `ENLASE`, filtros whitelist, orden y paginación |

No se documenta SQL para copiar/pegar porque la implementación parametrizada es la fuente de verdad y los nombres dinámicos dependen del contexto autorizado.

## Rollback técnico

1. Retirar la ruta/controller operacional de API y su registro modular de DI.
2. Revertir el servicio operacional y las ampliaciones de autorización de contexto en Services/Repository.
3. Mantener intacta la ruta CONSULTA con `CONSULTA`, `documentsOnly` y `CanDelete=false`.
4. Ejecutar build, pruebas de contexto/listado y una regresión live de CONSULTA.

No existe rollback de base de datos. Si sólo falla la UI futura, debe deshabilitarse el consumidor operacional sin cambiar la política de CONSULTA ni habilitar capacidades localmente.
