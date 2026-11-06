# SCRUM-487 — Integración principal y E2E real del flujo0128

Rectificaci?n funcional posterior: el estado2797 se confirm? persistido pero no visible en bandeja por actividad130/usuario179. D-07 corrige el c?digo y lo comprueba con0129;0128 no fue reparado. Este documento conserva el resultado hist?rico, sin certificar aceptaci?n de bandeja. Ver [13](13-Correccion-Actividad-Virtual-Y-Bandeja.md) y [14](14-E2E-Actividad-Virtual-Y-Continuidad.md).

Fecha: 2026-11-05. El usuario autorizó «continua» después de revisar el traspaso local y el plan de recompilar y retomar el envío2600496700128. Se integraron fuentes y pruebas, se recompiló la API principal y se ejecutó un POST real con la versión corregida. No se publicó ni se hizo merge.

## Resultado funcional

`POST /api/workflow/tareas/1114/terminaciones` respondió HTTP200, success=true, meta.Status=completed. Body: tokenVersion2796 e idConector258. Es terminación Normal desde Radicación por Flujo22, marcador inicial1. La confirmación posterior de solo lectura comprobó:

| Registro | Resultado |
|---|---|
| Radicado | 2600496700128, FACTURA CONTRATACION SERVICIO |
| Estado Radicación300 | 0→2, conserva tarea1114 |
| Estado Workflow origen2796 | Cerrado; actividad91/ESCANERVILLAVO; marcador1→0 |
| Estado Workflow nuevo2797 | Misma tarea1114; actividad130/SUPERVISOR; abierto, selección nula y marcador0 |
| Contexto de flujo | Conserva flujo22; nuevo nodo179 |
| Propietario del estado siguiente | Workflow179, login auxiliardos.contratacion, nombre Angel Perez Sotomayor |
| Auditoría | wf_log_workflow163 |
| Intención | workflow_terminaciones_idempotencia26, COMPLETED, radicacion_actualizada=true |
| Duración del POST | 378ms en esta ejecución |

El valor179 aparece en dos dominios independientes: usuario Workflow y nodo de flujo. La igualdad numérica no implica relación entre ellos; cada columna se comprobó por separado. No se creó otra cabecera de tarea. El contrato compatible devuelve también idTareaSucesora2797: en este recorrido representa el estado sucesor; se conserva el mismo IdTareaWorkflow1114 y se dispone de idEstadoCreado2797 para distinguirlo.

Evidencias: [POST corregido y snapshots](Evidencias/e2e-flujo-normal-1-0128.json) y [receptor/estados/intención confirmados](Evidencias/0128-receptor-y-confirmacion.json). El propietario179 se confirmó en usuario_workflow; no se certifica visualización en la bandeja del navegador ni selección por el receptor.

## Integración sin sustituir el productor485

Se trasladaron14archivos productivos de cuatro repositorios: API1, Services3, Repository8 y Models2. Se integraron nueve archivos de pruebas y la documentación/OpenSpec propios de487. Los archivos existentes que se modificarían se respaldaron y se verificó la conservación de27archivos locales ajenos de485/API. El parche agrega el lector de contexto, el registro DI, el plan inicial y su revalidación transaccional; no copia DLL aisladas ni sustituye repositorios completos.

La API principal se recompiló mediante el proyecto de pruebas con sus ProjectReference reales a los hermanos principales. La evidencia de integración conserva los hashes de fuentes/binarios efectivamente usados; la E2E ya no arrancó la API del worktree antiguo ni los assemblies anteriores485.

Las bases, los cambios locales y la E2E Ruta Normal del worktree487 se conservan como antecedentes. No se atribuyen sus508/31resultados históricos a esta compilación: se ejecutaron resultados nuevos. Ver [12 — revisión local integrada](12-Revision-Local-Integracion.md).

## Reconciliación del intento anterior

El POST anterior, documentado en el SCRUM-485, respondió503 sin cambiar sus ocho colecciones objetivo y sin crear idempotencia. Antes de retomar se exigió que los registros actuales coincidieran con esos hashes, que no existiera intención persistida y que la versión siguiera siendo2796. Se reconsultaron política y preview y se comprobó nuevamente el conector258/Flujo hacia SUPERVISOR.

Se conservó la misma clave de idempotencia y el mismo cuerpo del intento rechazado. Se envió exactamente un POST en esta ejecución, con nueva correlación HTTP. La intención local conserva ambos intentos e impide otro lanzamiento accidental. No se realizó replay exitoso adicional ni se borraron rastros del rechazo. Un bloqueo o timeout no habilita reintento automático.

```text
node Tools/e2e-agent/run-workflow-termination-existing.cjs --execute-authorized --current-test-db --radicado 2600496700128 --task 1114 --connector 258 --resume-rejected-intent
```

API completa Kestrel/Production y bases DA/WF actuales, autenticación real Gestión141/Workflow137. Overrides exclusivos del proceso: política de Radicación habilitada para el GET previo, EventLog de Windows deshabilitado y despacho externo de correo deshabilitado, conforme al aislamiento del caso anterior487. Los trabajadores documentales también se deshabilitan en el lanzador. No se alteró configuración persistida. El resultado no certifica entrega de email; notificacion es nula en la respuesta capturada. El proceso propio se detuvo al finalizar.

## Alcance y pendientes

Este resultado verifica la integración local y una variante Flujo Normal marcador1. Junto con la evidencia histórica hay casos reales de Ruta Normal1 y Flujo Normal1, pero no una aceptación integral de las ocho variantes. Faltan otras seis variantes y los casos/proveedores adicionales declarados, además de revisión global/publicación y confirmación del usuario sobre el resultado actual.

No se modificó React: su parser de política sigue siendo una corrección independiente. Tampoco se implementó SCRUM-488 ni la validación documental de SCRUM-489 ni la modalidad de relación RQ-28 de485 por esta integración. El caso exitoso no sustituye sus pruebas. No se repararon otros radicados ni se alteró el marcador manualmente.
