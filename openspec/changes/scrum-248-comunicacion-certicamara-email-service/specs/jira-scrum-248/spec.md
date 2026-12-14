## ADDED Requirements

### Requirement: Activacion condicionada al contrato oficial
El sistema MUST mantener CERTIMAIL_INTEGRATION_BLOCKED hasta verificar fuente/version del contrato, transporte, autenticacion/TLS, sufijo certificado, limites, identificadores y semantica de resultados del servicio contratado.

#### Scenario: Contrato obligatorio ausente
- **WHEN** falta alguno de los datos obligatorios o solo existen ejemplos internos
- **THEN** no se invoca transporte ni se considera confirmado .rcs2.biz o conectividad por salud pasiva

### Requirement: Motor existente y validacion previa
El sistema MUST reutilizar CertimailEmailProvider, IEmailProvider.SendAsync(RaEmailOutbox, CancellationToken), EmailProviderResult, EmailProviderResolver y ProcesadorMensajeCorreo; conservar contrato de cola, remitente autorizado persistido y aislamiento por empresa/alias. MUST validar proveedor/tipo/certificado, To/Cc/Bcc, CRLF, JSON, normalizacion/deduplicacion, cuerpos y limites antes de enviar.

#### Scenario: Entrada invalida o adjuntos no soportados
- **WHEN** una entrada incumple las reglas confirmadas o tiene adjuntos Certimail no soportados
- **THEN** se rechaza de forma controlada sin invocar transporte y sin afectar adjuntos ACS

#### Scenario: Preparacion de destinatario certificado
- **WHEN** la entrada es valida y el contrato confirma la transformacion del destinatario
- **THEN** se aplica la regla confirmada y se conserva destinatario original y remitente autorizado

### Requirement: Transporte desacoplado y resultado incierto
El transporte MUST carecer de persistencia, HttpContext, claims y cola; usar timeout/cancelacion vinculados sin retries automaticos de envio. El motor MUST conservar ENVIO_INCIERTO ante resultado desconocido y mantener compatibilidad de estados, ACK/NACK, intentos y DLQ.

#### Scenario: Timeout o perdida de ACK durante envio
- **WHEN** no puede acreditarse rechazo seguro ni aceptacion definitiva
- **THEN** se evita reenvio automatico y se conserva la incertidumbre para conciliacion

#### Scenario: Rechazo acreditado
- **WHEN** el proveedor confirma rechazo segun contrato
- **THEN** el resultado se clasifica con esa semantica y diagnostico seguro sin inventar estado HTTP en transporte sin HTTP

### Requirement: Reserva y evidencia inicial concurrente
El sistema MUST preparar evidencia inicial por destinatario mediante repositorio con aislamiento por empresa/alias y garantia concurrente demostrada sobre el esquema real. MUST definir clave de operacion/destinatario, reserva y atomicidad local sin prometer transaccion distribuida con el proveedor.

#### Scenario: Dos procesos concurrentes
- **WHEN** dos procesos compiten por la misma operacion/destinatario
- **THEN** la reserva y restricciones contrastadas impiden duplicados locales y transporte concurrente indebido, con evidencia MySQL desechable de conflictos y rollback

#### Scenario: Falla una evidencia del conjunto durante preparacion
- **WHEN** se reclama el Outbox y falla la preparacion de uno de sus destinatarios dentro de la transaccion local
- **THEN** se revierte el conjunto completo junto con la reclamacion y no se invoca transporte sin commit confirmado

#### Scenario: Padre o contexto de empresa no verificables
- **WHEN** la evidencia no puede vincularse al Outbox y contexto persistido confiable del alias autorizado
- **THEN** el flujo certificado se bloquea antes del transporte, sin deducir empresa de remitente, CorrelationId o datos libres de cola

#### Scenario: Esquema objetivo sin verificar
- **WHEN** solo se inspecciono una instancia de pruebas y no se verifico el esquema del alias objetivo
- **THEN** esa evidencia no acredita migracion, unicidad concurrente ni habilitacion del transporte en el alias objetivo

#### Scenario: Persistencia falla despues de aceptacion
- **WHEN** el proveedor acepta y falla la escritura local
- **THEN** se aplica recuperacion documentada sin reenviar para reparar evidencia ni inventar un CertimailMessageId

### Requirement: Evidencia honesta y compatibilidad
El sistema MUST distinguir preparacion, aceptacion, entrega y evidencia juridica; conservar contratos API/cola, ACS/adjuntos, DI modular con un CERTIMAIL, salud pasiva y observabilidad sanitizada.

#### Scenario: Solo preparacion o aceptacion disponibles
- **WHEN** solo se conocen datos iniciales o aceptacion remota
- **THEN** PENDIENTE/ENVIADO no acreditan entrega, apertura o sello legal y los PDF/XML, hashes, fechas e identificadores desconocidos no se fabrican

#### Scenario: Revision de implementacion
- **WHEN** se evalua el cierre de SCRUM-248
- **THEN** se presentan build/pruebas focales, concurrencia MySQL, regresiones, LEG, revision arquitectonica y validacion documental local vigente, diferenciando pruebas externas bloqueadas u omitidas

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-248.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-248

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legibilidad de metodos afectados
Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.

#### Scenario: Validacion previa a publicacion
- **WHEN** se revisa la implementacion para publicar
- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto

### Requirement: Validacion documental local al cierre
El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.

#### Scenario: Documentacion incompleta antes de publicar
- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente
- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural
