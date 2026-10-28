# Pruebas SCRUM-245 / FROM_EMAIL

Última suite completa tras 11.1/11.2 (2026-10-28), anterior a la ampliación documental: **126 aprobadas, 0 fallidas y 2 opt-in omitidas** en MySQL desechable. HTTP/DB y Azure tienen evidencias aprobadas separadas. La revisión documental posterior ejecuta su filtro propio, con 9 pruebas .NET y 16 Node aprobadas; no se presenta como una nueva ejecución de la suite funcional completa. Los resultados y pendientes anteriores se conservan como historial.

## Recuperacion y ciclo del broker - 2026-10-27

### Resultado real del ciclo Azure

Ejecucion 2026-10-27T21:28:08.957915Z a 2026-10-27T21:28:14.5415927Z: **aprobada**, codigo de salida 0. Se verificaron aislamiento inicial, recepcion y Complete (ACK), Abandon con reentrega y aumento de DeliveryCount, DeadLetter explicito y posterior lectura/retirada en DLQ. Se retiro tambien el mensaje sintetico de la prueba de publicacion anterior. Los tres mensajes nuevos constan retirados y `potentialResidualIds` esta vacio. Evidencia: [reporte del ciclo Azure](Evidencias/scrum245-azure-lifecycle-2026-10-27.json).

Esta evidencia supera el estado de ejecucion remota pendiente del parrafo de preparacion siguiente solo para el ciclo SDK/broker. Tambien supera el residuo documentado en la prueba inicial: el mensaje anterior ya fue retirado. No ejecuta el consumidor productivo, el agotamiento configurado de reintentos, la DLQ automatica, recuperacion Outbox, login HTTP ni proveedores. Los dos fallos de recuperacion permanecen abiertos.

Se agregaron cuatro pruebas en `tests/EmailRepository.Tests/OutboxRecoverySafetyTests.cs`, ejecutadas con `dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~OutboxRecoverySafetyTests --verbosity quiet --logger 'trx;LogFileName=scrum245-recovery-safety.trx' --results-directory .tmp/scrum245-recovery-results`.

Resultado: **2 aprobadas, 2 fallidas, 0 omitidas**. Aprobadas: persistencia previa a publicar conservando identificadores, y fallo de publicacion marcado REINTENTO con mensaje sanitizado. Fallidas: no debe publicar si la actualizacion retorna `success=true,data=false`; no debe republicar inmediatamente un Outbox recien marcado ENVIANDO. La segunda prueba modela el comportamiento de la consulta actual, que incluye ENVIANDO. Son pruebas del servicio con repositorio/cola simulados; no acreditan concurrencia ni recuperacion real en MySQL/Azure. Evidencia: [TRX de recuperacion](Evidencias/scrum245-recovery-safety-2026-10-27.trx). Los fallos se conservan como regresiones pendientes de corregir; la suite completa ya no debe describirse como totalmente aprobada sobre este arbol.

Se preparo y compilo `Tools/e2e-agent/run-scrum245-azure-probe.ps1 -Mode lifecycle`: recepcion PeekLock y Complete, Abandon con reentrega y DeliveryCount incrementado, DeadLetter explicito y retirada del mensaje de DLQ. Requiere Send + Listen y cola aislada sin consumidores. Puede retirar el mensaje sintetico anterior solo si coincide con el reporte y payload de prueba. Se detiene si encuentra mensajes ajenos o DLQ ocupada; no purga colas. Reporte previsto: `Tools/e2e-agent/reports/scrum245-azure-lifecycle-latest.json`. **Ejecucion remota pendiente**, no se considera aprobada por compilar. Estas operaciones SDK no prueban el consumidor productivo, agotamiento automatico de reintentos ni recuperacion del Outbox.

## Publicacion real en Azure Service Bus - 2026-10-27

Se ejecuto `Tools/e2e-agent/run-scrum245-azure-probe.ps1` con una cola confirmada por el operador como exclusiva de pruebas y sin consumidores activos. El ejecutable reutiliza `AzureServiceBusMessageBus` con captura oculta de la conexion; no registra secretos.

Resultado: publicacion aprobada y mensaje observado mediante Peek. MessageId y CorrelationId: `scrum245-probe-eece65d7e9f74e4f835fd78c66cc29dd`. Se verificaron identificadores del sobre y del payload y referencia de Outbox igual a cero. Inicio UTC: 2026-10-27T21:21:11.9448408Z; fin UTC: 2026-10-27T21:21:14.8179389Z. Evidencia: [reporte sanitizado](Evidencias/scrum245-azure-probe-2026-10-27.json).

Alcance: conectividad, autorizacion de envio/lectura y publicacion real del adaptador de transporte. Es una prueba de transporte, no un E2E del despacho: usa referencia empresarial deliberadamente invalida, sin MySQL, API, Worker ni proveedor. No acredita validacion de `ServicioColaCorreo`, autenticacion HTTP, ACK/NACK, reintentos, DLQ ni recuperacion post-commit. El mensaje no fue retirado y permanece como residuo de prueba; no habilitar consumidores sobre esta cola sin gestionar ese residuo. Los bloqueos arquitectonicos registrados permanecen pendientes.

Los apartados historicos siguientes describen ejecuciones anteriores; la falta de evidencia de broker queda superada solo para publicacion y Peek del transporte.

## Resultado de esta actualización (2026-09-17)

- API: `dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore --verbosity minimal`: 0 errores, 18 advertencias existentes.
- Suite de correo con MySQL 8.0.45 temporal: 79 aprobadas, 0 fallidas, 1 omitida (80 total).
- OpenSpec: `openspec validate scrum-245-mensaje-envio-a-cola-servicio-email-serv --strict`: válido.

Comando de integración:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/EmailRepository.Tests/Run-LocalMySql.ps1 -MySqlBin "$env:TEMP/email-mysql-8.0.45/mysql-8.0.45-winx64/bin"
```

El runner inicia una instancia independiente con base desechable y la detiene al finalizar. Carga empresa-fixture.sql, schema.sql y seed.sql. No modifica la base de pruebas del usuario.

Cobertura: selección explícita/implícita, inexistente, inactiva, ambigua, empresa incorrecta, caracteres de control, fallo de repositorio, ausencia de claim empresarial, aislamiento de claves, conflicto por cambio de remitente, persistencia antes de publicación, cancelación, errores HTTP, DTO JSON, modelo, DI y contrato V1. La integración real verifica mapeo de campos españoles, FK, unicidad, ON DELETE RESTRICT y ON UPDATE CASCADE. Incluye controlador -> servicio -> repositorio/MySQL -> cola en memoria y repetición idempotente.

Evidencia: [TRX de la ejecución](Evidencias/scrum245-from-email.trx).

## Inventario y E2E HTTP

Se ejecutó `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-245 --format json`. Resultado local_read_only; no hay runner específico para SCRUM-245. Se conserva el runner HTTP opt-in de SCRUM-244 con FromEmail omitido para usar el remitente único de la empresa del token.

La prueba HTTP está omitida explícitamente porque no se habilitó una API viva con credenciales para esta ejecución. La integración directa con controlador y MySQL cubre el flujo de datos, pero no sustituye la validación de autenticación/JWT por HTTP. No se verificó envío a proveedor ni broker externo: MessageBus es provisional en memoria y el consumidor es NoOp.

## Compatibilidad de base

DDL validado en MySQL 8.0.45. No se ejecutó una instancia MySQL 5.1 durante esta revisión. La tabla mantiene los tipos y la relación acordados con el usuario.

## Preparación de validación HTTP real

Se actualizó `Tools/e2e-agent/run-scrum244-e2e.ps1` y su runner para autenticar empresa 2, omitir FromEmail, repetir la misma clave, rechazar un remitente no autorizado y verificar 401 sin autenticación. La prueba de otra empresa requiere una segunda cuenta válida y que ese correo no esté configurado también para ella.

La API local respondió HTTP 200 en Swagger. Se abrió la consola interactiva para credenciales ocultas; todavía no se dispone del resultado de autenticación ni del reporte HTTP. No se considera aprobada la prueba viva hasta tener evidencia.

`Scrum245LiveDatabaseTests` realiza consultas de solo lectura tras un reporte HTTP exitoso: remitente/nombre, unicidad del outbox por correlación, reserva idempotente y conteo de claves anteriores. Se habilita con `SCRUM_245_LIVE_REPORT` apuntando a `Tools/e2e-agent/reports/scrum245-live-latest.json`. La compilación del verificador fue correcta.
## Validación obligatoria de formato

Se agregó validación de formato en el DTO y en el servicio. Si `To`, `Cc` o `Bcc` contiene un correo inválido, la solicitud completa se rechaza con `EMAIL_RECIPIENTS_INVALID`; no se registra outbox ni se publica cola. La prueba focal `InvalidRecipientRejectsWholeRequestRegardlessOfLegacyPartialOption` cubre el caso con dos destinatarios.

La existencia real del buzón queda preparada mediante `IEmailRecipientExistenceValidator` y `EmailDispatch:EnableRecipientExistenceValidation`, desactivada por defecto. No se ejecuta una consulta externa mientras no se registre una implementación de proveedor o directorio.


## Correcciones verificadas sobre el arbol actual - 2026-10-27

Suite final ejecutada con `tests/EmailRepository.Tests/Run-LocalMySql.ps1`: **103 aprobadas, 0 fallidas, 2 omitidas, 105 total**. Evidencia: [TRX corregido con MySQL](Evidencias/scrum245-safety-corrected-mysql-2026-10-27.trx). Las dos pruebas de recuperacion que fallaban quedan superadas por esta ejecucion; sus resultados originales se conservan como historicos. Se agregaron pruebas de reserva reciente, cancelacion, referencia fuera de INT, ACK condicionado a persistencia, reentrega ya enviada, estado no enviable, reserva perdida, rechazo del proveedor/reintentos y registro DI repetido de ambos proveedores.

La integracion MySQL agrega ocho actualizaciones competidoras del mismo ID/estado/intento: exactamente una obtiene la reserva. Comprueba ademas que un publicador tardio no sobrescribe ENVIADO. No se ejecuta SQL sobre la base del usuario. API: compilacion final con 0 errores, 6 advertencias. Runner Azure: 0 errores, 4 advertencias. OpenSpec estricto aprobado. Los contratos documentales se actualizaron con las dos firmas de actualizacion condicional; exportar simbolos fue un paso de generacion, separado de la validacion real posterior.

Pendientes: HTTP autenticado y verificacion DB posterior; recuperacion completa MySQL/Azure; consumidor productivo contra Azure sobre el codigo corregido. Se preparo `Tools/e2e-agent/run-scrum245-azure-probe.ps1 -Mode consumer`, que arranca AzureServiceBusEmailConsumer y ProcesadorMensajeCorreo reales con repositorio/proveedor simulados, sin envio real ni DB. Prueba confirmacion tras persistencia, rechazo temporal con exito posterior y dos rechazos que terminan en FALLIDO/DLQ. Requiere cola y DLQ vacias y Send + Listen. No debe declararse aprobado hasta disponer de `scrum245-azure-consumer-latest.json` exitoso.

Los casos ambiguos entre proveedor y DB y el vencimiento de reservas sin heartbeat siguen documentados en 04-Implementacion.md; no se afirma idempotencia del proveedor ni exactly-once.


## Consumidor productivo con Azure real - 2026-10-27

Ejecutado `Tools/e2e-agent/run-scrum245-azure-probe.ps1 -Mode consumer`: **aprobado**, salida 0. Inicio UTC 2026-10-27T22:05:12.050769Z; fin UTC 2026-10-27T22:05:16.4112135Z. Se uso AzureServiceBusEmailConsumer y ProcesadorMensajeCorreo productivos, Azure real y repositorio/proveedor simulados. Casos aprobados: cola/DLQ inicialmente vacias; exito con persistencia antes del ACK; rechazo temporal con reentrega y exito; dos rechazos con estado FALLIDO y DLQ. Los tres mensajes sinteticos se retiraron, sin residuos identificados. Evidencia: [reporte consumidor Azure](Evidencias/scrum245-azure-consumer-2026-10-27.json).

Esta ejecucion supera el pendiente de consumidor Azure indicado en apartados anteriores y completa la tarea 10.4. No usa MySQL real ni envia correos; siguen pendientes HTTP autenticado/DB posterior, recuperacion combinada MySQL-Azure y tratamiento formal de resultados inciertos/idempotencia del proveedor y reservas sin heartbeat. No equivale a aprobacion arquitectonica final ni publicacion.


## Preparacion de recuperacion MySQL-Azure - 2026-10-27

Se agrego `Tools/e2e-agent/run-scrum245-recovery-e2e.ps1`, que reutiliza el lanzador MySQL con opciones explicitas `-AzureRecoveryProbe`/`-RecoveryLocalOnly`. Sin esos switches el lanzador conserva la suite original. Cada ejecucion crea datadir temporal y puerto libre, carga fixture solo si la base esta vacia y detiene exclusivamente su servidor al finalizar. La conexion Azure se captura oculta y no se persiste.

Validacion previa ejecutada: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum245-recovery-e2e.ps1 -LocalOnly`: **aprobada**. Evidencia: [recuperacion MySQL con bus local](Evidencias/scrum245-recovery-local-2026-10-27.json). Uso repositorio, transaccion y recuperador reales, MySQL 8.0.45 desechable y bus en memoria. Verifico commit de Outbox/idempotencia/estado sin publicacion inicial, exclusion de registro reciente, reserva y publicacion al simular antiguedad, persistencia PUBLICADO y segunda recuperacion sin republicar. Se ajustan created_at/last_attempt_at del unico registro sintetico para simular tiempo transcurrido; no se mata un proceso ni se espera realmente 900 segundos.

La ejecucion combinada usa el mismo codigo con Azure real mediante `run-scrum245-recovery-e2e.ps1` sin LocalOnly. Requiere cola/DLQ vacias, Send + Listen y consumidores detenidos; compara el sobre Azure con el ID positivo de MySQL, verifica una sola publicacion y retira solo el mensaje propio. No arranca Worker ni proveedor, no autentica HTTP ni envia correos. Su reporte esperado es `Tools/e2e-agent/reports/scrum245-azure-recovery-latest.json`; permanece pendiente hasta evidencia exitosa. La tarea 10.6 no se marca completa por la validacion local.


### Primer intento combinado: fallo de verificacion del runner

El intento Azure 2026-10-27T22:15:39.2161771Z confirmo fixture MySQL, commit de tres entidades, exclusion de registro reciente, recuperacion/persistencia PUBLICADO y correspondencia del sobre Azure con el Outbox. Termino con `RECOVERED_ENVELOPE_NOT_VERIFIED` en la segunda inspeccion; no se declara aprobado. Evidencia preservada: [intento con cursor implicito](Evidencias/scrum245-azure-recovery-failed-cursor-2026-10-27.json). El mensaje `scrum245-recovery-fbf96e320d914114b9b1336708af7130` quedo identificado como residuo; MySQL temporal fue detenido.

La documentacion XML instalada de Azure.Messaging.ServiceBus 7.20.2 indica que las llamadas Peek consecutivas avanzan al siguiente mensaje. El runner reutilizaba el receptor sin indicar secuencia inicial, por lo que la segunda vista podia quedar vacia aunque el mensaje original siguiera presente. Se corrigieron las inspecciones de los probes para usar `fromSequenceNumber: 0`; se agregaron conteos de inspeccion y retirada condicionada al ID, correlacion, Outbox positivo, proveedor TEST_ONLY y payload del reporte anterior. Cualquier mensaje ajeno o DLQ ocupada detiene la prueba. La correccion modifica solo el runner, no el recuperador productivo. Se requiere repeticion Azure para completar la tarea 10.6.


### Recuperacion combinada MySQL-Azure aprobada

Repeticion corregida: **aprobada**, salida 0. Inicio UTC 2026-10-27T22:19:59.3036324Z; fin UTC 2026-10-27T22:20:05.8692151Z. Evidencia: [recuperacion real MySQL-Azure](Evidencias/scrum245-azure-recovery-2026-10-27.json). Completa la tarea 10.6. Uso MySQL desechable, RepositorioCorreo, transaccion de tres entidades, EmailOutboxRecoveryService, ServicioColaCorreo, AzureServiceBusMessageBus y Azure reales. Se simulo antiguedad del fixture tras el commit; no hubo publicacion inicial ni Worker/proveedor.

Casos: residuo anterior validado por ID/contenido y retirado; cola/DLQ vacias; commit Outbox/idempotencia/estado; registro reciente excluido; reserva/publicacion/persistencia PUBLICADO; sobre Azure con ID positivo e identificadores de MySQL; segunda recuperacion sin republicar. Las dos inspecciones desde secuencia cero devolvieron exactamente un mensaje cada una (`inspectionCounts=[1,1]`). El mensaje actual tambien se retiro y no quedaron residuos identificados. La instancia MySQL temporal fue detenida por el lanzador.

El intento fallido anterior se conserva como evidencia historica de la correccion del runner. Este resultado no acredita login HTTP, envio a proveedor, recuperacion tras matar un proceso, idempotencia del proveedor ni renovacion de reservas por heartbeat. Permanecen pendientes 10.5, 10.7, revision del commit final y publicacion.


## Diagnostico de autenticacion de solo lectura - 2026-10-27

Ante PASSWORD_DECRYPTION_FAILED se ejecuto `AuthenticationAudit --auth-audit` con habilitacion explicita, usando configuracion JSON de API/Development y variables de entorno sin imprimir valores. Empresa 2/modulo 12 activo: GESTOR DOCUMENTAL, alias da. Se revisaron los 78 registros de remit_dest_interno (cobertura completa, limite 200). 75 activos: 74 descifrables con Auto y OLD exacto, uno con campo cifrado vacio. Tres inactivos: los tres descifrables. No hubo Base64 invalido ni casos que funcionaran solo con la variante heredada alternativa. Evidencia agregada: [auditoria de autenticacion](Evidencias/scrum245-auth-readonly-audit-2026-10-27.json).

El mapeo del modelo usa Pasw_Encript con el mismo nombre de columna. El login descifra antes de verificar estado de la cuenta. Los resultados no demuestran un defecto general del cifrado y son compatibles con el fallo al leer una cuenta sin valor cifrado. No se identifica aun si esa cuenta es la ingresada en los intentos interactivos, porque el runner no conserva el usuario. Se necesita solo el login para contrastar el registro exacto; no la contrasena. No se mostraron ni persistieron usuarios, valores cifrados, texto descifrado o cadenas de conexion. No se modificaron cuentas ni codigo de autenticacion. La tarea 10.5 sigue pendiente.

Las conexiones da y wf respondieron; wfr fallo conexion/lectura y no es el alias seleccionado por modulo 12. Esa observacion no se atribuye al rechazo actual sin evidencia adicional.


### Validacion dirigida de los dos usuarios proporcionados

Se validaron los dos logins suministrados mediante SELECT parametrizado y SolicitaEstructuraUserGestion real. Ambos tienen un unico registro, coincidencia exacta de mayusculas/minusculas, estado activo, campo cifrado presente e identico entre modelo del repositorio y consulta SQL; Auto y OLD exacto descifran ambos. El primer usuario tiene fecha de acceso vencida, el segundo no. La cuenta activa con campo cifrado vacio encontrada en la auditoria agregada no es ninguna de estas dos. La DLL de Services de API y probe tiene el mismo SHA256.

Una unica prueba HTTP negativa por cuenta, con contrasena sintetica deliberadamente invalida, devolvio 400/PASSWORD_REJECTED en ambos casos: se alcanzo la comparacion de credenciales sin reproducir PASSWORD_DECRYPTION_FAILED. No se comparo una clave real suministrada ni se afirma login exitoso. Evidencia con logins anonimizados: [auditoria dirigida](Evidencias/scrum245-auth-targeted-redacted-2026-10-27.json). No se modificaron cuentas ni autenticacion; se continuara con la segunda cuenta, cuyo acceso no esta vencido, introduciendo su clave oculta en la ventana E2E. Tarea 10.5 abierta.


## Flujo HTTP autenticado y persistencia aprobados - 2026-10-27

Runner `Tools/e2e-agent/run-scrum244-e2e.ps1`: **1 escenario aprobado, 0 fallidos**, inicio 2026-10-27T23:03:29.303Z. Se confirmo la identidad seleccionada mediante la huella del login, sin guardar contrasena ni token. Casos: despacho con remitente implicito HTTP 200, replay idempotente con mismo MessageId y FueIdempotente=true HTTP 200, remitente no autorizado HTTP 409/EMAIL_SENDER_NOT_CONFIGURED y solicitud sin autenticacion HTTP 401. Otra empresa no se probo por falta de segunda cuenta; no atribuir aislamiento HTTP completo al nombre del escenario. Evidencia: [reporte HTTP](Evidencias/scrum245-http-live-2026-10-27.json).

Verificacion posterior: `SCRUM_245_LIVE_REPORT` apuntando al reporte y `dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~VerifyPersistedSenderAndNoDuplicateOutbox`: **1 aprobada, 0 fallidas, 0 omitidas**. Consulta de solo lectura confirma remitente/nombre contra expectativas y configuracion empresarial activa real, prefijo empresarial de clave, un Outbox y una reserva. Evidencia: [reporte DB](Evidencias/scrum245-http-database-2026-10-27.json) y [TRX DB](Evidencias/scrum245-http-database-2026-10-27.trx). Outbox sintetico ID 4 conservado como evidencia en la base de pruebas; sin eliminar ni alterar historico.

La API uso broker en memoria y Workers Azure desactivados, sin envio real. HTTP y Azure tienen evidencias independientes; no se afirma E2E HTTP-Azure combinado. El xUnit HTTP opt-in no se habilito con token persistido; la evidencia HTTP es el runner Node. Tarea 10.5 completada. Permanecen 10.7, revision final/plan de PR/CI y publicacion.


## Resultados inciertos y vencimiento: verificacion final de 10.7

Se agregaron cinco regresiones en EmailUncertainOutcomeTests: excepcion del proveedor, aceptacion con fallo al guardar ENVIADO, caida total DB posterior a aceptacion, proveedor lento al vencer la reserva y cancelacion durante el proveedor. Los casos de caida DB y proveedor lento fallaron inicialmente: [TRX previo](Evidencias/scrum245-uncertain-before-2026-10-27.trx). Se corrigio recuperacion para reservar ENVIANDO vencido como ENVIO_INCIERTO e incrementar intento, sin llamar a la cola.

Suite final con MySQL 8.0.45 desechable: **108 aprobadas, 0 fallidas, 2 omitidas, 110 total**. Las cinco regresiones pasan. [TRX final](Evidencias/scrum245-uncertain-final-mysql-2026-10-27.trx). La prueba MySQL confirma cuarentena/codigo/version, ausencia de publicacion del registro incierto y rechazo de actualizacion tardia del proveedor. El fixture contiene otros pendientes: se comprueba el registro incierto especificamente, sin prohibir recuperaciones legitimas ajenas al caso. La suite conserva dos opt-in omitidos; HTTP Node y DB real ya tienen evidencias aparte y no se suman como esos mismos tests. API: 0 errores, 6 advertencias. OpenSpec estricto aprobado.

Inventario read-only de base de pruebas: tres EN_COLA antiguos, un PUBLICADO y tres claves historicas sin prefijo empresarial. [Auditoria de despliegue](Evidencias/scrum245-outbox-rollout-audit-2026-10-27.json). No se cambiaron registros ni se activo Worker. Revisar y autorizar la disposicion de los EN_COLA anteriores antes de activar recuperacion sobre esa base: el conteo no autoriza su envio.

10.7 resuelta mediante conciliacion, sin garantias externas inventadas: no hay heartbeat, idempotencia remota verificada ni exactly-once. Un envio lento o desconocido puede requerir revision manual. No se mato un proceso ni se envio correo: tiempo/fallos se modelaron con dobles y la transicion se comprobo con MySQL real. El caso HTTP de otra empresa no se ejecuto; quedo excluido de este cierre por decision explicita del usuario el 2026-10-28 y no es bloqueante. Permanecen revision final ligada al commit, plan de PR/CI y publicacion.


## Decision de alcance de cierre - 2026-10-28

El usuario indico expresamente que no se validara el escenario E2E de segunda empresa por ser opcional. Se registra como **no ejecutado y excluido del cierre**, no como prueba aprobada ni pendiente bloqueante. Esta decision aplica exclusivamente al escenario HTTP entre empresas; conserva los requisitos de aislamiento empresarial y la cobertura automatizada existente. Los reportes historicos permanecen intactos. Para cerrar siguen pendientes revision arquitectonica del commit final, plan/publicacion de PR, CI e integracion/archivado; este escenario no requiere otra cuenta ni reabrir pruebas.


## Resolucion de F-01 y F-02 - 2026-10-28

Los hallazgos funcionales anteriores fueron corregidos y verificados sobre el arbol de trabajo. El informe JSON original se conserva como evidencia historica, no como estado actual del codigo.

- F-01 resuelto: ACS construye el mensaje con FromEmail persistido, sin fallback global; valida remitente y todos los destinatarios antes de invocar el SDK. Pruebas sin envio real verifican el mensaje construido, rechazo de valores invalidos/inyeccion, credenciales ausentes y cancelacion.
- F-02 resuelto mediante una base configurada por cola/instancia. Despacho, consumidor, Worker y recuperacion comparten opciones; otro alias se rechaza antes de acceder al repositorio o publicar. Se prueba el rechazo, aliases configurados DA/WF y el ciclo real del Worker con repositorio simulado. No se agrega enrutamiento multibase al DTO V1.
- Regresion inicial: 6 fallidas antes de corregir. Suite focal corregida: 53 aprobadas. Suite completa con MySQL desechable: 126 aprobadas, 0 fallidas, 2 opt-in omitidas (128 total). Los dos escenarios opt-in tienen evidencia HTTP/DB independiente anterior; no fueron reejecutados en esta suite.
- API compilada: 0 errores, 23 advertencias. Herramienta Azure compilada: 0 errores, 4 advertencias. No se enviaron correos reales ni se modificaron cuentas.

Evidencias TRX: [regresion inicial](Evidencias/scrum245-final-gates-before-2026-10-28.trx), [53 focales](Evidencias/scrum245-final-gates-fixed-2026-10-28.trx), [suite MySQL final](Evidencias/scrum245-final-mysql-2026-10-28.trx). Registro estructurado: `final-validation-2026-10-28.json` en el cambio OpenSpec.

Publicacion todavia bloqueada por G-01: falta aislar los commits finales, reconciliar plan de PR/sync y renovar revision/CI sobre sus SHA. Antes de habilitar Workers se deben disponer explicitamente los tres EN_COLA historicos. No se alteraron esos registros. No se ejecutaron push, PR, merge, despliegue ni cierre Jira.

## Validación documental posterior — 2026-10-28

Se actualizó la documentación contra fuentes y metadatos compilados: 61 tipos, 596 símbolos, ocho diagramas requeridos y diez casos de uso dentro del alcance explícito. Pasaron 9 pruebas .NET de contratos documentales y 16 pruebas Node, sin fallos ni omisiones. Se integró SCRUM-245 en el paso de documentación de la CI existente; no se ejecutó la CI remota.

Comandos, archivos, evidencia, exclusiones y límites: [11-Validacion-Documental.md](11-Validacion-Documental.md). Esta validación comprueba existencia, sintaxis y correspondencia estructural; no demuestra por sí sola fidelidad completa de comportamiento ni cobertura de todos los casos de uso. Se verificó que 62 fuentes de aplicación del manifiesto anterior conservan sus SHA-256. No se modificó lógica ni se enviaron correos.

Ampliación posterior del esquema textual: [05-Flujo-Tecnico-Completo.txt](Diagramas/05-Flujo-Tecnico-Completo.txt). Resultado documental actualizado: 9 pruebas .NET y 18 Node aprobadas, nueve archivos requeridos (ocho Mermaid y un .txt). Se añadieron regresiones por archivo textual ausente y firma alterada. Evidencia y comandos en el apartado final de 11-Validacion-Documental.md; no implica otra ejecución de pruebas funcionales ni CI remota.
