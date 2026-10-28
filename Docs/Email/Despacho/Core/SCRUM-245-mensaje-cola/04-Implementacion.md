# Contratos y resolución de remitente

## Correcciones de recuperacion y consumidor (2026-10-27)

`IRepositorioCorreo.ActualizarEstadoOutboxCondicionalAsync(RaEmailOutbox entity, string estadoEsperado, int intentoEsperado, string defaultDbAlias, CancellationToken cancellationToken)` devuelve `Task<AppResponses<bool>>`. Usa DapperCrudEngine y QueryOptions con filtros de ID, estado activo, estado anterior e intento anterior. `success=true,data=false` significa que la version ya cambio o no existe; no autoriza publicar ni confirmar.

`EmailOutboxRecoveryService.RecuperarAsync` omite registros recientes usando `EmailDispatch:Broker:RecoveryStaleAfterSeconds` (900 segundos por defecto; minimo 60). Reserva una version como PUBLICANDO incrementando intento, publica con los identificadores originales y confirma PUBLICADO mediante otra actualizacion condicional. Un fallo marca REINTENTO con texto sanitizado. Una cancelacion se propaga y deja vencer la reserva. PUBLICADO queda excluido de la consulta de recuperacion. El publicador inicial tambien confirma PUBLICADO de forma condicional; conserva ENVIANDO como estado de respuesta HTTP existente y no sobrescribe un estado posterior del consumidor.

`IProcesadorMensajeCorreo.ProcesarAsync(EmailQueueMessageV1 mensaje, int entrega, string alias, CancellationToken ct)` devuelve `Task<ResultadoMensajeCorreo>`. El resultado contiene Confirmar, EnviarDlq y Codigo. `ProcesadorMensajeCorreo` valida referencias positivas dentro del rango INT, identidad/correlacion/proveedor del sobre, estado enviable y reserva condicional antes de llamar al proveedor. ENVIADO se confirma sin reenviar; ENVIANDO espera; ENVIO_INCIERTO, FALLIDO y otros estados finales requieren revision o DLQ. Un resultado del proveedor rechazado termina en REINTENTO o FALLIDO segun MaxRetries, solo enviando a DLQ tras persistir FALLIDO. El exito exige persistir ENVIADO con una fila afectada para habilitar ACK.

`AzureServiceBusEmailConsumer` recibe el procesador por DI, valida correspondencia del sobre y payload y realiza Complete/Abandon/DeadLetter segun el resultado. El settlement esta fuera del catch de procesamiento para no intentar un segundo settlement tras un ACK fallido. Elimina logging de excepciones crudas, usa PrefetchCount=0 para no acumular locks por adelantado y libera tanto processor como client. El modulo registra ambos adaptadores con TryAddEnumerable, conservando el bloqueo explicito de Certimail.

No hay nuevos campos SQL ni migracion automatica. Los nuevos estados son valores VARCHAR existentes: PUBLICANDO, PUBLICADO y ENVIO_INCIERTO. Los consumidores de estados deben conocerlos; la interfaz de repositorio requiere recompilar dependencias. Los ENVIANDO vencidos pasan condicionalmente a ENVIO_INCIERTO con una nueva version de intento y sin publicar de nuevo; requieren conciliacion.

Politica de resultado incierto: si el proveedor acepta y falla MySQL, no se confirma ACK y se intenta guardar ENVIO_INCIERTO. Si esa escritura tambien falla o el proceso se interrumpe, la reserva durable sigue ENVIANDO. Al volver DB y vencer la reserva, recuperacion la pasa a ENVIO_INCIERTO sin publicar. Una respuesta tardia del proveedor no puede sobrescribir la nueva version ni autorizar ACK. No hay heartbeat: un envio lento puede requerir conciliacion manual al vencer. No se afirma exactly-once ni idempotencia remota. Usar MessageId, correlacion, ProviderMessageId si pudo guardarse y logs del proveedor para conciliar; este ticket no crea un endpoint de reenvio manual. No cambiar cuarentena a EN_COLA sin confirmar el resultado externo y autorizar expresamente la accion. Tres EN_COLA historicos inventariados deben revisarse antes de activar Workers; no se modificaron. La revision del commit final y publicacion siguen pendientes.

| Componente | Contrato / responsabilidad |
|---|---|
| ControladorCorreo | Exige claims `defaulalias` y `emp` positivo; delega sin acceso a persistencia. |
| SolicitudEnvioCorreoDto.FromEmail | Selector opcional de un remitente activo de la empresa autenticada. Si se omite, debe existir exactamente uno. |
| SolicitudEnvioCorreoDto.FromName | Entrada heredada; el despacho utiliza `nombre_remitente` de la configuración. |
| IServiceDespachoCorreo | `SolicitarEnvioAsync(SolicitudEnvioCorreoDto, string defaultDbAlias, int idEmpresa, CancellationToken)` |
| IRepositorioCorreo | `ObtenerRemitentesEmpresaAsync(int idEmpresa, string? fromEmail, string defaultDbAlias, CancellationToken)` devuelve AppResponses de List de RaEmailConfiguracionEmpresa, máximo dos filas. |
| EmailDispatchOptions.FromEmail | Compatibilidad de configuración; ya no es fuente del remitente ni requisito de validez de opciones. |
| ServicioColaCorreo | Valida outbox positivo, MessageId y CorrelationId; publica sin acceso a SQL. |
| EmailQueueMessageV1 | Mantiene campos y versión; IdEmailOutbox referencia el remitente y contenido persistidos. |

## Selección

Sin registros activos o sin coincidencia con el selector: `EMAIL_SENDER_NOT_CONFIGURED`. Más de uno sin selector: `EMAIL_SENDER_SELECTION_REQUIRED`. Configuración inválida, de otra empresa o inactiva: `EMAIL_SENDER_CONFIGURATION_INVALID`. No se utiliza remitente global como alternativa.

## Idempotencia y compatibilidad

La clave persistida es `email:empresa:<id>:<SHA256(clave)>`; cuando la solicitud no proporciona clave al servicio, primero se genera la huella de contenido. Se conserva el límite de 180 caracteres y el aislamiento por alias de base existente. Empresas diferentes no comparten reservas aunque compartan correo. La API conserva su requisito de IdempotencyKey; la generación automática corresponde a llamadas internas.

Una solicitud repetida con la misma clave y remitente resuelto devuelve el envío existente. Si cambió el remitente o, en modo estricto, el nombre, devuelve conflicto; no modifica ni republica el original. Los registros previos con claves sin ámbito de empresa permanecen intactos y no se recuperan automáticamente por el nuevo formato. Se requiere tratar solicitudes en curso al desplegar para evitar duplicaciones por reenvío de claves antiguas.

Se deben recompilar y desplegar juntos Models, DTOs, Repository, Services y API por el nuevo parámetro obligatorio de servicio y método de repositorio. El servicio legado `IServicioCorreo.RegistrarEnvioAsync` conserva su contrato de registro sin cola; no es la entrada HTTP de SCRUM-245.

## DDL

El DDL y el INSERT de empresa 2 están en `tests/EmailRepository.Tests/Database/schema.sql`. Requieren la tabla real empresa_gestion_documental y el registro 2. `empresa-fixture.sql` solo prepara una tabla mínima para bases desechables de pruebas; nunca sustituye la tabla empresarial de un entorno real. No ejecutar otra vez el INSERT ya aplicado. No se ejecutó migración sobre la base del usuario.
