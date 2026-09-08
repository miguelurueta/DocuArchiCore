# Prompt FE-04 — Finalización explícita

## Rol

Actúa como desarrollador frontend React/TypeScript senior. Habilita la experiencia de un conector `Final` sólo después de que el motor de Backend 05 haya materializado su semántica y auditoría.

## Dependencias

- FE-03 integrado y estable para `Normal`.
- Backend Prompt 05 terminado.
- D-03 define qué estado constituye el final y D-05 aprueba el contrato de idempotencia/auditoría.
- Backend 05 extiende el mismo `POST /api/workflow/tareas/{idTarea}/terminaciones`, con `tokenVersion` e `Idempotency-Key`, sin una ruta paralela para `Final`.
- El contrato de respuesta diferencia explícitamente `Final` de `Normal` y garantiza que un final no tiene sucesora activa.

## Objetivo

Presentar una confirmación inequívoca de finalización basada en el conector seleccionado, ejecutar el mismo protocolo idempotente del comando y reconciliar el usuario con un resultado terminal confirmado.

## Alcance

1. Extender el selector/preparación para identificar un conector `Final` permitido; no inferir final por ausencia de destino, texto del botón o comportamiento legacy.
2. Crear una confirmación específica que comunique las consecuencias seguras expuestas por el API: cierre de tarea, finalización de instancia/ruta y actualización documental sólo si aplica. No mostrar valores internos ni mensajes de infraestructura.
3. Reutilizar el service/hook de comando y su ciclo de `Idempotency-Key`, pero tipar el resultado final de manera explícita: sin tarea sucesora activa.
4. Tras éxito, invalidar preview y refrescar el contexto documental de Radicación; actualizar o cerrar la región de transiciones según el resultado y mostrar resumen/auditoría sólo si el API lo provee. No ofrecer reapertura ni una acción inversa.
5. Si el API responde que final no está habilitado, que el token está obsoleto o que la operación es idempotente/conflictiva, presentar error seguro y refrescar preview antes de otra acción.
6. Mantener `Automatico` y `Reasignacion` diferidos, aun si aparecen en preview.

## Prohibiciones

- No reutilizar el botón legacy **Finalizar** como una acción fija.
- No cerrar el panel, quitar la fila ni crear un comprobante local antes de éxito confirmado.
- No ejecutar ni observar directamente eventos `FINALIZAR`, outbox, correo o notificaciones.
- No implementar reapertura desde el flujo ordinario.

## Pruebas requeridas

- Un `Final` muestra confirmación específica y usa la misma disciplina de idempotencia que `Normal`.
- Éxito final no deja sucesora activa visible ni permite nueva confirmación desde el detalle cerrado.
- Conflicto, veto, regla incumplida y token obsoleto no alteran el contexto o documentos de Radicación ni generan éxito local.
- `Automatico`/`Reasignacion` siguen inaccesibles para escritura.

## Criterios de aceptación

- La finalización depende del tipo declarativo del servidor y de D-03, nunca de convenciones UI.
- El resultado visual coincide con un final confirmado y auditado por Backend 05.
- No se introducen acciones de correo, scripts, outbox o reapertura en React.
