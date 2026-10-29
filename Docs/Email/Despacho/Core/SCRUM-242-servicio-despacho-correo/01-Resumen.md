# SCRUM-242 - Servicio de despacho de correo

Revision de cierre sobre main: 2026-10-29. La implementacion funcional de este servicio, persistencia y DI ya esta integrada por los PR de SCRUM-245; este cambio concilia sus documentos, requisitos y evidencias. Ver [11-Cierre-Y-Trazabilidad.md](11-Cierre-Y-Trazabilidad.md).

ServicioDespachoCorreo valida la solicitud, empresa, alias, catalogos, remitente empresarial y contenido; resuelve idempotencia, persiste Outbox/reserva/estado EN_COLA atomicamente y publica despues del commit. El servicio no envia correo ni ejecuta SQL. La consulta de estados es una operacion interna de solo lectura.

La firma principal recibe idEmpresa de la frontera autenticada. La sobrecarga antigua sin empresa se conserva como obsoleta y rechaza con EMAIL_COMPANY_REQUIRED antes de repositorio/cola. IServicioCorreo sigue disponible.

AddEmailDispatchEngine registra el servicio y ServicioColaCorreo sin exigir EnableDispatchService. UseAzureServiceBus selecciona el adaptador Azure y los hosted services; false selecciona MessageBus en memoria y consumidor NoOp. El flag EnableDispatchService conserva una llamada adicional a AddEmailDispatchService para validar opciones. La opcion historica no controla por si sola la disponibilidad del servicio en el modulo compuesto.

La dependencia de recuperacion/publicacion de EMAIL-05 esta implementada y tiene evidencia real MySQL -> recuperacion -> Azure en SCRUM-245. Se reutiliza esa evidencia con sus limites, sin presentarla como nueva ejecucion ni como envio real. Los cuatro diagramas y la documentacion detallada compartida se enlazan a las fuentes vigentes.
