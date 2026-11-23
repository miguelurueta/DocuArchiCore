# Casos de uso del incremento local

## UC-248-01

Llamador de pruebas y repositorio de correo.

Outbox CERTIMAIL/CERTIFICADO persistido con reserva activa, sin adjuntos y tablas InnoDB.

Valida instantanea, reclama estado/intento y registra el lote completo en una transaccion.

Una reserva perdida devuelve success=true y data=false.

Entrada incoherente o motor sin capacidad producen fallo controlado.

Solo el ganador confirma evidencias PENDIENTE y ENVIANDO con intento incrementado.

Firmas:

PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>

PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>

## UC-248-02

Dos procesos independientes de prueba.

Ambos observan el mismo Outbox, estado e intento.

Compiten mediante UPDATE condicional bajo una transaccion InnoDB.

Repetir con la instantanea anterior pierde la reclamacion.

No se reinicia automaticamente ENVIANDO ni ENVIO_INCIERTO.

Un ganador y un lote persistido en el escenario verificado.

Firmas:

PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>

PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>

## UC-248-03

Repositorio y motor SQL.

Hay evidencia previa incluso inactiva, o falla una insercion posterior del lote.

Revierte reclamacion e inserciones del lote con ROLLBACK.

Conflicto conocido devuelve EMAIL_CERTIFIED_EVIDENCE_CONFLICT.

Fallo SQL devuelve EMAIL_CERTIFIED_PREPARATION_FAILED sin SQL o conexion serializados.

Estado/intento originales conservados y ninguna insercion parcial del nuevo lote.

Firmas:

PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>

PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>

## UC-248-04

Llamador con alias y datos persistidos.

El mismo numero de Outbox existe en bases de prueba distintas con instantaneas diferentes.

Compara remitente, clave, mensaje y correlacion dentro del alias solicitado.

Instantanea que no coincide pierde la reclamacion; ausencia de reserva activa tambien.

Alias incorrecto no equivale a autorizacion de empresa; el llamador debe aportar alias confiable.

La preparacion validada no modifica la otra base y no genera acuse ni identificador remoto.

Firmas:

PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>

PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>
