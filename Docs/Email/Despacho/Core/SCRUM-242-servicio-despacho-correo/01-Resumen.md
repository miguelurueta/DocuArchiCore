# SCRUM-242 - Servicio de despacho de correo

Estado: implementacion local preparada; integracion real pendiente de EMAIL-05 y prueba transaccional MySQL aprobada con instancia temporal 8.0.45.

El nuevo ServicioDespachoCorreo valida solicitudes y catalogos, crea identificadores, resuelve idempotencia, persiste Outbox/Idempotencia/Estado y publica despues del commit mediante IServicioColaCorreo. No envia correos ni implementa broker, Worker, proveedores, webhooks o DLQ.

Se conserva IServicioCorreo y su comportamiento anterior. El registro del nuevo servicio es optativo mediante EmailDispatch:EnableDispatchService=true. El valor ausente equivale a deshabilitado; habilitarlo sin un publicador registrado debe fallar al validar DI. No hay un publicador ficticio de produccion.

Dependencias reutilizadas: entidades/DTOs de EMAIL-01, IRepositorioCorreo y DapperCrudEngine de EMAIL-02. Se agrega una operacion transaccional especifica sin cambiar el contrato del registro anterior de dos entidades. EMAIL-05 debe implementar el contrato de publicacion compartido y acordar recuperacion post-commit con EMAIL-06.

Rutas de los repositorios: C:/imagenesda/GestorDocumental/{MiApp.Services,MiApp.Repository,DocuArchi.Api,DocuArchiCore}. No se crean copias funcionales dentro del coordinador.

Pruebas focales: 43 aprobadas, ninguna omitida en la ultima ejecucion; evidencia y limites en 05-Pruebas.md. No equivale a entrega integral ni habilita publicacion/merge final.
