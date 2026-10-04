# Despliegue y rollback

## Estado inicial

La capacidad se despliega con `EmailDispatch:EnableDispatchService=false` o sin definir. En ese modo `DisabledWorkflowTaskNotificationDispatcher` conserva la terminación y devuelve `NotRequested` sin consultar ni simular el servicio de correo. La habilitación es un paso operativo posterior, sujeto al preflight y E2E real.

El desarrollo local puede cerrarse y archivarse sin esos recursos. Esto no autoriza habilitar la integración: el gate obligatorio y su evidencia futura se definen en `13-Gate-Operativo-Pendiente.md`.

## Orden de despliegue

1. Desplegar versiones compatibles de `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` y finalmente `DocuArchi.Api`.
2. Ejecutar `10-Preflight-Operativo.sql` en la base que realmente aloja el esquema de correo, con el `idEmpresa` autorizado.
3. Exigir resultado `OK` para proceso `NOTIFICACION_TAREA_WORKFLOW`, proveedor `AZURE_ACS`, tipo `NORMAL` y remitente único; si hay varios remitentes, no habilitar hasta definir selector explícito.
4. Confirmar broker y worker propios del servicio de correo. Workflow no despliega un hosted service adicional.
5. Registrar explícitamente `IServicioColaCorreo` y habilitar `EmailDispatch:EnableDispatchService=true` solo después del preflight.
6. Ejecutar smoke/E2E controlado para destino individual, grupo, final y alarma; consultar estados por `MessageId`.

No se incluyen `INSERT`, `UPDATE` ni migraciones automáticas de catálogo. La creación/corrección de `NOTIFICACION_TAREA_WORKFLOW` y remitentes requiere un cambio operativo autorizado y versionado por separado.

## Criterios de no habilitación

- falta alguna tabla o catálogo;
- proceso/proveedor/tipo inactivo o divergente;
- cero remitentes activos o más de uno sin selector;
- publisher/broker/worker no disponible;
- E2E sin destinatarios controlados o sin fixture recuperable.

## Rollback

1. Deshabilitar `EmailDispatch:EnableDispatchService` para impedir nuevas solicitudes desde Workflow.
2. Mantener la terminación de tareas operativa: el dispatcher inerte devolverá `NotRequested` sin intentar correo ni generar una alarma artificial.
3. Revertir binarios en orden inverso solo a un conjunto multirrepositorio compatible.
4. No borrar filas de `ra_email_outbox`, idempotencia o estados; deben conservarse para auditoría/recuperación.
5. No detener ni revertir el worker de correo por defecto, porque puede procesar mensajes de otros procesos.
6. Verificar terminación normal/final y revisar alarmas sanitizadas.

El rollback de integración no revierte tareas ya terminadas ni mensajes ya aceptados por el outbox.
