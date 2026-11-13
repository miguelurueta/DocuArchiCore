## ADDED Requirements

### Requirement: Aceptación mediante E2E real de Consulta Previa
La adopción del resolvedor de SCRUM-491 MUST validarse con la API completa, autenticación real y datos de la base local autorizada. Las operaciones query/COUNT, detalle y autocomplete de campos MUST conservar sus contratos y producir resultados contrastados con SQL independiente. El registro MUST identificar entorno, comandos, commits, resultados y limitaciones, conservando datos ajenos y evidencia sanitizada visible para el usuario. Mocks y TestServer no sustituyen este requisito.

#### Scenario: Consumidor integrado y resultados contrastados
- **WHEN** se ejecuta el recorrido real de las operaciones adoptadas con escenarios del alcance
- **THEN** las respuestas HTTP coinciden con la identidad, tabla, filtros y totales acreditados mediante contraste independiente y se conserva evidencia revisable
- **AND** se demuestra la utilización de la capacidad de SCRUM-491 y la compatibilidad con el consumidor existente

#### Scenario: E2E no ejecutada o bloqueada
- **WHEN** falta ejecutar un escenario real necesario o no se dispone de evidencia de su resultado
- **THEN** el requisito permanece pendiente y no se declara aprobación ni cierre completo basándose únicamente en compilación, pruebas controladas o evidencia de SCRUM-491

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-492.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-492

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
