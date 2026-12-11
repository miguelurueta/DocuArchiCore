# Cambios tecnicos

Estado al 2026-11-23: incremento local implementado y probado; publicacion parcial en PR borrador; sin activacion del transporte Certimail.

MiApp.Repository: Repositorio/Email/IRepositorioCorreo.cs, Repositorio/Email/RepositorioCorreo.PreparacionCertificada.cs y Repositorio/DataAccess/DapperCrudEngine.PreparacionCertificada.cs.

Una conexion y transaccion comparten alias. Antes de reclamar se exige InnoDB en Outbox, evidencia e idempotencia. El UPDATE compara estado/intento, proveedor, tipo, bandera, remitente, mensaje, correlacion y clave exactos; exige reserva activa y ausencia de adjuntos. Despues se rechaza evidencia previa por padre o mensaje, incluso inactiva. Todos los INSERT son parametrizados y se confirman juntos.

El bloqueo del padre serializa competidores que usan esta primitiva. No sustituye una restriccion unica por destinatario ni impide escrituras genericas concurrentes; su auditoria, normalizacion y migracion definitiva siguen pendientes del contrato. No se modifico esquema productivo.
