# Riesgos y compatibilidad

1. EMAIL-05 aun no implementado. No habilitar EmailDispatch:EnableDispatchService sin un publicador real ni declarar terminada la integracion. La validacion DI falla si falta IServicioColaCorreo.
2. Recuperacion de Outbox tras fallo/cancelacion de publicacion no implementada. Retry/DLQ de mensajes ya recibidos no cubre correos que nunca llegaron al broker. Asignar mecanismo y responsable EMAIL-05/06 antes de produccion.
3. Atomicidad de tres entidades verificada contra MySQL 8.0.45 temporal el 2026-09-10: rollback de las tres tablas y ocho intentos concurrentes con un solo ganador. El motor requiere MySQL, tablas InnoDB e indice UNIQUE completo de idempotencia.
4. IRepositorioCorreo tiene un metodo adicional: recompilar sus consumidores. IDapperCrudEngine y el registro legado de dos entidades se preservan mediante una interfaz transaccional adicional. No se ejecuta DDL.
5. PartialSuccess se representa en metadata existente. Confirmar el consumo con el futuro ticket de API; no se cambio el DTO compartido.
6. Las claves generadas son SHA-256 del contenido canonico y alias. Cambiar configuracion por defecto del catalogo puede cambiar el candidato o generar conflicto; clientes que requieran una operacion estable deben aportar una clave explicita. En modo no estricto solo se ignoran nombres de presentacion.
7. Plan de impacto y estado planning reconciliados para Services, Repository y API como implementation_required. La secuencia Repository -> Services -> API -> Core esta definida; falta resolver dependencias remotas y publicar por orden. No editar evidencias/SHAs inmutables para simular una validacion.
8. El workaround UTF-8 del orquestador sigue siendo local; su correccion permanente es un cambio de tooling separado del servicio.

No se realizaron merge, despliegue, envio real de correos ni cierre de Jira. No se emite aprobacion arquitectonica ligada a HEAD mientras los cambios sigan sin commit final y existan estas dependencias pendientes.
