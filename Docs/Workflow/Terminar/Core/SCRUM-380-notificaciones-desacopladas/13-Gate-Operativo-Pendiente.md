# Gate operativo pendiente

## Estado

El E2E real de correo no fue ejecutado ni aprobado porque no existe un servicio de correo operativo ni un ambiente autorizado con el esquema requerido. Esta limitación no bloquea el cierre de la implementación local, que se entrega como capacidad instalada con rollout apagado.

Hasta que este gate sea aprobado:

- `EmailDispatch:EnableDispatchService` debe permanecer `false` o ausente;
- no se puede afirmar persistencia real en `ra_email_outbox`;
- no se puede afirmar publicación al broker, consumo del worker, llamada a Azure ACS ni entrega física;
- no se puede publicar operativamente esta capacidad como habilitada.

## Precondiciones para ejecutar el gate

1. Base autorizada con las tablas de correo requeridas.
2. Proceso activo `NOTIFICACION_TAREA_WORKFLOW`.
3. Proveedor activo `AZURE_ACS` y tipo activo `NORMAL`.
4. Remitente empresarial válido y no ambiguo para el claim `emp`.
5. Broker, publisher y worker del servicio de correo disponibles.
6. Credenciales y destinatarios controlados de prueba.
7. Fixture Workflow recuperable para transición normal y actividad final.

## Casos obligatorios

| Caso | Verificación mínima |
|---|---|
| Destino individual | HTTP exitoso, tarea confirmada, destinatario correcto, `IdEmailOutbox` y `MessageId` reales |
| Destino grupal | Solo integrantes activos con correo válido, sin duplicados, outbox persistido |
| Actividad final | Estado final creado, `IdTareaSucesora=null`, envío relacionado con `IdTarea` e `IdEstadoNuevo` |
| Configuración ausente | Tarea confirmada, alarma sanitizada y ausencia de rollback |
| Replay | Misma identidad funcional y respuesta idempotente sin segundo envío lógico |
| Estado posterior | Consulta por `MessageId` demuestra registro efectuado por el worker del servicio de correo |

## Evidencia requerida

- request/response HTTP sanitizados;
- identificadores reales `IdEmailOutbox`, `MessageId`, `CorrelationId`, `IdTarea` e `IdEstadoNuevo`;
- consulta del outbox y estados sin exponer cuerpos, correos completos ni secretos;
- resultado del preflight `10-Preflight-Operativo.sql` para la base utilizada;
- fecha, ambiente y responsable de la ejecución;
- rollback verificado dejando el rollout apagado si cualquier caso falla.

La corrida controlada `CompleteAsync_DryRunFromControllerToEmailBoundary_BuildsRequestAfterCommitWithoutSending` es evidencia de preparación contractual, pero no satisface este gate.
