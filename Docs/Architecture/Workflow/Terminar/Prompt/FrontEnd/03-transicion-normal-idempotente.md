# Prompt FE-03 — Ejecución idempotente del conector seleccionado

## Rol

Actúa como desarrollador frontend React/TypeScript senior. Integra el comando de
transición del conector seleccionado. El backend determina y ejecuta Normal o Final;
React no clasifica la operación antes del POST. Se conserva el nombre histórico del
archivo para mantener enlaces, pero el alcance ya no es «sólo Normal».

## Dependencias y gates

- FE-01 y FE-02 construidos y probados como núcleo según el [orden canónico](README.md).
  La activación operativa en Radicación y su reconciliación pertenecen a FE-RT-01.
- Backend Prompt 03 disponible: `POST /api/workflow/tareas/{idTarea}/terminaciones`.
- Verificar el comportamiento vigente de Normal/Final y sus gates backend. Antes de
  activar el consumidor, probar ambos resultados: no desplegar un cliente que sólo
  sepa procesar Normal cuando el servidor puede devolver Final. FE-04 completa la
  presentación terminal; FE-03 ya valida y emite ambos resultados de forma segura.
- G-01 y G-04 aprobados para el alcance servidor que expone la transición.
- El preview de BE-01 entrega `tokenVersion` opaco y el contrato define de manera exacta los campos funcionales permitidos.

No habilitar una mutación si alguno de estos elementos falta. React no simula atomicidad ni decide fallback a consistencia eventual.

## Objetivo

Ejecutar una sola transición seleccionada y confirmada por el usuario, resistente a
doble clic y reintento. El servidor resuelve Normal/Final; el consumidor reconcilia su
contexto únicamente con el resultado confirmado.

## Autoridad backend y confirmación

Contrastar `WorkflowTerminationPreparationResolver`: el servidor resuelve la actividad
final única de la ruta y compara su identidad con el destino del conector; no usa un
tipo elegido por React. Configuración ausente o ambigua produce rechazo controlado.
No replicar esta comparación, consultar actividades para clasificar ni enviar `tipo`.

Usar una confirmación neutral: «¿Confirmas la transición seleccionada? El servidor
validará y aplicará la operación correspondiente». Mostrar nombre y destino públicos
del preview. No prometer tarea sucesora ni anunciar una finalización antes del POST.
No exigir ampliar el GET con Normal/Final para este recorrido. Una advertencia específica
previa de Final sería un requisito UX adicional con contrato backend propio, fuera de
este ajuste. La evaluación detallada de requisitos de FE-02 sigue siendo una cuestión
separada; no inventar su cumplimiento.

## Alcance

1. Crear tipos request/response y un service de dominio que haga el POST mediante `clienteApi`. Para selección manual, el body contiene exactamente `idConector` y `tokenVersion`; `Idempotency-Key` se envía en header. El DTO actual rechaza campos desconocidos: no añadir `tipo`, `operacion`, destino ni campos funcionales hipotéticos.
2. Implementar un hook de mutación React Query, por ejemplo `useCompleteWorkflowTask`, dueño del ciclo de la intención: clave, payload canónico, estado pending, éxito, conflicto y reintento explícito.
3. Generar una `Idempotency-Key` con `crypto.randomUUID()` cuando el usuario confirma una intención concreta, no al abrir el diálogo. Reusar esa clave para el mismo payload ante reintento de transporte. Si cambia tarea, conector o dato funcional, invalidarla y generar otra sólo tras nueva confirmación. FE-RT-01 consume este ciclo; no genera una segunda llave para el mismo comando Workflow.
4. Deshabilitar acciones de selección/confirmación mientras la mutación esté pendiente; no enviar una segunda solicitud por doble clic, Enter repetido o cierre/apertura de modal.
5. Antes de mutar, exigir preview vigente, conector permitido y confirmación explícita; no exigir una clasificación ausente del preview. Después de éxito, validar `tipo` y el resto del DTO, invalidar preview y emitir el resultado tipado al consumidor. Final debe tener `idTareaSucesora=null`; no inventar sucesora para Normal. FE-RT-01 sincroniza contexto y navegación sin introducir sus dependencias en el núcleo. Un resultado desconocido/contradictorio no se convierte en éxito local ni provoca un POST nuevo: bloquear y reconciliar con información autoritativa.
6. Para `409` o `422`, bloquear la preparación anterior y refrescar preview antes de otra confirmación; una intención nueva exige nueva llave. Para red/`503`, conservar la intención únicamente para un reintento explícito del mismo payload y contexto. Mostrar UserMessage seguro y conservar Code/requestId para soporte. No repetir automáticamente con otra key ni reutilizar una intención invalidada por cambio de política o identidad.
7. Informar éxito solamente con datos del response: tarea cerrada, sucesora cuando exista, correlación/auditoría segura y estado DA seguro que el contrato exponga. No afirmar correo, outbox entregado ni certificado generado.
8. Tratar replay confirmado como éxito; no exigir un booleano `replayed` inexistente
   en el DTO Workflow. Contrastar `meta.Status` y contrato real. Un éxito con
   `completed_with_notification_warning` sigue siendo terminación confirmada: mostrar
   la advertencia segura sin volver a ejecutar el comando.

## Restricciones críticas

- Nunca enviar usuario, alias, destino, actividad, ruta, estado, permiso, flag ni modo de consistencia.
- No ofrecer comandos específicos Automatico/Reasignacion ni inferirlos desde datos
  del preview. Los tipos no soportados los rechaza el servidor; React no fuerza su ejecución.
- Ningún update optimista puede cambiar el contexto documental, retirar documentos, alterar `idTareaWorkflow` ni decir que la tarea terminó antes de respuesta exitosa del API.
- No usar la ruta WebForms/Batch como fallback ante 404, 409, 422, 503 o error de red.
- Reutilizar el parser compartido de `AppResponses`; no mostrar `error.message` técnico como mensaje de negocio.

## Pruebas requeridas

- Service: URL, body allowlisted, header `Idempotency-Key` y response tipado.
- Hook: bloqueo de doble envío, misma key en reintento del mismo payload, nueva key tras cambio de intención, y sin mutación para preview obsoleto/no permitido.
- Errores: 403, 404, 409, 422 y 503 presentan mensaje seguro y correlación; conflicto invalida/refresca preview.
- Núcleo: éxito emite el resultado tipado sin inventar sucesora ni depender de Radicación.
- Un preview sin clasificación permite confirmar una selección autorizada y enviar
  el mismo body mínimo tanto si el servidor devuelve Normal como Final.
- Confirmación previa neutral; `tipo` se usa sólo desde la respuesta validada. Final
  con sucesora o tipo desconocido se trata como respuesta incompatible sin reenviar.
- Replay y éxito con alarma de notificación no producen un segundo comando.
- Integración, a completar con FE-RT-01: éxito sincroniza el contexto documental y no
  presenta una sucesora ausente del response. Registrar pendiente hasta ese corte.

## Criterios de aceptación

- Una intención de usuario produce como máximo un comando HTTP con una key estable, salvo reintento explícito del mismo comando.
- La pantalla sólo cambia estado operativo después de confirmación del servidor.
- La UI no decide Normal/Final ni envía esa decisión; procesa ambos resultados del servidor.
- Build y pruebas focales quedan reportados junto con los gates requeridos.
