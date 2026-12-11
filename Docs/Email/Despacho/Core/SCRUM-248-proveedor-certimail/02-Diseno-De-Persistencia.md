# SCRUM-248 — Esquema observado y diseno de persistencia

Fecha de inspeccion: 2026-11-20. Actualizacion 2026-11-23: existe una primitiva local de preparacion atomica implementada y probada; sin migraciones ni conexion al Worker. El diseno de identidad/roles y transporte sigue condicionado al contrato. Ver 02-Cambios-Tecnicos.md y 05-Pruebas.md para evidencia y limites del incremento.

## 1. Alcance de la verificacion

El primer intento de DA con mysql.exe 8.0.45 devolvio 1045. Al reproducir el metodo anterior con MySql.Data 9.5.0 y el mismo perfil privado, la conexion a DA/docuarchi funciono. Se verifico metadata y DDL de MySQL 5.1.37-community sin modificar credenciales, usuarios, permisos o tablas. La conclusion inicial sobre necesitar otro perfil queda corregida; ver 03-Trazabilidad-De-Acceso-DA.md y Evidencias/20261120-esquema-DA.json.

Se consulto la instancia real local de pruebas email_s246_local, iniciando su directorio de datos existente, sin inicializar ni sembrar tablas. Consultas limitadas a SHOW, information_schema y conteos agregados; no se devolvieron destinatarios, cuerpos, remitentes ni identificadores de mensajes. La instancia iniciada para esta revision se detuvo al terminar. No se inicio API, Worker ni transporte externo.

Resultado local: MySQL 8.0.45, InnoDB, tablas utf8mb3_general_ci, aislamiento REPEATABLE-READ, 7 Outbox y 0 evidencias. Resultado DA: MySQL 5.1.37-community, InnoDB, tablas utf8_general_ci, REPEATABLE-READ, 4 Outbox y 0 evidencias. Las claves, nulabilidad y falta de unicidad por destinatario descritas abajo se contrastaron tambien con DA. Cero duplicados con evidencia vacia no demuestra idempotencia ni concurrencia. La version y collation observadas en DA condicionan la futura migracion; no aplicar supuestos exclusivos de MySQL 8.

Evidencia: Evidencias/20261120-esquema-local.json. La configuracion de conexion y diagnosticos de autenticacion permanecen privados.

## 2. Estructura observada

| Tabla | Claves y restricciones verificadas en la instancia local | Consecuencia |
|---|---|---|
| ra_email_outbox | PK id_email_outbox INT UNSIGNED; UNIQUE message_id(80); idempotency_key(180) nullable con indice ordinario; estado_envio(50), intento INT | La identidad de mensaje no reserva por destinatario; el control de concurrencia actual usa estado/intento. |
| ra_email_idempotencia | PK propia; UNIQUE idempotency_key(180); FK nullable id_email_outbox a Outbox | Reutilizar reserva de operacion existente; no crear un segundo motor de idempotencia del envio. |
| ra_email_evidencia_certificada | PK propia; FK nullable id_email_outbox; message_id(80), correlation_id(120), destinatario_original(255), destinatario_certificado(300) obligatorios | Puede contener registros sin padre; el nuevo flujo certificado debe exigir padre y coherencia con su Outbox. |
| ra_email_evidencia_certificada | certimail_message_id(150), fechas, rutas PDF/XML y hashes nullable; estado_evidencia(50) obligatorio, defecto PENDIENTE | No fabricar identificadores, fechas de entrega ni documentos para satisfacer campos. El destinatario certificado obligatorio requiere regla contractual confirmada antes de insertar la evidencia inicial final. |
| ra_email_evidencia_certificada | Indices ordinarios por Outbox, MessageId, CorrelationId, radicado, entidad, identificador Certimail y estado; solo la PK es unica | Los CRUD actuales permiten duplicados logicos; consultar y luego insertar no garantiza exclusividad entre procesos. |
| ra_email_estado | FK a Outbox e indices ordinarios por MessageId/CorrelationId/estado | Un evento de estado puede incorporarse en la transaccion local; no equivale a evidencia juridica. |

No se encontro columna id_empresa en Outbox ni evidencia. Tampoco rol To/Cc/Bcc o identidad normalizada de destinatario en la evidencia. El schema.sql versionado es una fixture: en la instancia local se verificaron ademas cantidad_adjuntos INT UNSIGNED y hash_manifiesto_adjuntos CHAR(64) ASCII/binario, agregados por el delta de adjuntos. El modelo representa estos datos con tipos C#; no confundir atributos de modelo con DDL.

## 3. Componentes existentes que se conservan

- MiApp.Services/Service/Email/Queue/ProcesadorMensajeCorreo.cs: obtiene el Outbox y lo reclama mediante ActualizarEstadoOutboxCondicionalAsync antes del proveedor. Conserva ENVIANDO, intento y manejo de resultado incierto.
- MiApp.Repository/Repositorio/Email/RepositorioCorreo.OutboxRecovery.cs: la actualizacion condicional filtra id_email_outbox, estado=1, estado_envio esperado e intento esperado.
- MiApp.Services/Service/Email/Queue/EmailOutboxRecoveryService.cs: ENVIANDO vencido pasa a ENVIO_INCIERTO; no debe reenviar para reparar evidencia.
- MiApp.Repository/Repositorio/Email/RepositorioCorreo.cs: RegistrarEvidenciaCertificadaAsync llama a InsertAsync; ActualizarEvidenciaCertificadaAsync llama a UpdateAsync; ObtenerEvidenciasPorMessageIdAsync es consulta paginada. No comparten por si mismos una transaccion con la reclamacion del Outbox.
- MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.Dispatch.cs ya ofrece una transaccion para el alta de Outbox, idempotencia, estado y adjuntos. Sirve como patron de integracion; no afirma que soporte la preparacion certificada de un Outbox existente.

## 4. Identidad, empresa y alias

La unidad de envio sigue siendo el Outbox existente. La unidad de evidencia local sera cada destinatario del conjunto preparado e inmutable del mensaje, con su rol cuando el contrato lo requiera. No usar CorrelationId ni el identificador remoto nullable como barrera de unicidad; MessageId tampoco sustituye la identidad por destinatario.

Toda operacion usa una unica conexion/transaccion resuelta desde el alias confiable; no aceptar un alias nuevo desde destinatarios, proveedor o datos libres de cola. La FK y el ID de Outbox solo tienen significado dentro de esa base. No comparar ni reutilizar reservas entre aliases o bases distintas.

ServicioDespachoCorreo persiste una clave generada con prefijo email:empresa:<id>: y hash; el origen enrutado se incorpora al hash de entrada. El nuevo flujo debe validar su procedencia y consistencia con la reserva existente. El nombre de remitente, CreatedBy, CodigoProceso o una direccion no son prueba de empresa. No recuperar la empresa de texto arbitrario de la solicitud o cola. Los Outbox legados sin contexto persistido verificable se bloquean para certificacion hasta conciliacion. Si esta garantia no puede demostrarse con los datos reales, sera necesario persistir contexto tipado adicional; no se infiere id_empresa ni se aprueba una migracion sin DDL/analisis de registros reales.

## 5. Clave por destinatario y cambio de esquema propuesto

Decision propuesta: ampliar la evidencia existente, conservando filas legadas. No crear otra cola, Worker o tabla paralela de envios.

| Elemento propuesto | Finalidad y condicion |
|---|---|
| destinatario_key CHAR(64), ASCII/binario | SHA256 de una representacion versionada, UTF-8 y sin ambiguedad de longitudes de la identidad del destinatario preparado. No es un ID remoto ni un certificado. |
| rol_destinatario VARCHAR(3) | TO/CC/BCC del conjunto preparado, solo tras confirmar politica contractual de roles/deduplicacion. |
| UNIQUE uq_email_evidencia_outbox_destinatario(id_email_outbox, destinatario_key) | Unicidad local por padre y destinatario preparado; no depende de longitud de email ni de una comparacion case-insensitive de la tabla. |

La politica de normalizacion y si el rol participa en la identidad quedan pendientes del contrato. No pasar todos los caracteres del correo a minusculas ni deduplicar entre roles silenciosamente. La version de identidad debe quedar fijada y validada durante replay; una reserva existente con contenido distinto es conflicto, no una nueva evidencia. Ante coincidencia de hash se compara tambien el contenido canonico; no se sobrescribe una reserva incompatible.

Compatibilidad propuesta: nuevos campos nullable para filas historicas, sin inventar hashes o roles en un backfill. Para el nuevo flujo Certimail, padre, clave y rol resuelto son obligatorios y se validan dentro de la operacion atomica. Una clave nullable en registros legados no protege las inserciones nuevas que la omitan: los CRUD genericos deben rechazar esa omision para Certimail o delegar a la operacion atomica; auditar todos los escritores y permisos antes de activar. Tras contrastar DA se decidira si pueden endurecerse nulabilidad/constraints o si se requiere otra estrategia compatible. No se declara garantizada la unicidad de cualquier escritor SQL externo.

No se genera ALTER TABLE ejecutable aun. Antes: comprobar version, engine, collation, indices, escritores, padres nulos, duplicados y ventanas de despliegue en DA. No usar prefijos parciales de email como clave unica. Validar la migracion y su compatibilidad con filas antiguas en una base desechable.

## 6. Preparacion atomica antes del transporte

Operacion de repositorio propuesta, con nombre/firma a confirmar tras contrato y rutas: PrepararEnvioCertificadoAtomicoAsync. Se ubicaria junto a la implementacion Email existente y expondria interfaz; encapsula la transaccion mediante DapperCrudEngine/QueryOptions, ampliando el patron existente cuando corresponda. No llama a ACS/Certimail ni a Service Bus.

1. El procesador valida el mensaje persistido, remitente, seleccion de proveedor/tipo/certificado y destinatarios antes de reservar. No prepara direcciones certificadas finales sin regla confirmada.
2. En una sola transaccion y base: reclamar el Outbox con estado/intento esperados, establecer ENVIANDO e intento siguiente, y comprobar la instantanea canonica de destinatarios.
3. Insertar o reconocer exactamente las evidencias iniciales por destinatario. Toda evidencia nueva apunta al mismo Outbox, MessageId y CorrelationId; se verifica contexto de empresa/alias. La lectura incluye filas inactivas para impedir duplicados al anular; estado no forma parte de la clave unica.
4. Registrar el estado local pertinente si forma parte del contrato actual y confirmar la transaccion completa. Cualquier conflicto, destinatario incompatible o insercion fallida revierte tambien la reclamacion. No reservar solo una parte de los destinatarios.
5. Solo el proceso ganador, con confirmacion de commit, obtiene permiso para invocar una vez el transporte. El perdedor no envia. El permiso vive en el flujo existente, no como lease paralelo persistido.

La operacion sustituira la reclamacion aislada para Certimail; no encadenar ActualizarEstadoOutboxCondicionalAsync y varios CRUD independientes y llamarlo atomico. Mantener intacto el recorrido ACS.

No mantener transacciones ni locks de base durante la llamada externa. Un commit cuyo resultado no se confirma impide llamar al proveedor hasta resolver el estado; no se asume rollback. Una caida despues del commit y antes de llamar puede dejar ENVIANDO sin envio real: se conserva la recuperacion cautelosa a ENVIO_INCIERTO. Es un costo conocido de evitar reenvios sin idempotencia remota confirmada.

## 7. Persistencia del resultado y recuperacion

Operacion atomica propuesta para resultado: guardar las evidencias por destinatario, el resultado Outbox y el estado pertinente en una transaccion, condicionada a ENVIANDO y al intento que obtuvo la reserva. Una respuesta tardia no debe sobrescribir el resultado de otra reclamacion o conciliacion.

| Situacion | Resultado local y accion |
|---|---|
| Falla validacion o rollback confirmado antes del proveedor | Sin aceptacion remota posible; aplicar politica existente de rechazo/reintento y nunca dejar evidencia parcial comprometida. |
| Commit de preparacion no confirmado | No enviar; recuperar primero la reserva y no asumir que la transaccion no ocurrio. |
| Aceptacion acreditada y commit de resultado confirmado | Outbox ENVIADO significa aceptacion del proveedor; evidencia inicial actualizada con los identificadores reales disponibles, sin afirmar entrega/apertura/sello. |
| Rechazo seguro acreditado | Clasificar segun contrato; actualizar localmente las filas afectadas sin inventar un identificador remoto. |
| Timeout, perdida de ACK, aceptacion parcial ambigua o aceptacion sin identificador requerido por contrato | ENVIO_INCIERTO y conciliacion; no reintentar envio automaticamente. |
| Proveedor acepta y falla commit local, o se pierde su confirmacion | Conservar/quarantinar incertidumbre cuando sea posible; una relectura y actualizacion condicional solo repara persistencia. No llamar de nuevo al proveedor para conseguir evidencias. |
| Caida del proceso en ENVIANDO | Recuperacion existente lo lleva a ENVIO_INCIERTO. No liberar la reserva para enviar otra vez por expiracion. |
| Perdida del intento esperado al guardar | Conflicto local; conservar resultado incierto y conciliacion. No forzar una actualizacion por PK que elimine la barrera de concurrencia. |

Un ID local de recuperacion no sustituye CertimailMessageId. El contrato debe aclarar si hay ID por mensaje o por destinatario y aceptacion parcial. Si no se conoce, no inventarlo. FechaEnvio/SentAt distinguen momento UTC local de aceptacion de fechas remotas; FechaEntrega/Apertura/Estampado, PDF/XML y hashes permanecen nulos cuando no existan. Los estados adicionales de evidencia se aprobaran antes de implementarlos; no introducir nuevos estados Outbox por conveniencia del diseno.

Un fallo total de base puede impedir guardar el diagnostico de incertidumbre; ENVIANDO comprometido y la recuperacion existente son la barrera conservadora, no una promesa de auditoria completa. Si la infraestructura de recuperacion pierde tambien los datos, se requiere intervencion operativa. No hay transaccion distribuida con el proveedor ni garantia exactly-once externa.

## 8. Migracion y comprobacion pendientes

1. Acceso de solo lectura y contraste DA completados con MySql.Data 9.5.0; evidencia viva de MySQL 5.1.37-community conservada. Revalidar el esquema objetivo inmediatamente antes de preparar/aplicar una migracion; no asumir MySQL 8 para DA.
2. Confirmar contexto de empresa de filas reales, escritores existentes, semantica de roles/normalizacion e identificadores del contrato Certimail.
3. Aprobar columnas/indice definitivos y rutas/interfaces; preparar preflight, migracion compatible, rollback y plan para filas historicas sin datos inventados. No eliminar reservas de envios aceptados/inciertos al revertir; mantener Certimail deshabilitado.
4. Implementar y probar con dos procesos reales: mismo Outbox/mismo destinatario, varios destinatarios, alias/empresa distintos, conflicto de contenido, filas inactivas, rollback a mitad del conjunto y perdida de commit antes/despues de aceptacion simulada.
5. Verificar que ningun fallo de evidencia produce una segunda llamada al proveedor. Comprobar replay canonico estable y limite de identificadores; no usar mocks como prueba de unicidad SQL.

Referencias normativas: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. LEG/DOC/ERR se aplicaran al delta implementado con su evidencia real. Esta revision no crea nuevos modelos, funciones de produccion, endpoints o migraciones; no cambia la clasificacion de satelites ni aprueba su publicacion. Certimail sigue bloqueado por contrato y por implementacion/validacion de las garantias de persistencia pendientes.
