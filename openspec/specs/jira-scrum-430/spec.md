# jira-scrum-430 Specification

## Purpose
Normalizar el contrato AgentContext y adaptar el histórico existente de manera compatible, con identidad y versiones comprobables, autorización vigente y diagnóstico seguro sin habilitar el agente redactor.
## Requirements
### Requirement: RQ-01 Compatibilidad histórica

The system MUST conservar la ruta histórica y su request, los nombres JSON y campos antiguos, el significado de message, los códigos y la resolución HTTP observada. El bloque común SHALL ser aditivo y versionado, sin renombrar Fuentes ni DatosFaltantes.

#### Scenario: Cliente anterior
- **WHEN** un consumidor anterior consulta el histórico con el adaptador deshabilitado
- **THEN** recibe el contrato previo sin propiedad común ni cambios de nombres, message, Code o HTTP status

#### Scenario: Cliente común
- **WHEN** se habilita el adaptador con configuración válida
- **THEN** recibe AgentContext adicional y los campos antiguos mantienen su semántica

### Requirement: RQ-02 Envelope y referencias comunes

The system MUST entregar schemaVersion, requestId, contextRequestId, contextStatus, warnings, missingData, limits y sources en el envelope común. Las colecciones MUST ser arrays vacíos cuando no hay elementos y las referencias históricas MUST declarar confianza y uso.

#### Scenario: Colecciones vacías
- **WHEN** no hay fuentes ni advertencias o falla una consulta
- **THEN** las colecciones del contrato común son arrays, nunca null, y existe una versión explícita

#### Scenario: Correlación repetida
- **WHEN** dos consultas comparten X-Request-Id
- **THEN** conservan esa correlación pero tienen identidades de evidencia diferentes generadas por servidor

### Requirement: RQ-03 Estados y cobertura honesta

The system MUST usar solo ready, partial, empty, stale o failed en el contrato común. MUST distinguir ausencia autorizada completa de truncamiento, espera, exclusión o error; SHALL indicar límites aplicados sin iniciar preparación documental.

#### Scenario: Listado completo vacío
- **WHEN** una lectura autorizada completa confirma ausencia de evidencia
- **THEN** el estado común es empty y no afirma trabajo pendiente

#### Scenario: Truncado o pendiente
- **WHEN** la cobertura está limitada, omitida, excluida o en preparación
- **THEN** el estado común es partial y limits.truncated refleja cualquier truncamiento

#### Scenario: Error o versión antigua
- **WHEN** una consulta falla o la evidencia está desactualizada
- **THEN** el estado diferencia failed de stale sin presentar evidencia no comprobada como ready

### Requirement: RQ-04 Identidad y procedencia comprobables

The system MUST conservar identidad documental entre proveedores y solicitudes del mismo ámbito. SHALL publicar referencias opacas con versión y fragmento de procedencia comprobada, sin inventar IDs locales o versiones/extracciones desconocidas.

#### Scenario: Mismo documento
- **WHEN** dos proveedores referencian el mismo documento del mismo ámbito y gabinete
- **THEN** su stableSourceId es el mismo aunque cambie solicitud, usuario o extracción

#### Scenario: Ámbitos diferentes
- **WHEN** dos bases o gabinetes tienen el mismo identificador documental
- **THEN** las referencias no colisionan ni exponen el ámbito interno

#### Scenario: Legacy sin procedencia
- **WHEN** el texto legacy no tiene versión o ID de fragmento comprobable
- **THEN** no se anuncia una cita resoluble y se declara cobertura parcial, manteniendo los campos anteriores

### Requirement: RQ-05 Resolución exacta y evidencia mínima

The system MUST registrar referencias/hashes por consulta y resolver solo la versión consultada y autorizada. MUST NOT copiar texto por defecto ni sustituir silenciosamente una versión por otra. Evidencia expirada, faltante o no verificable SHALL producir source_not_found; truncamiento SHALL producir truncated_context.

#### Scenario: Reindexación
- **WHEN** la fuente se reindexa después de consultarse
- **THEN** se recupera la versión exacta anterior si aún existe y está autorizada, o source_not_found; nunca el texto nuevo como sustituto

#### Scenario: Fuente eliminada o evidencia expirada
- **WHEN** el documento fue eliminado o expiró el registro de consulta
- **THEN** la resolución no devuelve texto y produce source_not_found

#### Scenario: Fragmento válido dentro de contexto truncado
- **WHEN** se resuelve una cita de una consulta truncada
- **THEN** conserva el hallazgo truncated_context

#### Scenario: Persistencia indisponible
- **WHEN** no puede registrarse evidencia con el adaptador habilitado
- **THEN** retorna un fallo controlado y no anuncia citas válidas

### Requirement: RQ-06 Aislamiento y autorización vigente

The system MUST resolver el ámbito desde identidad autenticada del servidor, impedir consultas de otro ámbito y revisar autorización vigente antes de citas, texto y conteos. La retención SHALL NOT conceder acceso después de revocación.

#### Scenario: Ámbito denegado
- **WHEN** un usuario presenta IDs válidos de otro ámbito o un alias en el body
- **THEN** no obtiene contenido ni conteos de ese ámbito

#### Scenario: Permiso revocado
- **WHEN** la consulta original estaba permitida pero se revoca lectura antes de resolverla
- **THEN** la evidencia retenida no permite recuperar el fragmento

#### Scenario: Aliases equivalentes
- **WHEN** dos aliases autorizados apuntan a la misma base y ámbito estable
- **THEN** la identidad documental conserva su valor sin tratar alias enviado por cliente como autorización

### Requirement: RQ-07 Diagnóstico seguro y compatible

The system MUST cumplir ERR-01..ERR-08 en el histórico adaptado: separar código público, mensaje funcional y causa técnica disponible; preservar causa entre capas; sanitizar antes de truncar; correlacionar logs y respuesta; mantener diagnóstico seguro en Production y compatibilidad HTTP existente.

#### Scenario: Causa conocida y resultado fallido
- **WHEN** el repositorio falla con causa conocida o retorna Success=false sin excepción
- **THEN** HTTP conserva Code/message/status anteriores y contiene diagnóstico seguro de la causa disponible con la misma correlación de logs

#### Scenario: Causa desconocida
- **WHEN** no existe causa técnica fiable
- **THEN** la respuesta indica ausencia de diagnóstico disponible sin inventar una causa

#### Scenario: Datos sensibles en Production
- **WHEN** la cadena de error incluye SQL, rutas, secretos, datos personales o un payload largo
- **THEN** respuesta y logs no los exponen y la sanitización ocurre antes del truncado

#### Scenario: Fallo secundario
- **WHEN** existe un fallo de compensación adicional al principal
- **THEN** la causa principal sigue identificable y el fallo secundario no la sustituye; si no hay compensación, su no aplicabilidad queda demostrada

### Requirement: RQ-08 Entrega incremental comprobada

The implementation MUST entregar contratos y fixtures reutilizables sin declarar implementados los proveedores futuros ni el agente. SHALL conservar datos previos, rollback compatible, documentación por SCRUM y evidencia real de HTTP/DB del histórico antes de habilitar el adaptador.

#### Scenario: Flag deshabilitado
- **WHEN** se despliega el paquete sin habilitar el adaptador
- **THEN** los consumidores antiguos conservan su comportamiento y no se activa OCR ni generación

#### Scenario: Aceptación de implementación
- **WHEN** se solicita publicar o habilitar el adaptador
- **THEN** existen pruebas HTTP Production, DB y E2E real con fixtures sintéticos autorizados y evidencia por ERR; un build o regex no basta

#### Scenario: Reversión
- **WHEN** se deshabilita el adaptador o revierten binarios
- **THEN** se preservan tablas y evidencia ya pobladas sin borrado automático

