# Resumen SCRUM-245
Implementa el despacho persistido de correo, publicación local o Azure Service Bus, consumo mediante Worker y recuperación del Outbox. Con Azure habilitado, el consumidor puede invocar el proveedor ACS; Certimail devuelve un bloqueo explícito. Publicación y aceptación del proveedor no equivalen a entrega al destinatario.

Componentes: ControladorCorreo, ServicioDespachoCorreo, RepositorioCorreo, ServicioColaCorreo, IMessageBus y transportes, AzureServiceBusEmailConsumer, ProcesadorMensajeCorreo, recuperación, proveedores, opciones y Workers. El modo local conserva MessageBus en memoria y NoOpConsumidorMensajes; no proporciona entrega durable.

La integración FROM_EMAIL resuelve el remitente activo de la empresa autenticada antes de persistir y publicar. Incluye contratos de selector opcional, errores, idempotencia por empresa y pruebas de integración con MySQL. Ver 03-Arquitectura.md y 04-Implementacion.md.

Revisión actual: [alcance y diez casos de uso](09-Alcance-y-Casos-De-Uso.md), [inventario técnico](07-Inventario-Tecnico.md), [despacho HTTP](Diagramas/02-Secuencia.md), [consumo y settlement](Diagramas/05-Flujo-Tecnico-Completo.md), [recuperación](Diagramas/06-Recuperacion.md) y [prueba documental](11-Validacion-Documental.md).

[Flujo técnico detallado con cajas, flechas y decisiones](Diagramas/05-Flujo-Tecnico-Completo.txt), incluido en el inventario obligatorio: cliente, Controller, Service, Repository, transacción, publicación y respuesta, con continuación asíncrona identificada aparte.


Integracion de publicacion sobre main (2026-10-28): se preservan la sobrecarga obsoleta sin empresa (rechazada con empresa cero), el parametro opcional ct y EMAIL_COMPANY_REQUIRED como codigo publico existente. El motor transaccional es DapperCrudEngine.Dispatch.cs de main; los informes de la revision local previa conservan su snapshot historico. Inventario vigente: 63 tipos / 607 simbolos. Ver 12-Publicacion.md para el estado real de PR, CI y revision ERR-01..ERR-08.
