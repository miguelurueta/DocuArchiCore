> Corte posterior SCRUM-416: la política vigente separa módulos2/3, tarea nullable y pertenencia403. Ver [documentación propia416](../SCRUM-416-tomar-pendiente-modulos-2-y-3/README.md). Este documento conserva evidencia histórica322.

# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia contratos de listado, contador, estado-activo ni enviar-pendiente.
- El response de `/tomar` reutiliza `RadicacionPendienteContextoDocumentalDto`.
- Frontend puede consumir el response como contexto inmediato para Documentos.

## Riesgos Residuales

| Riesgo | Mitigacion |
|---|---|
| Multiples activos historicos para un usuario | Backend bloquea con `ACTIVE_EXISTS`; E2E evidencio este caso. |
| Workflow sin datos minimos | No se actualiza estado si no hay `idTareaWorkflow` final. |
| Atomicidad entre alias DA/WF | No se promete atomicidad fuerte entre bases distintas; el update ocurre solo despues de obtener tarea. |
| Primera E2E muta activos reales a pendientes | Evidencia documentada; corrida final deja un activo valido. |

## Confirmaciones

- No se consume ASMX.
- No se usa Session legacy.
- No se introduce SQL concatenado con valores dinamicos.
- No se activa Documentos si `estadoActual` no queda en `0`.
