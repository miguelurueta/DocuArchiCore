## 1. Línea base y preparación

- [x] 1.1 Comparar Jira SCRUM-246 y prompt local; registrar coincidencia y hash de fuente en design.md.
- [x] 1.2 Inspeccionar componentes Email, contratos y pruebas existentes; registrar SHAs, brechas, exclusiones y contexto multi-repo actualizado.
- [x] 1.3 Refinar proposal/design/spec con W01..W10 y resolver aplicabilidad de reglas backend/ERR-01..08, sin modificar runtime.
- [x] 1.4 Reconciliar sync.md/orchestration-state.json con el plan de design: Services y API implementation_required, dependencias de build y exclusiones; resolver SHAs remotos inmutables y PRs reales antes de publish. No conservar todos los satélites como traceability_only.
- [x] 1.5 Reconstruir el workspace aislado usando infraestructura existente; comprobar baseline y ejecutar inventario E2E con npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-246 --format json; guardar decisión y evidencia en Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/05-Pruebas.md.

## 2. Contratos internos y clasificación de proveedor — W02/W05

- [x] 2.1 Extender EmailProviderResult de manera aditiva/no posicional; probar constructor, Deconstruct, mocks y adaptadores existentes sin modificar V1 ni DTO HTTP.
- [x] 2.2 Clasificar rechazos locales/Certimail bloqueado/proveedor desconocido; verificar contrato SDK ACS instalado antes de clasificar rechazos remotos; excepciones con aceptación posible -> resultado incierto.
- [x] 2.3 Diferenciar lectura success=false/excepción de success=true/data=null con razones seguras y sin llamada al proveedor; pruebas focales para ambos.

## 3. Estado, exclusión, presupuesto y settlement — W01/W03/W04/W06

- [x] 3.1 Preservar cotejo broker-sobre-Outbox, alias de configuración y remitente/contenido persistidos; agregar pruebas de identidades discordantes y límites de referencia sin tocar DB habitual.
- [x] 3.2 Implementar presupuesto conservador persistente de adquisiciones y límite de entregas; documentar Intento como versión CAS/recovery y compatibilidad de MaxRetries 0/1/N.
- [x] 3.3 Adaptar recuperación para no republicar REINTENTO agotado; preservar recuperación de publicación inicial y cuarentena de ENVIANDO vencido. Probar DeliveryCount reiniciado sin presupuesto nuevo.
- [x] 3.4 Asegurar FALLIDO/REINTENTO/ENVIADO durable antes del settlement respectivo; probar cada fallo de escritura y cada fallo de Complete/Abandon/DeadLetter sin segundo settlement.
- [x] 3.5 Probar replay ENVIADO tras ACK perdido, CAS perdido y dos procesadores con mismo MessageId; mismo CorrelationId con dos MessageIds se procesa de forma independiente.
- [x] 3.6 Verificar timeout/cancelación/excepción de proveedor, éxito no persistido y carrera con recuperación: no devolver estado incierto a reenviable ni perder cuarentena cuando DB sigue caída.

## 4. Scopes, configuración y apagado — W07/W09

- [x] 4.1 Resolver procesador y Repository en AsyncServiceScope por callback; consumidor no captura scoped compartidos; probar instancias distintas y Dispose en éxito/error/cancelación.
- [x] 4.2 Separar MaxConcurrentCalls de PrefetchCount en EmailQueueOptions, con fallback compatible para configuración legacy y prefetch real solo explícito; validación al inicio y pruebas de opciones inválidas.
- [x] 4.3 Fijar límites de handler/renovación/shutdown compatibles con SDK; tokens enlazados y limpieza acotada; probar detener consumidor y pérdida de lock sin reenvío incierto.
- [x] 4.4 Actualizar solo EmailServiceCollectionExtensions para opciones, scopes y checks; probar flags y registro repetido sin segundo hosted consumer; conservar Program.cs como llamada de alto nivel.

## 5. Salud y observabilidad — W08

- [x] 5.1 Corregir semántica de QueueHealthCheck y componer estado Worker/Repository con timeout sin nuevo endpoint ni publicar/consumir/enviar correo; documentar qué conectividad no se verifica.
- [x] 5.2 Implementar/reutilizar ActivitySource/Meter y etapas; instrumentar resultado/duración sin identificadores de alta cardinalidad en métricas ni contexto de usuario inventado.
- [x] 5.3 Sustituir diagnósticos crudos del hosted service/SDK por códigos controlados; probar canarios de secretos/cuerpo/SQL/rutas en logs y DLQ.

## 6. Pruebas de integración y regresión — W01..W09

- [x] 6.1 Ejecutar build y suites focales EmailConsumerSafetyTests, EmailUncertainOutcomeTests y nuevas pruebas W01..W09; comandos, resultados y SHAs en evidencia, sin sumar suites superpuestas.
- [x] 6.2 Ejecutar MySQL desechable del runner tests/EmailRepository.Tests/Run-LocalMySql.ps1 y prueba nueva de CAS con dos procesadores reales; verificar filas afectadas sin mock de Dapper.
- [x] 6.3 Ejecutar Azure aislado con Send+Listen, cola/DLQ exclusivas y consumidor de producción/proveedor simulado: éxito durable, replay, agotamiento y DLQ; verificar MaxDeliveryCount por mecanismo disponible o declarar bloqueo; limpieza solo de mensajes propios.
- [x] 6.4 Ejecutar regresión SCRUM-242/245 de despacho/recuperación/HTTP; revisar canarios y estabilidad de Code/message/HTTP status sin declarar nueva API.
- [x] 6.5 Registrar cobertura opcional de ACS real y bloqueos; no exigir Certimail sin contrato ni segunda empresa excluida; no contar skips como aprobados ni proveedor simulado como entrega real.

## 7. Documentación y validación estructural — W10

- [x] 7.1 Crear documentación propia Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/: resumen, cambios, funciones, pruebas, inventario; contratos API/frontend indican sin endpoints nuevos y enlazan 242/245.
- [x] 7.2 Documentar casos de uso con actores/precondiciones/principal/alternativos/errores/resultados y métodos; inventario completo del alcance con parámetros, tipos, retornos, DTOs, validaciones e interfaces/implementaciones.
- [x] 7.3 Crear Diagramas/01-Casos-De-Uso.md, 02-Secuencia.md, 03-Estados.md, 04-Clases.md y 05-Flujo-Tecnico.txt con trazabilidad a código final, cajas/flechas/decisiones y frontera HTTP/asíncrona; convención CODE/EXTERNAL/CONCEPT.
- [x] 7.4 Extender DocumentationDiagramsContractTests y Tools/documentation-tests con inventario obligatorio y resolución estructural de símbolos/firmas/overloads; parser Mermaid para Mermaid y contrato de referencias para texto.
- [x] 7.5 Ejecutar pruebas negativas de archivo faltante, sintaxis inválida, símbolo inexistente, dueño incorrecto y firma alterada; integración CI y evidencia de ejecución; aclarar que no prueba fidelidad completa de comportamiento.

## 8. Revisión arquitectónica y entrega

- [x] 8.1 Revisar diff final, scope Email, compatibilidad y matriz W01..W10; resolver bloqueantes y enumerar pendientes/limitaciones reales.
- [x] 8.2 Generar architecture-review.json vinculado al commit revisado. La ampliacion de adjuntos cambia errores HTTP: apiErrorReview.scope existing_api_errors; exigir ERR-01..08, Production, correlacion, resultados y hashes de codigo/prueba/evidencia. Norma recuperada desde Git y controles locales verificados; falta vincular la revision a los commits definitivos.
- [x] 8.3 Actualizar manifiesto y plan con SHAs reales de satélites, ejecutar full_reconstruct/regresión final y validar OpenSpec estricto; sin dependencias futuras ficticias.
- [x] 8.4 Ejecutar opsxj:orchestrate:publish solo tras aprobación vigente, CI y gates reales; ningún PASS textual reemplaza pruebas. <!-- opsxj:post-publish -->
- [x] 8.5 Entregar cambios, pruebas, diagramas, riesgos y gate de EN_COLA heredados antes de activación; Jira Done/archivo solo después de merges y cierre de criterios. <!-- opsxj:post-publish -->

Solo 1.1..1.3 corresponden a trabajo realizado en este refinamiento; las demás casillas no declaran implementación ni pruebas aprobadas.

## 9. Adjuntos opcionales acordados con el usuario — A01

- [x] 9.1 Aislar checkouts de trabajo y ampliar diseño/spec sin alterar el alcance original W01..W10 ni el gabinete.
- [x] 9.2 Agregar modelo de relación, DDL propuesto y manifiesto persistido en Outbox con compatibilidad de correos vacíos.
- [x] 9.3 Implementar preparación durable independiente, contexto autorizado, escaneo obligatorio, límites, claves internas y comprobación de integridad.
- [x] 9.4 Ampliar repositorio/motor Dapper para insertar adjuntos en la transacción de despacho y consultarlos por Outbox.
- [x] 9.5 Incluir cantidad/huella en idempotencia y validar referencias preparadas en despacho.
- [x] 9.6 Integrar validación completa en Worker y adjuntos reales en Azure; bloquear adaptadores sin soporte.
- [x] 9.7 Completar pruebas de despacho, reintento, rollback MySQL y contrato HTTP sanitizado en Production; conservar resultados y limitaciones reales.
- [x] 9.8 Documentar inventario, configuración, despliegue por fases, seguridad, conservación y dependencias de los productores.
- [x] 9.9 Revisar diff final y registrar evidencia arquitectónica sin declarar terminado SCRUM-246 ni Certimail.
- [x] 9.10 Configurar scanner aprobado, definir limpieza/retención y verificar almacenamiento compartido antes de activar. La conexión documental de los trámites se difiere por decisión del usuario y queda fuera del alcance actual.

## 10. Habilitación real solicitada

- [x] 10.1 Inspeccionar configuración disponible mediante inventario de solo lectura y salida sanitizada, sin seleccionar destino por inferencia.
- [x] 10.2 Preparar un adaptador ClamD local configurable, con validación de firma PDF, streaming acotado, timeout y denegación ante resultados no verificables; no instalar ni activar por defecto.
- [x] 10.3 Ejecutar y registrar pruebas del scanner/protocolo y regresión tras estos cambios: 178 aprobadas, 0 fallidas, 2 externas omitidas; sin antivirus remoto ni correo real.
- [x] 10.4 Confirmar entorno, alias/base y todos los consumidores; aplicar y validar DDL exclusivamente Email.
- [x] 10.5 Confirmar almacenamiento, scanner instalado y retención; implementar y validar la limpieza conforme a la política acordada.
Integración documental antes identificada como 10.6: **diferida por decisión del usuario** hasta definir su arquitectura. Se conserva el punto de extensión con denegación por defecto. No se cuenta como implementada ni como tarea pendiente de esta entrega del motor común.
- [x] 10.7 Desplegar y verificar consumidores antes de habilitar creación de correos con adjuntos.
- [x] 10.8 Enviar prueba sintética al destinatario autorizado y verificar archivos recibidos; no confundir aceptación del proveedor con recepción.

## 11. Pruebas en el entorno histórico DA solicitadas por el usuario

- [x] 11.1 Confirmar servidor MySQL 5.1.37 y esquema actual mediante consultas de metadatos, sin modificaciones a DA.
- [x] 11.2 Clonar solo estructura Email en una base temporal del mismo servidor y verificar el bloqueo por columnas de manifiesto faltantes.
- [x] 11.3 Añadir columnas únicamente al fixture y comprobar despacho, idempotencia, rollback exacto en insert-attachment, reintentos, integridad y límites con Repository/Worker reales.
- [x] 11.4 Ejecutar la API completa en localhost:5022 con JWT exclusivo del fixture, base temporal, rutas propias y Workers externos deshabilitados; comprobar HTTP 200/401/403/409.
- [x] 11.5 Registrar 23 comprobaciones aprobadas, 0 fallidas y 1 condición de despliegue bloqueada; detener la API propia, eliminar la base temporal y verificar la huella del esquema origen sin cambios.

La prueba nativa no completa 10.4: las columnas siguen pendientes en DA. Tampoco completa autorización documental real, scanner operativo, despliegue de consumidores ni envío externo. Evidencia y alcance: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/07-Pruebas-Entorno-DA.md.

## 12. Diferimiento solicitado de integración documental

- [x] 12.1 Separar del alcance actual la selección/asociación y autorización documental por trámite; conservar contratos y flag para la conexión posterior.
- [x] 12.2 Verificar que el default de origen sigue denegado y que el cambio de alcance no activa envíos ni altera el comportamiento sin adjuntos.

## 13. Integración al proyecto principal solicitada — 2026-11-05

- [x] 13.1 Incorporar código de adjuntos y dependencias a los seis repositorios principales, conservando cambios locales y copia aislada.
- [x] 13.2 Resolver compatibilidad de transacción, código público de empresa y firmas; actualizar diagramas e inventarios compartidos.
- [x] 13.3 Compilar DocuArchiCore y DocuArchi.Api; ejecutar suite Email con MySQL temporal: 164 aprobadas, 0 fallidas, 2 omitidas. Conservar resultados y hashes en documentación propia.

Evidencia de esta integración: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/08-Integracion-Proyecto-Principal.md. No completa automáticamente W01–W10 ni habilitación operativa.

## Evidencia de continuación del Worker — 2026-11-05

Se completan las casillas locales respaldadas por `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/09-Endurecimiento-Worker.md` y `Evidencias/worker-hardening/manifest.json`. Resultado: 204 aprobadas, 0 fallidas, 2 omitidas; Node 23 aprobadas. La generación de inventarios no se contó como validación: las suites finales se ejecutaron sin banderas EXPORT_SYMBOLS.

- 1.4: tipos de impacto/dependencias reconciliados y metadatos locales actualizados; faltan SHAs remotos inmutables y publicación. No se marca completa.
- 1.5: inventario E2E ejecutado y preservado; la integración al principal fue solicitada por el usuario. No se declara una nueva reconstrucción remota/aislada completa.
- 4.3: tokens, ventanas y cierre acotados probados localmente; pérdida/renovación real de lock pendiente de Azure aislado.
- 6.3: pendiente cola/DLQ exclusivas y permisos/MaxDeliveryCount comprobados. No se usan recursos de producción.
- 8.1–8.5: revisión final ligada a commits, reconstrucción remota, CI, publicación y cierre continúan pendientes.
- 9.10 y 10.4/10.5/10.7/10.8: requieren entorno/alias, almacenamiento compartido, antivirus aprobado, conservación, inventario de consumidores y destinatario controlado. No se aplica DDL ni se activa envío por inferencia.

La integración documental por trámite continúa diferida; no se vuelve a introducir como requisito de cierre del motor común. Las pruebas con dobles no certifican recepción ni antivirus real.

## Continuación local — 2026-11-13

Entorno destino confirmado por el usuario: su equipo local para pruebas. Se agregan dos escenarios MessageLockLost con consumidor/procesador reales y SDK/Repository dobles; no reemplazan Azure real. Focal: 9 aprobadas. Regresión MySQL temporal: 206 aprobadas, 0 fallidas y 2 externas omitidas. Evidencia: `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/10-Continuacion-Local-Lock.md`.

4.3 y 6.3 permanecen abiertas por falta de recursos Azure exclusivos confirmados. En 10.4 ya se conoce el equipo destino; faltan alias/base y verificación de consumidores antes de aplicar DDL. Se conservan las 49 casillas completas y 14 pendientes.

## Configuración local iniciada — 2026-11-13

Avance operativo de 9.10/10.4/10.5: ClamAV portable y firmas oficiales verificados, análisis real de PDF sintético y detección EICAR en memoria, carpeta exclusiva comprobada y MySQL 8 aislado con migración Email aplicada al fixture. Perfil privado ignorado por Git; broker/adjuntos siguen deshabilitados y no se modificó DA. Regresión scanner: 5 aprobadas. Evidencia y comandos: `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/11-Configuracion-Local.md`. Faltan recursos Azure, política de conservación, validación API/consumidores y envío controlado; se conservan abiertas las casillas operativas.

## Perfil privado e IIS — 2026-11-13

API: carga explícita de perfil privado mediante DOCUARCHI_EMAIL_CONFIG_FILE, prioridad entorno/CLI y errores sanitizados. web.config: 18 parámetros públicos, configuración anterior preservada y sin credenciales Azure nuevas. 12 pruebas aprobadas y API compilada sin errores. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/12-Configuracion-Privada-IIS.md. Sin activar Azure ni cerrar casillas operativas; 49 completas y 14 pendientes.

## Comprobacion Azure local — 2026-11-14

Service Bus: metadatos y Peek verificados; cola activa/vacia, DLQ vacia, MaxDeliveryCount 10 y lock de 60 segundos. ACS: HTTPS responde, consulta SDK de operacion inexistente agota espera; no prueba fallo de credenciales ni envio. Sin mensajes publicados/consumidos ni correos enviados. Falta confirmacion del operador sobre exclusividad de cola antes de consumir. MySQL local comprobado sin escrituras. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/13-Validacion-Azure-Local.md. Se mantienen 49 completas y 14 pendientes.

## Prueba real local sin adjuntos — 2026-11-14

Usuario confirma exclusividad de cola. Remitente configurado solo en fixture local; una solicitud real persistida/publicada y consumida por Worker real. ACS lanza excepcion: Outbox 1 permanece ENVIO_INCIERTO/EMAIL_PROVIDER_OUTCOME_UNKNOWN, sin ProviderMessageId. Mensaje propio confirmado en DLQ; Worker detenido y cero reenvios automaticos. Guard durable de segundo envio verificado; no se cuenta la entrega como aprobada. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/14-Prueba-Real-Sin-Adjuntos.md. Pendiente conciliacion ACS/recepcion; 49 completas y 14 pendientes.

## Diagnostico del envio incierto — 2026-11-14

Revision solicitada sin repetir Send. Credencial ACS actual validada mediante GET firmado HTTP 200 y reloj alineado; reconstruccion offline del proveedor/SDK con Outbox real pasa preparacion y firma sin salida HTTP. Remitente y destinatario persistidos coinciden con configuracion. Se identifica perdida del tipo/HTTP de la excepcion original en catch del procesador: causa historica no recuperable de ese codigo generico. DNS local rechaza consultas (9005), SPF publico presente; no demuestra causa del intento. Falta verificar linkedDomains/MailFrom y registros Azure con acceso de gestion. Outbox incierto y DLQ propios conservados; 49 completas, 14 pendientes. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/15-Diagnostico-Envio-Incierto.md.

## Diagnostico de excepciones del proveedor mejorado — 2026-11-14

Usuario confirma dominio conectado al ACS correcto. Procesador conserva proyeccion controlada de tipo/causa, HTTP, socket/transporte y UUID de respuesta en error_message y log 24601, sin excepcion cruda. Constructor de logger aditivo; cuarentena/settlement/cancelacion y no reenvio preservados. 80 pruebas finales aprobadas (16 nuevas), API con 0 errores. No se repitio el envio incierto ni se modifico su fila/DLQ. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/16-Diagnostico-Controlado-Proveedor.md. Se mantienen 49 completas y 14 pendientes.

## ACS resuelto para envio sin adjuntos — 2026-11-15

Diagnostico y correccion reales: DNS del equipo rechazaba los hosts Azure (9005); reglas NRPT exactas para ambos hosts verificadas. ACS devolvio 404 DomainNotLinked; ARM confirmo dominio vinculado sin el segmento .us2 que tenia el remitente configurado. Se corrigieron perfil privado y remitente de empresa 2 solo en fixture email_s246_local; credenciales/destinatario sin cambios y cero escrituras Azure. Prueba nueva completa con componentes de produccion: Outbox 3 ENVIADO, operacion ACS 98940071-6b24-463d-8b61-29402d43b85c Succeeded. Worker detenido; dos Outbox/DLQ historicos protegidos sin reenvio. Guard de repeticion verificado. Falta confirmacion de buzon y adjuntos; no se marcan criterios combinados como completos: 49 completas, 14 pendientes. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/17-Resolucion-ACS.md.

## Recepcion confirmada por el usuario — 2026-11-15

El usuario confirma recepcion del correo 'DocuArchi SCRUM-246 - ACS corregido', Outbox 3 y operacion ACS 98940071-6b24-463d-8b61-29402d43b85c. Evidencia independiente: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Evidencias/acs-resolution/mailbox-receipt-confirmation.json. Prueba sin adjuntos completada hasta el buzon; 10.8 permanece pendiente de archivos recibidos. Se conservan 49 completas y 14 pendientes.

## Configuracion y prueba real de adjuntos local — 2026-11-15

Firmas ClamAV actualizadas y recargadas; scanner real verifica PDF y detecta EICAR en memoria. Carpeta propia con flush/lectura y esquema existente verificados; 32 pruebas aprobadas (12 nuevas de autorizacion del fixture). Prueba sintetica independiente con store, Repository, Worker y ACS reales: Outbox 4 ENVIADO, operacion 7a1c2ebb-daad-4da0-8c31-0fd2ce227742 Succeeded, un PDF de 714 bytes y manifiesto correcto. Lectura posterior desde otro proceso y respaldo local en mismo disco con hash verificados; no equivale a respaldo externo/almacenamiento multinodo. Historicos preservados y guard de reenvio verificado. Bandera general de adjuntos permanece false; fuente de negocio denegada/diferida. Pendientes confirmacion de recepcion/apertura y eleccion de conservacion; sin borrado automatico. No se completan 9.10/10.4/10.5/10.7/10.8 por inferencia: 49 completas y 14 pendientes. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/18-Configuracion-Adjuntos-Local.md.

## Recepcion de prueba con adjunto confirmada

El usuario confirma que llego la prueba con adjunto de Outbox 4. Se registra evidencia independiente en Evidencias/attachment-local/attachment-receipt-confirmation.json. No afirma aun apertura correcta del PDF ni elige conservacion; se mantienen pendientes esas confirmaciones y no se incrementa el conteo de tareas.


## Prueba de adjunto cerrada por confirmacion del usuario

El usuario confirma que el PDF recibido abre correctamente. Se completa 10.8 con Outbox 4, ACS Succeeded y confirmaciones independientes de recepcion/apertura en Evidencias/attachment-local/attachment-receipt-confirmation.json. Estado actual: 50 completas y 13 pendientes. La politica de conservacion continua sin definir y el borrado automatico sigue desactivado.

## Conservacion local acordada — 2026-11-15

Usuario aprueba conservar copias de adjuntos durante pruebas sin borrado automatico y definir despues la politica definitiva. Se registra Lifecycle RetainAllDuringTests, RetentionDays=null y seguimiento explicito en 19-Conservacion-Adjuntos.md. Se verifica de nuevo integridad/respaldo local y cero archivos borrados. Se completa 10.5 para la politica local vigente; los 30 dias siguen siendo propuesta no activada y los criterios de almacenamiento compartido/despliegue permanecen separados. Estado: 51 completas y 12 pendientes.

## Worker validado en Azure aislado — 2026-11-15

Se completan 4.3 y 6.3 con broker real, consumidor/procesador de produccion, MySQL local real y proveedor simulado. Exito, replay, reintento, agotamiento, incertidumbre, renovacion, MessageLockLost, MaxDeliveryCount=3 y apagado verificados. Cola temporal y seis filas propias eliminadas; historicos y dos DLQ originales intactos. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/20-Worker-Azure-Aislado.md. No se envian correos en esta bateria. Estado: 53 completas y 10 pendientes.


## Revision local final — 2026-11-16

Se completa 8.1: revision Email W01..W10, secuencia de PRs corregida y declaracion HTTP 403 alineada con la respuesta existente. MySQL temporal: 243 aprobadas, cero fallidas, dos omitidas; API compilada sin errores y ocho pruebas focales HTTP posteriores aprobadas. Evidencia y limitaciones: 21-Revision-Local-Final.md. 8.2 exige existing_api_errors por la ampliacion de adjuntos; la fuente ERR-01..08 citada no existe en este checkout y la certificacion queda pendiente. No se equivalen HEAD locales sucios a SHAs remotos publicados ni build principal a full_reconstruct. Estado: 54 completas y 9 pendientes.


## Reconstruccion aislada y norma recuperada — 2026-11-16

Se completa 1.5 con baseline, inventario y reconstruccion local aislada. Core/API compilan; 247 pruebas MySQL aprobadas, cero fallidas, dos externas omitidas. Norma ERR-01..08 recuperada del commit 999c05f5fd9f999d4295c6650ec0a7a7aa68eb1a; controles HTTP locales aprobados con hashes en architecture-review.json, pero 8.2 conserva pendiente la vinculacion al commit definitivo. GitHub confirma PR coordinadora 756; busqueda acotada sin resultados satelite, sin certificar SHAs/CI. Evidencia: 22-Reconstruccion-Aislada.md. Estado: 55 completas y 8 pendientes.

## Preparacion de commits y revision vinculada

Se completa 8.2 sobre la copia preparada: seis commits locales, siete baselines remotos, 261 pruebas aprobadas, cero fallidas, dos omitidas; Node 28 aprobadas. Compatibilidad publicada y suites de otros tickets preservadas. Evidencia: 23-Preparacion-Commits.md. Sin push, CI remota, merge ni activacion. Estado: 56 completas y 7 pendientes.

## PRs y referencias remotas comprobadas

Se completa 1.4: cinco PR satelite en borrador y coordinadora 756 actualizada; seis SHA remotos comprobados, sin force push, merge ni despliegue. CI no inicia por facturacion/limite de gasto de GitHub; sus resultados no equivalen a fallo de compilacion ni a aprobacion. Se conserva pendiente 8.3 hasta reconstruir estos SHA desde los remotos. Estado: 57 completas y 6 pendientes.

## Reconstruccion final desde remotos verificada

Se completa 8.3 con siete repositorios materializados desde GitHub usando SHA inmutables, restauracion bloqueada, compilacion Release de la solucion, 263 pruebas Email aprobadas/2 externas omitidas, 60 comprobaciones de documentacion compilada y 28 pruebas Node aprobadas. OpenSpec estricto aprobado. Evidencia: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/28-Reconstruccion-Remota-Final.md. Estado actual: 58 completas y 5 pendientes. CI remota sigue bloqueada por facturacion; no se fusiona, despliega ni cierra Jira.

## Preparación DA y WF — 2026-11-17

Usuario solicita preparar las bases habituales. DA: respaldo privado restaurado y comparado, ensayo previo y dos columnas de manifiesto añadidas; registros originales conservados. WF: conexión y metadatos verificados, sin DDL. El módulo WF emite alias WF y la instancia Email exige DA; pendiente decidir centralización o instalación separada, conciliar remitente DA con ACS y disposición de los cuatro Outbox heredados antes de activar. No se completa 10.4 ni 10.7 por la migración estructural. Evidencia: 35-Preparacion-DA-WF.md.

Prueba posterior sobre clon temporal de estructura DA: 23 comprobaciones aprobadas, 0 fallidas; API 200/401/403/409, Repository y Worker verificados con proveedor/scanner simulados, sin correo externo. Base temporal eliminada y API propia detenida. La conexión WF/Email sigue pendiente de decisión; avance 58/63.

## Centralización DA/WF y preparación local — 2026-11-17

El usuario autoriza Email centralizado en DA. WF se admite como origen explícito en AcceptedSourceDbAliases; conserva empresa, usuario y alias en autorización de adjuntos. Remitente de DA conciliado con el ya verificado en ACS; cuatro Outbox LOGIN_OTP originales preservados. Regresión final: 258 aprobadas, 0 fallidas, 2 externas omitidas; flujo API/Repository/Worker con MySQL 5.1 temporal: 26 aprobadas; pruebas focales: 45 aprobadas. No se suman baterías superpuestas. Se completan 9.10 y 10.4 para el destino acordado: un equipo local con ejecución manual, almacenamiento común verificado entre procesos, scanner real y RetainAllDuringTests sin borrado automático. No certifica otra identidad IIS, multinodo ni respaldo externo. Pendientes 8.4, 8.5 y 10.7; broker/adjuntos siguen deshabilitados hasta resolver los cuatro históricos y verificar activación. Evidencia: 36-Email-Centralizado-DA-WF.md. Estado: 60/63.

## Continuación de entrega — 2026-11-18

Services: commit local 4022911d8dae56b7ffa621f5efb0b35f0e3ceeab. Core funcional: 566a39f02b7886a446144122cc7365d2da729cf9. Se incorporaron únicamente los cambios WF→DA, pruebas y documentación sobre las bases de entrega, conservando el contrato publicado. Suite Email preparada: 274 aprobadas, 0 fallidas, 2 externas omitidas; 11 focales aisladas aprobadas. Revisión arquitectónica pendiente para esta nueva composición; la aprobación previa no se reutiliza. GitHub continúa bloqueando CI por facturación/límite de gasto y quedan 161 coincidencias históricas para revisar. Los cuatro LOGIN_OTP permanecen sin cambios y el Worker apagado. Avance 60/63, sin publicación, merge ni cierre. Evidencia: 38-Composicion-Local-Entrega-DA-WF.md.

## Cancelación de OTP heredados autorizada — 2026-11-18

Usuario autoriza cancelar los cuatro LOGIN_OTP. Outbox 1–4 pasan a FALLIDO/EMAIL_LEGACY_OTP_CANCELLED con cuatro entradas de auditoría en una transacción; contenido e identificadores conservados, sin eliminación ni envío. Verificación posterior aprobada. Resuelto el gate de disposición de históricos; 10.7 sigue pendiente de despliegue/verificación del Worker. Avance 60/63. Evidencia: 39-Cancelacion-OTP-Heredados.md.

## Worker DA manual verificado — 2026-11-18

Se completa 10.7 para el equipo local y ejecución manual acordados: API/Worker/recuperación reales con DA y Service Bus, diez muestras saludables, una instancia de cada consumidor y acceso al repositorio. Primero se verifica sin adjuntos y después con el motor común habilitado, manteniendo el origen documental de negocio denegado. Perfil EmailDaManual instalado con credenciales centrales y opciones no sensibles; otros perfiles preservados e instalación idempotente. Cierre ordenado, cero correos creados/enviados, cuatro cancelaciones conservadas, cola vacía y dos DLQ históricos intactos. No queda proceso de prueba activo. Evidencia: 40-Worker-DA-Manual-Verificado.md. Estado 61/63; pendientes 8.4 y 8.5, sin publicación ni merge.


## Comprobacion de cierre y CI ? 2026-11-18

61/63 tareas completas. Reintento real de GitHub Actions 43987157185, intento 2: fallo antes de ejecutar pasos por facturacion/limite de gasto. Revision historica: 40 coincidencias pendientes en Core, ninguna en Services; busqueda de credenciales actuales conocidas sin coincidencias en seis historiales. Sin merges, cambios de visibilidad ni cierre de Jira. Evidencia y pasos restantes: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/41-Estado-Cierre-2026-11-18.md. Las tareas 8.4 y 8.5 permanecen abiertas.


## Revision historica resuelta ? 2026-11-18

Las 40 coincidencias pendientes tienen resolucion: 39 falsos positivos y un valor ambiguo sustituido en el documento de trabajo y en la copia local Core v4. Comparadas 1.331 referencias: solo cambia el documento del ejemplo. Escaneo 396 -> 395, sin hallazgos nuevos ni otras desapariciones. Revision adicional de 44 expresiones completada. Evidencia: 42-Revision-Historica-Completada.md. No se modifican referencias remotas ni visibilidad; CI sigue bloqueado por facturacion/limite de gasto. Estado 61/63; 8.4 y 8.5 abiertas.


## Revision de arquitectura y diagramas ? 2026-11-18

Revision documental del codigo de trabajo actual de Email: 81 archivos, 1.032 entradas de declaracion, 9 diagramas requeridos, 17 casos de uso y endpoint publico unico. Contrato semantico Roslyn mas Mermaid AST incorporado al gate documental existente. Aceptacion local: 22 pruebas .NET y 37 Node aprobadas, cero fallidas. Documentos 43/44 e inventario integral contienen alcance, correcciones y limites. No se modifico logica de aplicacion; no se certifica CI remoto ni arquitectura de publicacion ni se marcan 8.4/8.5 completadas.


## Esquema tecnico adicional en texto

Se agrega Esquemas-Texto/01-Flujo-Tecnico-Email-Completo.txt con cajas, flechas y decisiones reales; incluye 52 firmas y 36 mapeos HTTP. Los nueve archivos de Diagramas conservan sus SHA-256 originales. Contrato adicional integrado al filtro documental existente; 23 pruebas .NET aprobadas, cero fallidas y omitidas. Sin cambios de logica de aplicacion ni certificacion de CI remoto. Publicacion y cierre permanecen pendientes.


## Preparacion documental de entrega validada

Composicion preparada: 81 fuentes, 1.033 entradas documentales, 28 pruebas .NET y 37 Node aprobadas. Se conserva contrato publicado y se adapta el lector semantico al workspace reconstruido. Los diagramas principales permanecen intactos. CI remoto reintentado (43987157185, intento 3): bloqueo de facturacion antes de ejecutar pasos. Sin merges ni cambios de visibilidad. Evidencia: 45-Preparacion-Documental-Entrega.md. 8.4/8.5 siguen pendientes.


## Implementation publication verified - 2026-11-18

All six implementation PRs merged through the canonical workflow after successful CI. Delivery evidence is recorded in delivery-closeout.json. Archive and Jira transition are terminal actions executed only after remote archive verification.
