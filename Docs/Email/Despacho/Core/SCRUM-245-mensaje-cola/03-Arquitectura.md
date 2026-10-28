# Arquitectura SCRUM-245: remitente por empresa

El controlador obtiene `defaulalias` y `emp` del contexto autenticado. El cliente no determina la empresa mediante JSON. `IServiceDespachoCorreo.SolicitarEnvioAsync` recibe `(solicitud, defaultDbAlias, int idEmpresa, ct)`.

El repositorio consulta `ra_email_configuracion_empresa` con DapperCrudEngine y QueryOptions, filtros parametrizados `id_empresa`, `estado = 1` y `from_email` cuando se proporciona. Recupera hasta dos filas para detectar ambigüedad. El modelo `RaEmailConfiguracionEmpresa` mapea los nombres españoles mediante atributos Column.

El servicio resuelve el remitente antes de la idempotencia y de la transacción. Copia `from_email` y `nombre_remitente` en `ra_email_outbox.from_email` y `from_name`. La transacción mantiene outbox, reserva y estado inicial. Solo después del commit se publica `EmailQueueMessageV1`.

El mensaje conserva `IdEmailOutbox`, `MessageId` y `CorrelationId`. El publicador de cola no consulta repositorios ni configuración de empresa. El consumidor implementado sí recupera el Outbox por medio de IProcesadorMensajeCorreo/IRepositorioCorreo y usa su snapshot; una modificación posterior de configuración no cambia el remitente persistido. AzureCommunicationServicesEmailProvider construye el mensaje ACS con ese FromEmail y rechaza valores inválidos, sin fallback global.

`UseAzureServiceBus=false` selecciona MessageBus en memoria y NoOpConsumidorMensajes. Con true se registran AzureServiceBusMessageBus, AzureServiceBusEmailConsumer, EmailDispatchWorkerHostedService y EmailOutboxRecoveryWorker. ProcesadorMensajeCorreo reserva estado/intento antes de invocar el proveedor; solo ENVIADO persistido o una reentrega ya enviada autorizan ACK. Rechazos, resultados inciertos y pérdida de reserva tienen caminos diferentes; ver [consumo](Diagramas/05-Flujo-Tecnico-Completo.md).

La recuperación consulta estados pendientes y filtra vencimiento. Un candidato vencido se reserva condicionalmente; ENVIANDO se pone en ENVIO_INCIERTO sin republicar. Los demás estados elegibles pasan por PUBLICANDO y PUBLICADO. No hay heartbeat ni garantía exactly-once. Una respuesta tardía no puede sobrescribir la versión de cuarentena. Ver [recuperación](Diagramas/06-Recuperacion.md).

V1 no contiene alias: una instancia/cola atiende una base definida por `EmailDispatch:DefaultDbAlias`, compartida vía IOptions. El despacho rechaza otro alias antes de persistir/publicar y la recuperación manual también lo rechaza. La consulta interna de estados y el registro legado mantienen contratos distintos; no se les atribuye esta validación.

QueueHealthCheck valida configuración local y no prueba conectividad. RepositorioCorreoHealthCheck comprueba el éxito de una consulta; no hay endpoint de health registrado por el módulo revisado. ACS inicia una operación, sin acreditar entrega final; Certimail permanece bloqueado. Los límites y exclusiones completos están en [09-Alcance-y-Casos-De-Uso.md](09-Alcance-y-Casos-De-Uso.md).
