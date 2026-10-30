# Revision de cierre y trazabilidad SCRUM-242

Revision sobre main f7ff5055905981ec36dfd8f01cd7771378c73752, 2026-10-29. El cierre reutiliza implementacion y evidencia ya mergeadas bajo SCRUM-245; no repite envios ni solicita nuevas credenciales.

| Requisito SCRUM-242 | Codigo y prueba participante | Evidencia |
|---|---|---|
| Validacion sin efectos | ServicioDespachoCorreo.Validate / SolicitarEnvioAsync; InvalidContentHasNoSideEffects, InvalidRecipientRejectsWholeRequestRegardlessOfLegacyPartialOption | Suite MySQL de este cierre: 142 correctas, 2 optativas omitidas. |
| Empresa y remitente | ObtenerRemitentesEmpresaAsync; MissingCompanyNeverReachesRepository, CompanyScopesIdempotencyEvenForSharedSenderAndDatabase | Mismo codigo integrado por Services #328 / Repository #217. |
| Replay/conflicto/carrera | IdempotencyKeyFactory.EsEquivalente, RegistrarDespachoAtomicoAsync; ReplayPreservesFinalStateWithoutNewWritesOrPublication, ConcurrentLoserRecoversWinnerWithoutPublication | Pruebas del servicio y MySQL. |
| Persistencia atomica | RepositorioCorreo / DapperCrudEngine.Dispatch.cs; RepositoryPassesThreeEntitiesToOneAtomicOperation y fixtures MySQL | MySQL desechable: rollback de tres entidades y concurrencia; sin DDL sobre bases habituales. |
| Publicacion post-commit | ServicioDespachoCorreo -> IServicioColaCorreo.PublicarAsync; PublishesOnlyAfterAtomicPersistenceWithMatchingIdentity, PersistenceFailureNeverPublishes | Orden de llamadas y datos mediante dobles; transporte Azure real verificado por separado. |
| Recuperacion real | EmailOutboxRecoveryService.RecuperarAsync -> repo real -> ServicioColaCorreo -> Azure | [Reporte real](../SCRUM-245-mensaje-cola/Evidencias/scrum245-azure-recovery-2026-10-27.json): commit, espera de expiracion, reserva/publicacion, sobre coincidente, segunda recuperacion sin republicar y limpieza propia. |
| Broker, ACK, reintento, DLQ | Publicador/consumidor real de SCRUM-245 | Reportes Azure probe/lifecycle/consumer en Evidencias de SCRUM-245; hashes en shared-evidence-review.json. |
| Cancelacion y estados | CancellationAfterPersistenceDoesNotPublish, StateQueryIsReadOnly | Registros durables se conservan tras commit; consulta interna sin escritura. |
| DI compatible | EmailServiceCollectionExtensions.AddEmailDispatchEngine; EngineRegistersDispatchPublisherAndCompanyRepositoryOnce | Servicio/publicador/repositorio unicos; proveedor local o Azure segun configuracion. |
| Errores seguros | EmailFailureDiagnostics, EmailRepositoryDiagnostic, Controller existente; EmailErrorProductionHttpTests | Kestrel Production con autenticacion sintetica, excepciones controladas, error MySQL real y correlacion. |
| Documentacion | DocumentationDiagramsContractTests | Cuatro archivos requeridos, Mermaid real y llamadas vinculadas a propietarios, sobrecargas, parametros/nulabilidad y retornos compilados; 14 pruebas documentales correctas, sin afirmar cobertura funcional universal. |

## Fuentes y entregas verificables

- MiApp.Services/Service/Email/ServicioDespachoCorreo.cs e IServiceDespachoCorreo.cs: [PR #328](https://github.com/miguelurueta/MiApp.Services/pull/328).
- MiApp.Repository/Repositorio/Email/ y Repositorio/DataAccess/DapperCrudEngine.Dispatch.cs: [PR #217](https://github.com/miguelurueta/MiApp.Repository/pull/217).
- DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs: [PR #255](https://github.com/miguelurueta/DocuArchi.Api/pull/255).
- Integracion y evidencia compartida: [Core #752](https://github.com/miguelurueta/DocuArchiCore/pull/752) y [#753](https://github.com/miguelurueta/DocuArchiCore/pull/753).

Las evidencias Azure anteriores se reutilizan, no se presentan como nueva ejecucion de SCRUM-242. No prueban un unico flujo HTTP -> MySQL -> primera publicacion Azure -> proveedor real, ni muerte fisica de procesos. El Worker/proveedor real y el E2E opcional de segunda empresa no se activan para cerrar este alcance. El contrato de recuperacion se prueba end to end desde Outbox real hasta Azure con fixture desechable.

## Publicacion

Revision arquitectonica local aprobada y revalidacion final registradas en 05-Pruebas.md y architecture-review.json. PR propio: [#755](https://github.com/miguelurueta/DocuArchiCore/pull/755). El estado remoto de CI/merge y Jira es la autoridad para el cierre; este documento es el corte previo al merge y no afirma ese resultado antes de verificarlo. El PR #583 conserva la planificacion historica; solo se sustituira al quedar publicado su contenido conciliado, preservando su rama y trazabilidad.

La sintaxis invalida detectada durante la conciliacion fue corregida antes de publicar. Los resultados finales estan en 05-Pruebas.md; no se afirma CI remota propia antes de verificar su ejecucion.

## UC-242-01 - Solicitar despacho

Actor: consumidor interno; el Controller existente de SCRUM-244/245 es uno de sus consumidores. Entrada: IServiceDespachoCorreo.SolicitarEnvioAsync, firma principal de cuatro parametros; endpoint nuevo: No aplica.

Precondiciones: solicitud y opciones validas, empresa positiva de contexto confiable, alias autorizado que corresponda a la base configurada y catalogos/remitente activos. Flujo: validar entrada -> consultar proceso/proveedor/tipo -> resolver remitente empresarial -> construir snapshot y clave -> consultar reserva -> transaccion de tres entidades -> publicar sobre persistido -> retornar AppResponses<RespuestaEnvioCorreoDto>.

Alternativas: una reserva equivalente devuelve IDs/estado originales sin nuevas escrituras ni publicacion; contenido incompatible devuelve EMAIL_IDEMPOTENCY_CONFLICT; perdedor de UNIQUE recupera al ganador confirmado. Empresa ausente, alias no soportado, contenido o cualquier destinatario invalido rechazan antes de efectos. Catalogos/trazabilidad/remitente invalidos terminan antes de escribir. Error de repositorio/ID no confirmado impide publicar. Error de publicacion tras commit devuelve EMAIL_QUEUE_PUBLISH_ERROR con identidad y recuperacion requerida; cancelacion propaga OperationCanceledException sin afirmar rollback de un commit ya confirmado.

Resultado: operacion aceptada/publicada o replay con identidad estable; no implica correo entregado. Los codigos HTTP pertenecen al Controller, no a este servicio interno. Fuentes y pruebas: ServicioDespachoCorreo, IRepositorioCorreo, IIdempotencyKeyFactory, IServicioColaCorreo y filas correspondientes de la matriz anterior.

## UC-242-02 - Consultar estados

Actor: consumidor interno. Entrada: IServiceDespachoCorreo.ConsultarEstadosAsync(messageId: string, defaultDbAlias: string, ct: CancellationToken), retorno Task<AppResponses<IReadOnlyList<RaEmailEstado>>>; endpoint HTTP: No aplica.

Precondiciones: el consumidor entrega alias autorizado y MessageId; se validan presencia, longitud y controles. Este metodo no recibe empresa ni compara el alias con DefaultDbAlias; no atribuirle controles adicionales de alcance.

Flujo: validar -> IRepositorioCorreo.ObtenerEstadosPorMessageIdAsync -> devolver datos o lista vacia cuando data es null. Alternativas: entrada invalida devuelve EMAIL_REQUEST_INVALID; fallo de consulta/excepcion no cancelacion devuelve EMAIL_REPOSITORY_ERROR sanitizado; cancelacion se propaga. Resultado: solo lectura, sin escrituras, publicacion ni cambio de estado. Prueba: StateQueryIsReadOnly.


### Compatibilidad del snapshot con main

La primera CI propia paso build y los 14 contratos de correo, pero detecto que el manifiesto heredado de SCRUM-245 no incluia contratos StorageProcessing de SCRUM-452 ya mergeados en main. Se fijaron las dependencias mergeadas actuales; la comparacion Git confirma cero cambios en las carpetas de correo y DapperCrudEngine.Dispatch.cs. Se repitieron restore bloqueado y MySQL: 142 correctas, 0 fallos y 2 optativas omitidas. El TRX vigente corresponde a esta ultima ejecucion. Ver dependency-refresh-evidence.json. No se implementa ni se omite el control de SCRUM-452/472.
