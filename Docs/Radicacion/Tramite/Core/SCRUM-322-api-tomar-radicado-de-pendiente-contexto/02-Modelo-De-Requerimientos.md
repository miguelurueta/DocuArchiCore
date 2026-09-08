# Modelo De Requerimientos

## Objetivo Funcional

Permitir que frontend tome un radicado pendiente y navegue a Documentos solo cuando backend confirme que el registro quedo activo en `estado = 0`.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario gestion documental | Ejecuta la accion tomar/asignar pendiente. |
| Frontend pendientes | Invoca el endpoint y refresca listado/contador/contexto. |
| Backend radicacion | Valida estado, pertenencia, activo existente y workflow. |
| Workflow documental | Provee o conserva `id_tarea_workflow`. |

## Precondiciones

- JWT valido.
- Claims `defaulalias` y `usuarioid` presentes.
- `defaulaliaswf` presente cuando se requiere crear workflow.
- Registro existe en `ra_rad_estados_modulo_radicacion`.
- Registro pertenece al usuario radicador relacionado al usuario gestion.

## Reglas De Negocio

| ID | Regla |
|---|---|
| RN-01 | Solo se toma si `estado = 1`. |
| RN-02 | El destino siempre es `estado = 0`. |
| RN-03 | Si existe otro activo `estado = 0`, se bloquea la operacion. |
| RN-04 | Si no hay `id_tarea_workflow`, backend debe obtenerlo antes de activar. |
| RN-05 | Si falla workflow, no se actualiza estado. |
| RN-06 | Frontend no envia usuario, alias, plantilla ni radicador. |

## Criterios De Aceptacion

- Existe `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar`.
- Retorna `AppResponses<TomarRadicadoPendienteResponseDto>`.
- Success retorna `EstadoAnterior=1`, `EstadoActual=0`, `DestinoPostRegistro=documentos`.
- Error por activo existente retorna `RADICACION_TOMAR_PENDIENTE_ACTIVE_EXISTS`.
- Error por estado invalido no modifica DB.
- Tests focales y E2E real quedan registrados.
