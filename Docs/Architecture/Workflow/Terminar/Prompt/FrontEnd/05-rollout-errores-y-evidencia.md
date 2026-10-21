# Prompt FE-05 — Rollout, errores y evidencia

## Rol

Actúa como desarrollador frontend senior con foco en calidad y confiabilidad. Endurece la integración React de Workflow / Terminar para acompañar el rollout de Backend 07, sin otorgar al navegador control del rollout.

## Dependencias

- FE-01 a FE-04 terminados para los tipos habilitados.
- FE-RT-01 compuesto con el núcleo y el ítem 10 incorporado verificado. Para certificar
  la experiencia completa de Radicación, FE-RT-13 y SCRUM-422 disponibles y probados.
  Seguir el [orden canónico](README.md); registrar bloqueos por capacidad sin declarar
  aprobado el conjunto ni impedir pruebas independientes.
- Preview GET y comando POST existen en el código revisado. DryRun, flags de Backend 07 y `WORKFLOW_TRANSITION_FEATURE_DISABLED` no están acreditados: registrarlos como capacidades pendientes, no como dependencias satisfechas ni endpoints que React deba inventar.
- La habilitación por tenant, ruta, grupo o usuario sigue evaluada y auditada en servidor.

## Objetivo

Lograr que la interfaz sea segura frente a cambios de disponibilidad, conflictos, gates y errores de red; aportar evidencia de pruebas de cliente sin ejecutar el motor nuevo y el legado sobre una misma tarea.

## Alcance

1. Normalizar en el módulo `Workflow / Terminar` y su consumidor Radicación / Documentos la presentación de `errors[].Code`, `errors[].UserMessage` y `meta.RequestId` con `shared/api/appResponseError.ts`. Verificar el casing HTTP real antes del adaptador. Diagnósticos sólo mediante lista permitida de datos sanitizados; nunca volcar Axios, cuerpos completos ni excepciones crudas. No inventar un requestId que se presente como correlación del servidor.
2. Manejar los estados de preview/comando publicados: sin acceso, tarea inactiva/no encontrada, conector no disponible, regla incumplida, conflicto de concurrencia, key incompatible y atomicidad no disponible. Los escenarios de flags/DryRun quedan pendientes de contrato e implementación backend.
3. Ante cambios de disponibilidad o conflicto, bloquear sólo la acción afectada, permitir volver/refrescar y nunca ejecutar una llamada al legado como fallback.
4. Si el API expone Preview o DryRun para usuarios autorizados, tratarlos como estados de lectura/validación visibles. React no activa flags, no manda alcance de tenant/ruta/grupo/usuario ni puede solicitar escritura por medio de DryRun.
5. Añadir instrumentación de cliente mínima y sanitizada: nombre de interacción, resultado, duración, `requestId`, `Code` y tipo de transición sólo cuando lo publique el resultado POST; no registrar cuerpos, claves completas de idempotencia, texto documental, correos, tokens ni datos personales innecesarios.
6. Actualizar documentación del módulo y pruebas de regresión. Antes de un E2E real, inventariar el recorrido con la herramienta E2E establecida por el repositorio; usar entorno y datos autorizados.

## Matriz mínima de pruebas

Además de las pruebas Workflow, ejecutar las de FE-RT-01 y FE-RT-13 sin duplicar sus
servicios ni suites. Esta consolidación no pospone seguridad ni pruebas focales de los
cortes anteriores. Separar evidencia con mocks de E2E real y mantener referencias a
comandos, resultados, commits y gates backend por recorrido.

| Caso | Resultado esperado |
|---|---|
| 403 acceso denegado | Mensaje seguro y sin fallback legacy. No inferir que significa flag deshabilitado. |
| Flags / DryRun / feature-disabled | Pendientes de backend; pruebas condicionales tras verificar contrato, sin declarar PASS actual. |
| 404 tarea inactiva | Región de transiciones bloqueada y Documentos preservado. |
| 409 token o concurrencia | Sin éxito local; preview se refresca antes de nuevo intento. |
| 422 regla | Presentar Code/UserMessage seguros y conservar trabajo local permitido. El contrato actual no acredita una colección detallada de violaciones; no fabricarla. |
| 503 atomicidad | No se reintenta automáticamente ni se altera el contexto o panel de Documentos. |
| Reintento misma key | Recuperación explícita del mismo comando y payload ante resultado incierto; sin doble envío concurrente ni nueva key automática. Workflow usa `meta.Status=replayed`, no un booleano `replayed`. |
| Final exitoso | Sin sucesora activa y sin acción de reapertura. |
| Navegación/teclado | Modal, foco, cancelación y retorno accesibles. |
| Política CloseRadication | Sólo acción de cierre; ningún preview ni POST Workflow. |
| Política gestionada | Confirmación de destino; sin selector ni conector sintético. |
| Política de selección | AppTable sin clasificación inventada; confirmación neutral y comando común. |
| Resultado Normal/Final | Backend clasifica; UI usa tipo del response, sin anticiparlo ni reenviar un Final. |
| Sin tarea o gabinete | Guardias Workflow/documentales no ocultan el cierre autorizado. |
| Cambio de modo | Limpia selección e intención obsoletas, sin dos acciones ejecutables. |
| Éxito de cada recorrido | Sincronización explícita del contexto, sin estado anterior rehidratado. |
| Capacidad backend ausente | Recorrido correspondiente bloqueado; sin sustitución por otro modo. |
| Serialización | Preview PascalCase; resultado POST con nombres explícitos camelCase y `modoConsistencia` numérico según contrato actual. No asumir configuración global camelCase ni enum textual. |
| Advertencia de notificación | `meta.Status=completed_with_notification_warning` conserva el éxito de la operación; no repetir el comando ni presentar correo entregado sin evidencia. |

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Este prompt adapta el consumidor; no modifica APIs ni certifica su diagnóstico. En la revisión de este corte declarar `apiErrorReview.scope=not_applicable` con esa justificación.

Las brechas backend observadas (pérdida de causa/violaciones y correlación no acreditada entre respuesta y logs) quedan pendientes de corrección y verificación. Si se traspasa una modificación de errores a repos hermanos, incluir [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): preservar contratos y causa, sanitizar antes de truncar y exigir pruebas de HTTP serializado, compatibilidad, correlación y Production, con rutas de evidencia y commits revisados en `architecture-review.json.apiErrorReview`. Ni mocks, compilación ni `prompt-review` acreditan ese cumplimiento. No ordenar una migración general de APIs.

## Restricciones críticas

- Un flag de interfaz, variable de URL o local storage no puede habilitar el motor.
- No comparar ambos motores haciendo dos escrituras sobre la misma tarea, ni en E2E ni manualmente.
- El mensaje de red genérico no sustituye `UserMessage` si la respuesta incluye error funcional seguro.
- La observabilidad de React complementa, pero no reemplaza, auditoría, idempotencia, flags ni telemetría de Backend 07; tampoco altera el contexto documental de Radicación.

## Entregable

Entregar archivos modificados, matriz de pruebas, comandos reales de `npm test -- <focales>` y `npm run build`, resultados, limitaciones de ambiente/E2E, y referencia a los gates backend que condicionan la habilitación. Documentar explícitamente que el frontend no tiene una ruta legacy de fallback ni capacidad de activar flags.
