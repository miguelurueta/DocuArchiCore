# Funciones del incremento

Estado al 2026-11-23: incremento local implementado y probado; publicacion parcial en PR borrador; sin activacion del transporte Certimail.

Las firmas, parametros, retorno, rutas y dependencias exactos se obtuvieron del codigo y constan en 07-Inventario-Tecnico.md.

CrearFalloPreparacionCertificada(codigo: int, causa: System.Exception? = null): MiApp.Repository.DataAccess.QueryResult<int>

Devuelve fallo controlado 409, 412 o 500 y conserva la causa interna sin exponer SQL.

CrearInsercionEvidenciaPreparada(evidencia: MiApp.Repository.DataAccess.QueryOptions): string

Genera INSERT parametrizado para evidencia y rechaza nombres de columna fuera del patron permitido.

PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>

Reclama por estado e intento, comprueba reserva existente e InnoDB y confirma el lote completo o lo revierte; no envia correo.

PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>

Reclama por estado e intento, comprueba reserva existente e InnoDB y confirma el lote completo o lo revierte; no envia correo.

MiApp.Repository.DataAccess.DapperCrudEngine

Motor Dapper existente ampliado con capacidad opcional de preparacion certificada; sin nueva composicion DI.

MiApp.Repository.DataAccess.IDapperPreparacionCertificada

Capacidad opcional del motor SQL para reclamacion y lote certificado en la misma transaccion.

PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>

Prepara evidencias iniciales y reclama Outbox en una transaccion; true indica ganador y false reserva perdida. La implementacion predeterminada de interfaz rechaza la operacion.

PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>

Prepara evidencias iniciales y reclama Outbox en una transaccion; true indica ganador y false reserva perdida. La implementacion predeterminada de interfaz rechaza la operacion.

ValidarPreparacionCertificada(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, alias: string): bool

Exige coherencia con Outbox, ausencia de adjuntos y resultados remotos, clave de empresa y estado/intento enviable.

MiApp.Repository.Repositorio.Email.RepositorioCorreo

Repositorio de correo existente; delega persistencia en DapperCrudEngine con QueryOptions.
