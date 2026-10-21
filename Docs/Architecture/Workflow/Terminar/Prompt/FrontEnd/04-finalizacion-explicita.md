# Prompt FE-04 — Presentación del resultado final confirmado

## Rol

Actúa como desarrollador frontend React/TypeScript senior. Completa la presentación y
reconciliación de un resultado `tipo=Final` confirmado por backend. No crea otra
ejecución ni clasifica conectores antes del POST; el nombre histórico del archivo se
conserva para mantener enlaces.

## Dependencias

- FE-03 construido y probado para el comando común y sus resultados Normal/Final según el [orden canónico](README.md).
  FE-RT-01 activa después este núcleo desde Radicación mediante la política.
- Backend Prompt 05 terminado.
- D-03 define qué estado constituye el final y D-05 aprueba el contrato de idempotencia/auditoría.
- Backend 05 extiende el mismo `POST /api/workflow/tareas/{idTarea}/terminaciones`, con `tokenVersion` e `Idempotency-Key`, sin una ruta paralela para `Final`.
- El contrato de respuesta diferencia explícitamente `Final` de `Normal` y garantiza que un final no tiene sucesora activa.

## Objetivo

Presentar el resultado terminal inequívoco después de recibir `tipo=Final`, sin tarea
sucesora activa, reutilizando el comando y la confirmación neutral de FE-03.

## Alcance

1. Identificar Final exclusivamente en el resultado exitoso validado del POST mediante
   `tipo`; no por el conector, nombre, destino ni ausencia de sucesora por sí sola.
2. Antes del envío mantener la confirmación neutral de FE-03. Después del éxito mostrar
   «Tarea Workflow finalizada» y las consecuencias que el resultado confirme. No afirmar
   cierre de instancia/ruta o actualización documental si el contrato no lo demuestra.
3. Reutilizar el service/hook de comando y su ciclo de `Idempotency-Key`, pero tipar el resultado final de manera explícita: sin tarea sucesora activa.
4. Tras éxito, invalidar preview y emitir el resultado final tipado al consumidor. FE-RT-01 sincroniza el contexto de Radicación y actualiza o cierra la región según ese resultado; no importar contextos de Radicación en el núcleo. Mostrar resumen/auditoría sólo si el API lo provee. No ofrecer reapertura ni una acción inversa.
5. Para fallos contractuales, token obsoleto o conflicto, presentar error seguro y
   refrescar antes de otra acción. Replay exitoso no es conflicto: presentar el mismo
   resultado terminal. Una alarma de notificación no revierte el éxito ni autoriza reenviar.
6. No introducir comandos Automatico/Reasignacion ni inferir etiquetas que el GET no publica.

## Prohibiciones

- No equiparar un conector `Final` con `CloseRadication`: Final usa tarea, conector y
  `/terminaciones`; FE-RT-13 usa identidad de Radicación y `/cierre`, sin este selector.

- No reutilizar el botón legacy **Finalizar** como una acción fija.
- No cerrar el panel, quitar la fila ni crear un comprobante local antes de éxito confirmado.
- No ejecutar ni observar directamente eventos `FINALIZAR`, outbox, correo o notificaciones.
- No implementar reapertura desde el flujo ordinario.

## Pruebas requeridas

Probar ahora el núcleo y su resultado; completar pruebas del contexto y documentos del
consumidor al integrarlo mediante FE-RT-01. No declarar esas pruebas aprobadas antes
de disponer del recorrido real.

- La confirmación anterior al POST no anticipa Normal/Final. Un response Final muestra
  el resultado terminal y usa el mismo comando e intención de FE-03.
- Éxito final no deja sucesora activa visible ni permite nueva confirmación desde el detalle cerrado.
- Conflicto, veto, regla incumplida y token obsoleto no alteran el contexto o documentos de Radicación ni generan éxito local.
- `Automatico`/`Reasignacion` siguen inaccesibles para escritura.

## Criterios de aceptación

- La presentación terminal depende de `tipo=Final` del resultado servidor y de D-03,
  nunca de una clasificación local o de un campo no publicado en el preview.
- El resultado visual coincide con un final confirmado y auditado por Backend 05.
- No se introducen acciones de correo, scripts, outbox o reapertura en React.
