> Corte historico previo a la publicacion. Los bloqueos se resolvieron posteriormente; el estado vigente y sus evidencias estan en [12-Publicacion.md](12-Publicacion.md) y architecture-review.json.

# Revision final SCRUM-245 - 2026-10-28

Resultado: **BLOCKED para publicacion**. Se revisaron los arboles de trabajo actuales, no commits finales. No se cambio comportamiento productivo durante esta revision.

## Hallazgos

### F-01 - Alto: ACS ignora el remitente persistido

`MiApp.Services/Service/Email/AzureCommunicationServicesEmailProvider.cs:28` construye EmailMessage con `_options.SenderAddress`. ServicioDespachoCorreo resuelve y persiste el remitente empresarial en `RaEmailOutbox.FromEmail` (linea 96), pero el adapter no lo utiliza. Una sola empresa con varios remitentes autorizados puede seleccionar B y terminar enviando con el remitente global A. No depende del E2E de segunda empresa excluido.

Corregir el adapter para respetar el snapshot con validacion de proveedor, o mantenerlo deshabilitado y separar formalmente su alcance. Agregar prueba del mensaje construido para ACS sin envio real. Las pruebas actuales de consumidor usan proveedor simulado; no verifican este argumento del adapter. El registro modular arranca Worker/proveedor cuando UseAzureServiceBus=true, por lo que no basta afirmar que este camino esta fuera de alcance sin aislarlo.

### F-02 - Alto condicionado al alias: contexto de base perdido en cola

`AzureServiceBusEmailConsumer.cs:25` selecciona `EmailDispatch:DefaultDbAlias` (DA por defecto) y linea 55 lo pasa al procesador. EmailOutboxRecoveryWorker usa el mismo alias fijo. La API/ServicioDespachoCorreo reciben el alias del contexto autenticado para guardar el Outbox, pero EmailQueueMessageV1 y AzureServiceBusMessageBus no transportan contexto de enrutamiento de base. Un Outbox guardado en otro alias no puede recuperarse de forma fiable en ese Worker. Las comprobaciones MessageId/CorrelationId impiden enviar una fila ajena; no corrigen la falta de enrutamiento.

Definir contexto validado o aislamiento efectivo de cola/Worker por base; si solo se soporta DA, rechazar otros alias antes de guardar/publicar y documentar la restriccion. Este hallazgo no reabre el E2E de segunda empresa: tambien se refiere a modulos/bases diferentes y al contrato que ya acepta un alias variable.

### G-01 - Gate: no existe una entrega final identificada por SHA

Strategy, Final integration PR, Full reconstruct policy y PR Plan siguen en pending. sync.md marca satelites con cambios funcionales como traceability_only. Models/DTOs estan en main; Repository/Services/API en scrum-242-despacho-correo; Core en SCRUM-245, con cambios adicionales de SCRUM-242/244. No publicar todo indiscriminadamente ni crear PR vacios. Reconciliar plan, aislar commits, fijar SHA finales y renovar revision/CI.

## Evidencia y alcance

Se conserva la suite MySQL (108 aprobadas, 0 fallidas, 2 opt-in omitidas) y las evidencias separadas HTTP/DB y Azure. La politica de resultado incierto y sus regresiones permanecen aprobadas; este informe no reabre 10.7 ni invalida pruebas historicas. La revision muestra caminos no cubiertos por esos escenarios y una preparacion de publicacion incompleta.

El E2E HTTP de otra empresa sigue excluido por decision explicita del usuario, no ejecutado y no bloqueante. Tres EN_COLA historicos requieren disposicion antes de activar Workers; no fueron modificados.

La lista de HEADs, huellas de archivos y hallazgos estructurados esta en `openspec/changes/scrum-245-mensaje-envio-a-cola-servicio-email-serv/final-review-2026-10-28.json`. El manifiesto es inventario del conjunto de fuentes; no es aprobacion de un commit final. No se ejecutaron push, PR, merge, despliegue ni cierre Jira.


## Resolucion de F-01 y F-02 - 2026-10-28

Los hallazgos funcionales anteriores fueron corregidos y verificados sobre el arbol de trabajo. El informe JSON original se conserva como evidencia historica, no como estado actual del codigo.

- F-01 resuelto: ACS construye el mensaje con FromEmail persistido, sin fallback global; valida remitente y todos los destinatarios antes de invocar el SDK. Pruebas sin envio real verifican el mensaje construido, rechazo de valores invalidos/inyeccion, credenciales ausentes y cancelacion.
- F-02 resuelto mediante una base configurada por cola/instancia. Despacho, consumidor, Worker y recuperacion comparten opciones; otro alias se rechaza antes de acceder al repositorio o publicar. Se prueba el rechazo, aliases configurados DA/WF y el ciclo real del Worker con repositorio simulado. No se agrega enrutamiento multibase al DTO V1.
- Regresion inicial: 6 fallidas antes de corregir. Suite focal corregida: 53 aprobadas. Suite completa con MySQL desechable: 126 aprobadas, 0 fallidas, 2 opt-in omitidas (128 total). Los dos escenarios opt-in tienen evidencia HTTP/DB independiente anterior; no fueron reejecutados en esta suite.
- API compilada: 0 errores, 23 advertencias. Herramienta Azure compilada: 0 errores, 4 advertencias. No se enviaron correos reales ni se modificaron cuentas.

Evidencias TRX: [regresion inicial](Evidencias/scrum245-final-gates-before-2026-10-28.trx), [53 focales](Evidencias/scrum245-final-gates-fixed-2026-10-28.trx), [suite MySQL final](Evidencias/scrum245-final-mysql-2026-10-28.trx). Registro estructurado: `final-validation-2026-10-28.json` en el cambio OpenSpec.

Publicacion todavia bloqueada por G-01: falta aislar los commits finales, reconciliar plan de PR/sync y renovar revision/CI sobre sus SHA. Antes de habilitar Workers se deben disponer explicitamente los tres EN_COLA historicos. No se alteraron esos registros. No se ejecutaron push, PR, merge, despliegue ni cierre Jira.
