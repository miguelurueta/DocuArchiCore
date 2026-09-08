# Modelo de requerimientos

## Objetivo

Resolver la acción permitida, sin ejecutarla y sin depender del compilador dinámico legacy.

## Actores

Usuario autenticado, API Radicación, datos DA y, en los modos aplicables, el módulo Workflow.

## Precondiciones

Autenticación válida, feature habilitada para el piloto, claims DA/usuario válidos y estado seleccionado existente.

## Postcondiciones

Se devuelve una política o un error sanitizado. No se modifica ningún estado, tarea ni destino.

## Reglas

Aplican pertenencia, estado seleccionable, coherencia de plantillas y la matriz de modos descrita más adelante.

## Flujo

Validar bandera y claims; verificar pertenencia; leer configuración; seleccionar modo; consultar el puerto Workflow sólo si el modo lo exige.

## Criterios

La respuesta debe conservar `AppResponses<T>`, `Code`, `UserMessage` y `requestId`; ninguna lectura puede producir una escritura.

## Fuera De Alcance

Los comandos de cierre, la resolución real de conectores/destinos y la transacción Workflow pertenecen a los Prompts 01–03.

| Requisito | Política implementada | Evidencia |
|---|---|---|
| Consulta sin efectos | La API sólo compone `RadicationCompletionPolicyDto`. | Controller, servicio y repositorio no contienen comandos de escritura. |
| Autorización | El usuario de gestión debe resolver al usuario radicador relacionado y ser dueño de la fila. | `IRemitDestInternoR` + `IdUsuarioRadicador`. |
| Configuración efectiva | Se lee una fila de `ra_rad_estados_modulo_radicacion` con tipo de documento. | Repositorio parametrizado con `QueryOptions`. |
| Error seguro | Fallos devuelven `AppResponses<T>` con `Code`, `UserMessage` y `requestId`. | Catálogo/factory de errores. |
| Activación segura | La funcionalidad está apagada por defecto. | `RADICACION_TERMINATION_POLICY=false`. |

## Matriz de decisión

| Módulo de envío | Requiere respuesta | Modo | Resultado P00 |
|---:|---:|---|---|
| 2 | 1 | `WorkflowManagedDestination` | Delega al puerto Workflow; sin adaptador real, error controlado. |
| 2 | otro | `WorkflowConnectorSelection` | Devuelve sólo preview de transiciones si Workflow lo autoriza. |
| 3 | cualquiera | `CloseRadication` | Devuelve acción declarativa; no ejecuta el cierre. |
| otro o datos incoherentes | cualquiera | ninguno | Falla cerrada. |

La plantilla en el estado y la plantilla del tipo de documento deben coincidir. La discrepancia devuelve `RADICACION_COMPLETION_POLICY_CONFLICT`.
