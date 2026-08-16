# Prompt FE-05 — Rollout, errores y evidencia

## Rol

Actúa como desarrollador frontend senior con foco en calidad y confiabilidad. Endurece la integración React de Workflow / Terminar para acompañar el rollout de Backend 07, sin otorgar al navegador control del rollout.

## Dependencias

- FE-01 a FE-04 terminados para los tipos habilitados.
- Backend Prompt 07 provee comportamiento de Preview/DryRun/flags y el error `WORKFLOW_TRANSITION_FEATURE_DISABLED` (`403`) documentado.
- La habilitación por tenant, ruta, grupo o usuario sigue evaluada y auditada en servidor.

## Objetivo

Lograr que la interfaz sea segura frente a cambios de disponibilidad, conflictos, gates y errores de red; aportar evidencia de pruebas de cliente sin ejecutar el motor nuevo y el legado sobre una misma tarea.

## Alcance

1. Normalizar en el módulo `Workflow / Terminar` y su consumidor Radicación / Documentos la presentación de `Code`, `UserMessage` y `requestId` con `shared/api/appResponseError.ts`. Mantener los detalles técnicos sólo en diagnósticos locales explícitamente habilitados.
2. Manejar los estados de preview/comando definidos por el API: sin acceso, tarea inactiva/no encontrada, conector no disponible, regla incumplida, conflicto de concurrencia, key incompatible, atomicidad no disponible y flag no habilitado.
3. Ante cambios de disponibilidad o conflicto, bloquear sólo la acción afectada, permitir volver/refrescar y nunca ejecutar una llamada al legado como fallback.
4. Si el API expone Preview o DryRun para usuarios autorizados, tratarlos como estados de lectura/validación visibles. React no activa flags, no manda alcance de tenant/ruta/grupo/usuario ni puede solicitar escritura por medio de DryRun.
5. Añadir instrumentación de cliente mínima y sanitizada: nombre de interacción, resultado, duración, `requestId`, `Code` y tipo de transición; no registrar cuerpos, claves completas de idempotencia, texto documental, correos, tokens ni datos personales innecesarios.
6. Actualizar documentación del módulo y pruebas de regresión. Antes de un E2E real, inventariar el recorrido con la herramienta E2E establecida por el repositorio; usar entorno y datos autorizados.

## Matriz mínima de pruebas

| Caso | Resultado esperado |
|---|---|
| `WORKFLOW_TRANSITION_FEATURE_DISABLED` / 403 | Mensaje seguro, no hay fallback legacy ni mutación; no se infiere el alcance del flag. |
| 404 tarea inactiva | Región de transiciones bloqueada y Documentos preservado. |
| 409 token o concurrencia | Sin éxito local; preview se refresca antes de nuevo intento. |
| 422 regla | Se presentan violaciones seguras y se conserva el trabajo local permitido. |
| 503 atomicidad | No se reintenta automáticamente ni se altera el contexto o panel de Documentos. |
| Reintento misma key | Sólo para mismo comando, una vez y con resultado confirmado. |
| Final exitoso | Sin sucesora activa y sin acción de reapertura. |
| Navegación/teclado | Modal, foco, cancelación y retorno accesibles. |

## Restricciones críticas

- Un flag de interfaz, variable de URL o local storage no puede habilitar el motor.
- No comparar ambos motores haciendo dos escrituras sobre la misma tarea, ni en E2E ni manualmente.
- El mensaje de red genérico no sustituye `UserMessage` si la respuesta incluye error funcional seguro.
- La observabilidad de React complementa, pero no reemplaza, auditoría, idempotencia, flags ni telemetría de Backend 07; tampoco altera el contexto documental de Radicación.

## Entregable

Entregar archivos modificados, matriz de pruebas, comandos reales de `npm test -- <focales>` y `npm run build`, resultados, limitaciones de ambiente/E2E, y referencia a los gates backend que condicionan la habilitación. Documentar explícitamente que el frontend no tiene una ruta legacy de fallback ni capacidad de activar flags.
