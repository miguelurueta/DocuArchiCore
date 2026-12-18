# jira-scrum-432 Specification

## Purpose
TBD - created by archiving change scrum-432-agente-redactor-respuesta-persistencia. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-432.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-432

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

### Requirement: Proyeccion atomica con referencias comunes
El repositorio MUST guardar contexto, asociaciones, referencias, eventos y checkpoint en una unica transaccion mediante IDapperCrudEngine y QueryOptions parametrizados. No se guardan texto, bytes, rutas, URLs ni JSON libre del consumidor.

#### Scenario: Sustitucion de version y extraccion
- **WHEN** un lote autorizado con revision vigente sustituye la version de un documento
- **THEN** reemplaza sus referencias actuales y audita las anteriores en el mismo commit

#### Scenario: Fallo posterior al reemplazo
- **WHEN** falla el avance de checkpoint o una escritura del lote
- **THEN** se revierten proyeccion, referencias y eventos y el cursor no avanza

### Requirement: Identidades y aislamiento
Las claves MUST reutilizar StorageProcessingCanonicalIdentity y conservar la identidad original para detectar colisiones. El contexto recibe identidad resuelta; no infiere RA/WF. Un documento compartido puede tener varias asociaciones sin unicidad global.

#### Scenario: Documento compartido entre solicitudes
- **WHEN** dos contextos del mismo ambito asocian el mismo documento
- **THEN** conservan stableSourceId comun y asociaciones independientes

#### Scenario: Ambito ajeno
- **WHEN** se consulta identidad de contexto desde otro ambito
- **THEN** no se obtienen contexto, fragmentos ni auditoria del primero

### Requirement: Idempotencia y revision
La escritura MUST deduplicar por ambito, evento upstream, contexto/asociacion y operacion. Repetir un payload identico es inocuo; cambiarlo con la misma clave produce conflicto. Revision de proyeccion no equivale a sourceVersion.

#### Scenario: Evento repetido compatible
- **WHEN** se repite el mismo lote confirmado
- **THEN** no duplica documentos, fragmentos, eventos ni avance de cursor

#### Scenario: Dos escritores con la misma revision
- **WHEN** dos lotes diferentes compiten por una revision vigente
- **THEN** solo uno confirma y el otro obtiene conflicto sin sobrescritura

### Requirement: Cobertura y vigencia
Los contadores MUST ser excluyentes y ready requiere referencias comunes con version y extraccion; pagina desconocida permanece nula. Inventario incompleto implica partial; empty exige inventario completo sin asociaciones. La ausencia en inventario parcial no desvincula documentos; en inventario completo deja auditoria y sin referencias activas.

#### Scenario: Referencias inconsistentes
- **WHEN** un fragmento declara otra extractionRef, duplica identidad u orden, o tiene pagina invalida
- **THEN** se rechaza antes de escribir

#### Scenario: Fuente desvinculada
- **WHEN** un inventario completo omite un documento previamente vinculado
- **THEN** conserva auditoria y marca su asociacion no vigente sin entregar referencias anteriores

### Requirement: Checkpoint monotono y errores internos
El checkpoint MUST estar separado por ambito/particion/proceso/tipo, con revision y cursor sin retroceso. La capa MUST preservar causa principal y fallo secundario de rollback y propagar cancelacion. No cambia el contrato HTTP de SCRUM-431.

#### Scenario: Cursor en retroceso
- **WHEN** un lote intenta reducir un cursor con revision correcta
- **THEN** revierte el lote completo y conserva el checkpoint anterior

#### Scenario: Error del motor y rollback secundario
- **WHEN** el motor falla y el rollback tambien falla
- **THEN** mantiene ambas causas privadas diferenciadas, sin mensaje crudo publicable

