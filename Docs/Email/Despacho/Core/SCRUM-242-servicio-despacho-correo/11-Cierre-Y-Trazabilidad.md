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

Revision final, revalidacion local y PR documental propios pendientes de registrar antes de cerrar Jira. El PR #583 conserva la planificacion historica; solo se sustituira al quedar publicado su contenido conciliado, preservando su rama y trazabilidad.

La sintaxis invalida detectada durante la conciliacion fue corregida antes de publicar. Los resultados finales estan en 05-Pruebas.md; no se afirma CI remota propia antes de verificar su ejecucion.
