# Resultado — SCRUM-416

Antes, tomar pendiente recuperaba Workflow para cualquier módulo y permitía que la tarea del request evitara la resolución de servidor. Ahora la configuración util_tipo_modulo_envio del trámite determina el recorrido:

| Módulo | Comportamiento |
|---|---|
| 2 con tarea persistida positiva | Reutiliza sin provisionador; ignora hint; no requiere alias WF para reutilizar. |
| 2 sin tarea | Recupera con datos de servidor; exige tarea positiva antes de activar. |
| 3 | Activa estado 1→0 sin Workflow; devuelve tarea null; preserva columna incidental. |
| Otro o relación ausente | Rechaza con descripción, sin recuperar ni actualizar. |

Se mantienen pertenencia, plantilla, estado y comprobación de otro activo. FORBIDDEN devuelve403; demás rechazos conservan400 y catch HTTP500. Una fila actualizada confirma éxito; cero es concurrencia y más de una es integridad.

La cadena de consultas y registro conserva causas disponibles y proyecta descripciones seguras en Metadata. Se sustituyó la prueba de integración vacía por una ejecutable. Excepción mínima al límite inicial: una línea Cause=ex en UpdateDynamicWithValidationAsync tras reproducir la pérdida en E2E real. No cambia SQL, firma, validación ni JSON del motor.

Sin cambios React, DDL productivo, reglas del registro inicial/Enviar pendiente ni transacción distribuida. Integración remota completada y Jira Finalizado; evidencia en evidencias/closure.json.
