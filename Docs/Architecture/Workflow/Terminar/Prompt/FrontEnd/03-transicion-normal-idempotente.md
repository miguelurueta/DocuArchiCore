# Prompt FE-03 — Transición normal idempotente

## Rol

Actúa como desarrollador frontend React/TypeScript senior. Integra el comando de escritura sólo para conectores `Normal`, conservando el control autoritativo en Backend 03.

## Dependencias y gates

- FE-01 y FE-02 completados.
- Backend Prompt 03 disponible: `POST /api/workflow/tareas/{idTarea}/terminaciones`.
- G-01 y G-04 aprobados para el alcance servidor que expone la transición.
- El preview de BE-01 entrega `tokenVersion` opaco y el contrato define de manera exacta los campos funcionales permitidos.

No habilitar una mutación si alguno de estos elementos falta. React no simula atomicidad ni decide fallback a consistencia eventual.

## Objetivo

Ejecutar una sola transición `Normal` confirmada por el servidor, resistente a doble clic y reintento de red, y reconciliar el contexto y la región de Documentos de Radicación sólo después de recibir un resultado confiable.

## Alcance

1. Crear tipos request/response y un service de dominio que haga el POST mediante `clienteApi`. El body contiene únicamente `idConector`, `tokenVersion` y los campos autorizados por el contrato; `Idempotency-Key` se envía como header obligatorio.
2. Implementar un hook de mutación React Query, por ejemplo `useCompleteWorkflowTask`, dueño del ciclo de la intención: clave, payload canónico, estado pending, éxito, conflicto y reintento explícito.
3. Generar una `Idempotency-Key` con `crypto.randomUUID()` al abrir la confirmación de una intención concreta. Reusar exactamente esa clave para el mismo payload ante reintento de transporte. Si cambia tarea, conector o dato funcional, desecharla y generar una nueva sólo tras nueva confirmación del usuario.
4. Deshabilitar acciones de selección/confirmación mientras la mutación esté pendiente; no enviar una segunda solicitud por doble clic, Enter repetido o cierre/apertura de modal.
5. Antes de mutar, exigir preview vigente y conector `Normal` permitido. Después de éxito, invalidar o refrescar la query de preview y el estado autoritativo de Radicación que alimenta `RadicacionDocumentalContext`/`RadicacionDocumentosContext`; actualizar la región de Documentos o navegar sólo según el resultado confirmado (tarea sucesora o tarea cerrada).
6. Para `409`, `422` o `503`, conservar la intención de manera segura, mostrar `UserMessage`, `Code` y `requestId`, y obligar a refrescar preview antes de una nueva intención. No repetir automáticamente con otra key.
7. Informar éxito solamente con datos del response: tarea cerrada, sucesora cuando exista, correlación/auditoría segura y estado DA seguro que el contrato exponga. No afirmar correo, outbox entregado ni certificado generado.

## Restricciones críticas

- Nunca enviar usuario, alias, destino, actividad, ruta, estado, permiso, flag ni modo de consistencia.
- `Final`, `Automatico` y `Reasignacion` deben permanecer sin POST en este prompt.
- Ningún update optimista puede cambiar el contexto documental, retirar documentos, alterar `idTareaWorkflow` ni decir que la tarea terminó antes de respuesta exitosa del API.
- No usar la ruta WebForms/Batch como fallback ante 404, 409, 422, 503 o error de red.
- Reutilizar el parser compartido de `AppResponses`; no mostrar `error.message` técnico como mensaje de negocio.

## Pruebas requeridas

- Service: URL, body allowlisted, header `Idempotency-Key` y response tipado.
- Hook: bloqueo de doble envío, misma key en reintento del mismo payload, nueva key tras cambio de intención, y sin mutación para preview obsoleto/no permitido.
- Errores: 403, 404, 409, 422 y 503 presentan mensaje seguro y correlación; conflicto invalida/refresca preview.
- Integración: éxito normal refresca el contexto documental de Radicación y no presenta una tarea sucesora para un resultado que no la contiene.

## Criterios de aceptación

- Una intención de usuario produce como máximo un comando HTTP con una key estable, salvo reintento explícito del mismo comando.
- La pantalla sólo cambia estado operativo después de confirmación del servidor.
- La UI no puede convertir un conector no normal en una transición de escritura.
- Build y pruebas focales quedan reportados junto con los gates requeridos.
