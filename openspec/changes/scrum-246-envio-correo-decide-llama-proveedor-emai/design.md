## Estado actual — 2026-11-05

La implementación continúa en los repositorios principales por instrucción del usuario. Las secciones de baseline y plan posteriores conservan contexto histórico. El Worker ahora tiene límites persistentes, clasificación compatible, scopes por mensaje, configuración validada, salud pasiva y telemetría sanitizada. Opciones exactas y límites: `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/02-Cambios-Tecnicos.md`. Estado de tareas y evidencia actuales: tasks.md y `Evidencias/worker-hardening/manifest.json`. No se declara CI remota, activación, envío real ni cierre completo.

## Context

### Política temporal local aprobada posteriormente

El usuario aprobó RetainAllDuringTests: conservar copias válidas de adjuntos durante las pruebas de SCRUM-246, sin borrado automático. La definición definitiva se difiere explícitamente para revisarla al cerrar el ticket y antes de activar limpieza en producción. La propuesta de 30 días no se activa por esta aprobación ni por cerrar el ticket. Se conserva RetentionDays=null y se registra Lifecycle en el perfil privado. Evidencia y seguimiento: Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/19-Conservacion-Adjuntos.md. Esta decisión resuelve el criterio de conservación/limpieza local de 10.5, manteniendo los requisitos separados de almacenamiento compartido, respaldo externo y despliegue.

### Decisión posterior: conexión de trámites diferida

Por instrucción expresa del usuario, la selección/asociación de documentos definitivos y la autorización documental específica de RESPUESTA_CORRESPONDENCIA, RADICACION_SALIDA y ENVIO_DOCUMENTO_OFICIAL se difieren hasta definir su arquitectura. No son un requisito de cierre de la entrega del motor común de adjuntos. Se conservan `IEmailAttachmentSource`, su default denegado y `EmailDispatch:Attachments:Enabled`; el adaptador y su configuración se incorporarán en un alcance posterior.

Las menciones anteriores a adaptadores pendientes se interpretan como dependencias de habilitación del trámite futuro, no como implementación comprometida en este alcance. Esa decisión no habilita bypass de permisos, no activa adjuntos y no cambia las otras dependencias de esquema, almacenamiento, scanner, retención y despliegue. Tampoco declara completadas las tareas W01..W10 restantes.

### Ampliación autorizada que prevalece sobre las exclusiones originales

Se conserva el plan original W01..W10 y se agrega la sección 9 de tasks.md para adjuntos opcionales. La autorización del usuario permite modificar exclusivamente componentes Email de Models/DTOs/Repository/Services/API y entregar DDL; no permite modificar el gabinete. Los párrafos originales que excluyen cambios de esquema o contrato HTTP describen la línea base previa a esta ampliación.

Decisiones de adjuntos:
- `SolicitudEnvioCorreoDto.Adjuntos` contiene referencias opacas de 32 caracteres generadas por `IEmailAttachmentStore.PrepareAsync`, no rutas ni URLs. Su ausencia equivale a lista vacía.
- La preparación exige `IEmailAttachmentSource.OpenAuthorizedAsync` y `IEmailAttachmentScanner.IsSafeAsync`; los defaults deniegan. No se simula autorización documental a partir de existencia de una respuesta. Cada productor requiere un adaptador autorizado y probado antes de habilitarlo.
- La copia reside en un volumen persistente compartido exclusivo de Email, fuera de gabinete, carpetas temporales y webroot. Sobrevive a cambios del origen y reinicios; durabilidad física, ACL, cifrado, copias de seguridad y montaje compartido deben verificarse en despliegue.
- El contexto vincula referencia con empresa, usuario, alias, proceso, entidad e identidad de negocio. El contexto HTTP proviene de claims; los productores internos deben suministrarlo desde su identidad confiable.
- `ra_email_outbox_adjunto` tiene FK a Outbox y UNIQUE por correo/orden. No hay FK ni escrituras al gabinete. `cantidad_adjuntos` y `hash_manifiesto_adjuntos` en Outbox detectan filas faltantes; no forman parte de las actualizaciones de estado.
- La referencia física se excluye de la huella canónica: copias nuevas del mismo documento/versión/contenido/metadatos son equivalentes. Orden, rol, nombre, tipo, tamaño, hash y origen sí participan. La huella antigua de correos vacíos se conserva.
- El motor Dapper existente inserta Outbox/reserva/estado/adjuntos en una transacción y valida InnoDB. Un fallo del cuarto INSERT revierte todos los registros. Las copias quedan previamente preparadas; un resultado DB incierto nunca autoriza borrarlas automáticamente.
- El Worker adquiere el CAS existente, carga el manifiesto y verifica todos los archivos antes de llamar al proveedor. Fallo permanente -> FALLIDO durable antes de DLQ. Indisponibilidad de lectura anterior al proveedor -> REINTENTO, sin clasificarla como aceptación incierta. Reintentos usan las mismas referencias persistidas.
- Azure usa el overload explícito `IEmailAttachmentProvider`; el método legacy rechaza Outbox con adjuntos para no omitirlos. Certimail y adaptadores sin capacidad no pueden enviarlos.
- Los límites son política local configurable y conservadora, con presupuesto Base64 y margen de sobre. Deben contrastarse con la cuota/capacidad real del proveedor. No se sustituyen archivos por URL.
- No se implementa borrado automático por TTL: las copias comprometidas se conservan. Limpieza de huérfanos y eliminación posterior requieren política operativa, reconciliación con DB y exclusión frente a solicitudes concurrentes. Permanecen como dependencia de activación y no se declara resuelta la gestión de capacidad.
- Habilitación por defecto false. Primero migración y todos los consumidores actualizados; después habilitar productores. No se considera V1 compatible funcionalmente con Workers antiguos.

ERR-01..ERR-08 aplica a los errores nuevos del contrato HTTP existente. Se reutiliza `AppResponses`, `EmailFailureDiagnostics`, correlación y mensajes sanitizados. Los resultados y bloqueos deben registrarse con pruebas reales, sin certificar cumplimiento por diseño.

SCRUM-246: https://contasoftcompany.atlassian.net/browse/SCRUM-246. Jira y PROMPT246_6.txt se compararon sin diferencias de contenido tras normalizar formato ADF, listas, BOM y espacios. SHA256 del archivo local usado: `eb730f37716b312fda8d237ce13b7acb3e9eab5f7585492c1d6b5567a3496a57`. Este diseño es una propuesta de implementación; no declara pruebas funcionales ejecutadas ni brechas resueltas.

### Línea base inspeccionada

| Repositorio | SHA | Archivos revisados relativos a su raíz |
|---|---|---|
| DocuArchiCore | 4fec9fa56b5c08c1fd999cf6b55bb6cc9e680c59 | tests/EmailRepository.Tests/EmailConsumerSafetyTests.cs, EmailUncertainOutcomeTests.cs, EmailFinalReviewRegressionTests.cs; Tools/documentation-tests; artefactos SCRUM-246 |
| MiApp.Services | ce728b92662ae86ba0ea8a4d3c93ee0cb49a3aa3 | Service/Email/Queue/{AzureServiceBusEmailConsumer,EmailDispatchWorkerHostedService,ProcesadorMensajeCorreo,EmailOutboxRecoveryService,EmailQueueOptions,QueueHealthCheck,AzureServiceBusMessageBus}.cs; Service/Email/{IEmailProvider,CertimailEmailProvider,AzureCommunicationServicesEmailProvider}.cs |
| DocuArchi.Api | e4966c48ac128829115641b125c008ce0600d237 | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs |
| MiApp.Repository | 1133fe1b1959005ef0b91effaad7826e95618c14 | Repositorio/Email/{IRepositorioCorreo,RepositorioCorreo.OutboxRecovery,RepositorioCorreoHealthCheck}.cs |
| MiApp.DTOs | 6a38c2d28c5d7531db2b8e466b76e1e00ed5a08a | DTOs/Email/Queue/EmailQueueMessageV1.cs |
| MiApp.Models | e4cc4bc67790b2ffdcf56565e24dad64b10a78cf | Models/Email/RaEmailOutbox.cs |

### Hallazgos: existente frente a brecha

| Área | Comportamiento observado | Delta previsto |
|---|---|---|
| Exclusión | Actualización condicional por id, estado activo, estado_envio e intento; perdedor no envía | Preservar y probar con MySQL real y dos procesadores; no agregar locks ficticios |
| Incertidumbre | Excepción -> ENVIO_INCIERTO; ENVIANDO vencido -> cuarentena sin republicar | Preservar con cancelación, fallo de persistencia y carrera con recuperación |
| Lectura | !success y data null devuelven outbox_not_found | Diferenciar fallo técnico de ausencia y acotar redelivery sin invocar proveedor |
| Proveedores | EmailProviderResult tiene Success e identificadores/errores, sin clasificación | Añadir clasificación interna compatible; no inferir rechazo de una excepción arbitraria |
| Intentos | Procesador agota por DeliveryCount; recuperación incrementa Intento y puede republicar REINTENTO | Evitar presupuesto reiniciado y multiplicación por SDK/broker; definir propietario de cada reintento |
| Concurrencia | PrefetchCount se usa como MaxConcurrentCalls; prefetch real es 0 | Opción MaxConcurrentCalls separada con fallback compatible; prefetch real explícito |
| Scope | Hosted service mantiene un scope de consumidor durante toda su vida | Un scope de procesamiento por callback; no compartir dependencias scoped entre mensajes |
| Salud | QueueHealthCheck solo valida configuración; texto actual dice disponible | Estado preciso de configuración/ejecución sin afirmar conexión remota comprobada |
| Logs | Hosted service usa LogError(ex, ...) | Diagnóstico controlado también en reinicio y errores del SDK |
| Certimail | CERTIMAIL_INTEGRATION_BLOCKED explícito | Rechazo definitivo sin redelivery indefinida; sigue sin envío/evidencia real |

## Context Reference

- openspec/context/multi-repo-context.md: inventario regenerado para los worktrees de lectura; Servicios -> Repository/DTOs/Models, API -> Servicios, Core -> integración.
- openspec/context/OPSXJ_BACKEND_RULES.md: respetar capas, interfaces en límites sustituibles, repositorio DapperCrudEngine + QueryOptions, SQL parametrizado, compatibilidad y pruebas reales.
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md: guía arquitectónica consultada; no se convierte en certificación del cambio.
- Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md: ERR-01..08 aplica si se modifica contrato/manejo de errores HTTP.
- Conflictos de plantilla: DI permanece en EmailServiceCollectionExtensions, no registros individuales en Program.cs; no try/catch en cada función que oculte cancelación, cause settlement doble o pierda causa; tests legacy de Tramite/fecha_limite_acceso no son criterios del Worker. Usar fixture MySQL desechable existente sin exigir Docker cuando el runner actual soporta otra ejecución aislada.
- Las rutas existentes y las de Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/ quedan definidas por el prompt y este diseño; no requieren una nueva elección del usuario.

## Goals / Non-Goals

**Goals:** completar las brechas observadas preservando exclusión, Outbox V1, respuesta HTTP, aceptación durable antes de ACK y cuarentena sin reenvío automático incierto; demostrarlo con pruebas y documentación trazables.

**Non-Goals:** nueva API/frontend/webhook; migrar DB/modelos; entrega exactly-once; entrega al buzón por WaitUntil.Started; integración/evidencia Certimail; circuito de reconciliación automática con proveedor; breaker completo; activar Worker o correo productivo. La prueba opcional de segunda empresa no se reabre.

## Decisions

### D1. Extender los componentes actuales

Conservar EmailDispatchWorkerHostedService, AzureServiceBusEmailConsumer, IProcesadorMensajeCorreo/ProcesadorMensajeCorreo e IEmailProviderResolver/IEmailProvider. TrabajadorCorreo es nombre funcional histórico, no otra clase obligatoria. Evita dos consumidores y contratos paralelos.
Contrato existente: ProcesarAsync(EmailQueueMessageV1 mensaje, int entrega, string alias, CancellationToken ct) -> Task<ResultadoMensajeCorreo>; ResultadoMensajeCorreo(bool Confirmar, bool EnviarDlq, string Codigo).
Repositorio existente: ObtenerOutboxPorIdAsync(int idEmailOutbox, string defaultDbAlias, CancellationToken cancellationToken = default) -> Task<AppResponses<RaEmailOutbox?>>; ActualizarEstadoOutboxCondicionalAsync(RaEmailOutbox entity, string estadoEsperado, int intentoEsperado, string defaultDbAlias, CancellationToken cancellationToken = default) -> Task<AppResponses<bool>>.
No cambiar esquema ni firmas de Repository en el plan inicial. Si las pruebas reales muestran una insuficiencia, documentar la brecha y revisar impacto antes de añadir un contrato.

### D2. Sobre y fuente confiable

Validar JSON, IdEmailOutbox dentro de int positivo, MessageId/CorrelationId y coherencia broker-sobre-Outbox; cotejar proveedor persistido. El alias viene de EmailDispatchOptions.DefaultDbAlias, no del mensaje. Usar FromEmail, destinatarios y contenido persistidos, sin recurrir al remitente global. V1 no contiene idEmpresa: no inventar esa validación ni atribuirle aislamiento por empresa inexistente; preservar el alcance por base y el snapshot ya resuelto por despacho.
Los campos funcionales adicionales se inventarían si solo se nombran en el prompt: documentar los que existen y su uso real. La cola física es QueueName; no imponer correo.enviar.v1. LogicalQueueName actual tiene valor validado email-dispatch.

### D3. Estado y settlement

| Condición | Estado/acción de procesamiento | Settlement esperado |
|---|---|---|
| JSON o referencia inválida, identidad/proveedor discordante | Sin proveedor | DeadLetter seguro |
| success=false de lectura | Error técnico diferenciado; sin proveedor | Abandon acotado / DLQ al límite del broker |
| Lectura exitosa sin fila | Ausencia diferenciada; sin proveedor | Abandon acotado / DLQ al límite del broker |
| ENVIADO | Ningún reenvío | Complete |
| FALLIDO o ENVIO_INCIERTO | Sin proveedor; revisión | DeadLetter |
| ENVIANDO | No competir; recuperación vencida lo pone incierto | Abandon acotado; no resetear a EN_COLA |
| EN_COLA/PUBLICADO/REINTENTO/PUBLICANDO | CAS -> ENVIANDO e intento actualizado | Continuar solo si se adquirió |
| Otro estado / CAS perdido | Sin proveedor | DLQ para estado no enviable; Abandon para carrera |
| Proveedor aceptó + ENVIADO durable | ProviderMessageId y SentAt persistidos | Complete |
| Proveedor aceptó + escritura falló | Intentar ENVIO_INCIERTO; si DB falla queda ENVIANDO | Sin Complete; redelivery/recuperación sin reenvío |
| Rechazo transitorio confirmado con presupuesto | REINTENTO durable | Abandon acotado |
| Rechazo definitivo/agotado | FALLIDO durable | DeadLetter; si no se persiste, no confirmar silenciosamente |
| Excepción/cancelación/timeout con resultado posible | ENVIO_INCIERTO o ENVIANDO para recuperación | Nunca Complete ni reenvío automático |

El consumidor posee el lock de broker y ejecuta un solo settlement por callback. No usar IMessageBus.AckAsync/NackAsync (Azure los rechaza sin lock). DeadLetter ya es terminal y no lleva ACK adicional. No introducir DLQ manual paralela basándose en DeadLetterQueueName.

### D4. Clasificación compatible de proveedores

IEmailProvider.SendAsync(RaEmailOutbox outbox, CancellationToken ct) -> Task<EmailProviderResult>; IEmailProviderResolver.Resolve(string providerCode) -> IEmailProvider se preservan.
Agregar a EmailProviderResult una propiedad opcional/no posicional de clasificación, evitando romper constructor y Deconstruct actuales. Distinguir rechazo confirmado transitorio, definitivo y resultado desconocido. Para adaptadores heredados que retornan false sin clase, mantener fallback transitorio acotado; Success=true siempre exige la persistencia posterior. Certimail bloqueado, proveedor no registrado y errores locales de remitente/destinatarios/configuración son no enviables y no deben gastar reiteradamente llamadas externas.
No clasificar HTTP del SDK por intuición: confirmar contrato del SDK instalado y si puede afirmarse que no hubo aceptación. Excepción no demostrablemente anterior a la aceptación -> incierta. No añadir una propiedad EsErrorTransitorio a V1 ni cambiar JSON HTTP.

### D5. Presupuesto de reintentos y recuperación

Preservar por defecto la semántica actual de MaxRetries como umbral de entregas (incluye la primera), explicando nombre legacy. Para los valores existentes 0/1 el máximo efectivo es una entrega; no interpretar cero como infinito. Introducir, si es necesario, límite explícito de adquisiciones persistentes que no dependa de DeliveryCount, porque la recuperación puede generar un mensaje nuevo.
Intento actual es versión CAS e incluye reservas de recuperación: no anunciarlo como conteo puro de llamadas al proveedor. Se utilizará como presupuesto conservador de adquisiciones; puede agotar antes de enviar y eso debe ser visible. Definir la guarda previa al CAS y que recuperación no republique REINTENTO agotado; puede seguir recuperando publicaciones iniciales sin afirmar que se consumió un envío.
DeliveryCount limita también fallos que nunca llegaron al CAS (DB ausente/caída). Configurar/verificar MaxDeliveryCount y DLQ nativa en la cola de pruebas; no inventar lectura de configuración remota si solo existe permiso Send/Listen. Si el contador del broker o su política no puede verificarse, declarar el bloqueo.
Mantener RetryDelaySeconds fijo en este alcance; ningún requisito exige implementar backoff exponencial. Espera acotada dentro del callback debe caber en ventana de procesamiento/renovación. SDK y broker no deben añadir presupuestos de envío multiplicativos invisibles. Documentar el máximo real configurado.

### D6. Scopes, opciones y cierre

El consumidor durable captura solo dependencias seguras para concurrencia y un IServiceScopeFactory; resuelve IProcesadorMensajeCorreo en un AsyncServiceScope por mensaje. Probar dos mensajes simultáneos con dependencias diferentes y descarte del scope. Mantener compatibilidad de consumidores existentes al adaptar constructores internos y DI.
Separar MaxConcurrentCalls de PrefetchCount con propiedad opcional y fallback al valor legacy; ausencia de nueva propiedad mantiene concurrencia previa y prefetch 0. Activar prefetch real solo explícitamente. Opciones nuevas de tiempo máximo de handler, renovación automática y apagado deben tener unidades/rangos, defaults documentados y ValidateOnStart; no publicar defaults numéricos sin contrastar SDK y pruebas.
Procesamiento usa token enlazado cancelable. Limpieza StopProcessingAsync usa plazo acotado, no CancellationToken.None ilimitado. Cancelar antes de enviar no llama proveedor; cancelar durante envío conserva incertidumbre y no libera estado a una condición reenviable.

### D7. Salud y observabilidad

Reutilizar QueueHealthCheck y RepositorioCorreoHealthCheck; componer WorkerHealthCheck solo si hace falta un estado de ejecución que ambos no representen. Configuration-valid no implica broker accesible; checks pasivos no consumen ni publican. Consulta de repositorio con timeout y respuesta sanitizada; proveedor registrado/configurado no equivale a proveedor remoto saludable. No agregar endpoint para exponer salud.
ActivitySource/Meter del Worker y etapas recepción, validación, lectura, adquisición, proveedor, persistencia, settlement. Propagar W3C solo si el transporte trae contexto; no introducirlo como propiedad de V1 por defecto. Logs controlados con stage/durationMs/código; sin excepción cruda en hosted service/SDK. Métricas con etiquetas de baja cardinalidad. Sin usuario/empresa/requestId inventados.

### D8. Aplicabilidad de errores HTTP

Tipo: proceso backend asíncrono; apiErrorReview.scope previsto not_applicable: se cambian procesamiento/diagnóstico interno y DI, sin contrato ni manejo de errores HTTP. Conservar pruebas de regresión HTTP existentes; no declararlas ejecutadas durante este refinamiento.
Si el diff posterior modifica respuesta, propagación de causa o factory HTTP, reclasificar a existing_api_errors y exigir ERR-01..08 con código, pruebas reales, HTTP serializado Production, correlación y hashes conforme a la norma. En traspasos a satélites incluir el enlace a la norma; AGENTS del coordinador no se hereda.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/756

Full reconstruct policy: final_integration

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | compatible_change | repo_build | none | Modelos Email y manifiesto de adjuntos; compatibilidad aditiva |
| 2 | MiApp.DTOs | compatible_change | repo_build | none | Referencias opcionales de adjuntos; contrato sin adjuntos preservado |
| 3 | MiApp.Repository | compatible_change | repo_build | MiApp.Models, MiApp.DTOs | Persistencia atomica Email; migracion entregada y consumidores inventariados antes de activar |
| 4 | MiApp.Services | compatible_change | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | Worker y almacenamiento; pruebas focales y referencias inmutables de dependencias |
| 5 | DocuArchi.Api | compatible_change | repo_build | MiApp.Services | Composicion/scopes/health y perfil privado; SHA inmutable de Services |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api, MiApp.Repository, MiApp.DTOs, MiApp.Models, DocuArchiCore.Abstractions | Reconstruccion y regresion; satelites requeridos mergeados |

La ampliacion autorizada de adjuntos requiere PRs de Models, DTOs y Repository, ademas de Services y API. Abstractions permanece como dependencia de build sin cambios y Web no aplica. sync.md/orchestration-state.json ya distinguen estos impactos; los HEAD locales y hashes de archivos no certifican publicacion ni CI. La tarea 1.4 conserva pendiente resolver SHAs remotos inmutables y PRs reales antes de publicar; no sustituirlos por SHAs futuros ficticios.

## Risks / Trade-offs

- Proveedor aceptó y DB cayó -> priorizar ausencia de doble envío; cuarentena reduce disponibilidad y requiere conciliación operativa.
- Intento cuenta versiones de recuperación -> límite conservador puede fallar antes de N envíos; documentar y probar, sin migración silenciosa de contador.
- Recuperación compite con envío lento -> transición a incierto invalida CAS tardío; no degradar estado ni reenviar.
- SDK/broker no verificados remotamente -> no afirmar renovación, límites remotos ni envío real; fijar comprobación y bloqueo en pruebas.
- Scope por mensaje cambia construcción -> cubrir DI, liberación y regresión; sin scoped compartido.

## Migration Plan

1. Reconstruir workspace aislado con SHAs revisados y verificar aliases/opciones; no activar consumidor contra datos reales.
2. Implementar delta compatible de Services y luego composición API; V1, DTOs públicos y tablas permanecen.
3. Ejecutar pruebas y publicar Core #756 con manifiesto de satélites inmutables aprobados; no declarar código completo por haber refinado el diseño.
4. Despliegue separado: revisar EN_COLA heredados, configuración y destinatarios antes de activar. Si rollback: detener consumidores, preservar ENVIANDO/ENVIO_INCIERTO y provider IDs; nunca resetear registros inciertos. Regresar binarios solo tras evaluar compatibilidad de opciones nuevas y estado durable.

## Open Questions

- La clasificación de errores ACS debe verificarse contra el SDK instalado y contrato oficial; mientras no se pueda demostrar rechazo, el resultado es incierto.
- Valores de límites nuevos y política remota MaxDeliveryCount requieren inventario de configuración de pruebas; no exigir acceso de gestión si no se dispone, pero documentar el bloqueo.
- No se revisaron todos los módulos ni endpoints de los seis repos; el alcance es Email y las dependencias citadas. Envío real ACS, Certimail, segunda empresa y producción no están acreditados por este refinamiento.

## Centralización DA/WF autorizada

EmailDispatch.DefaultDbAlias conserva el destino único de Outbox, catálogos, remitente, consumidor y recuperación. AcceptedSourceDbAliases es un conjunto explícito, vacío por defecto y tolerante a la carga repetida de configuración existente. Solo permite enrutar solicitudes de orígenes autenticados enumerados; no acepta aliases del cuerpo HTTP ni cambia claims. El alias original se conserva al autorizar adjuntos. Las claves idempotentes de orígenes enrutados incluyen el origen dentro del hash; las claves directas mantienen su formato anterior. Empresa y remitente continúan resolviéndose con el identificador de empresa autenticado. WF no recibe DDL Email. La decisión sobre cuatro correos heredados sigue siendo un gate de activación.

## Verificación del Worker manual en DA — 2026-11-18

Perfil EmailDaManual para API y Worker en un solo host local, con credenciales en el archivo privado central y únicamente opciones no sensibles en entorno. Se verifica primero el consumidor/recuperador sin adjuntos; después se habilita el motor común conservando DeniedEmailAttachmentSource. El hook operativo observa HostBuilt y estado/health del Worker, fuera de la compilación del producto y sin nuevos endpoints. La verificación exige cola y Outbox sin pendientes, cancelaciones preservadas y cierre ordenado. El proceso de prueba se detiene; el perfil queda disponible para inicio manual. No se instala servicio permanente ni se declara entrega nueva de correo. Evidencia: 40-Worker-DA-Manual-Verificado.md.
