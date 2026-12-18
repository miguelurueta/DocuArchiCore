# jira-scrum-431 Specification

## Purpose
TBD - created by archiving change scrum-431-agente-redactor-respuesta-contratos. Update Purpose after archive.
## Requirements
### Requirement: Base HTTP de consulta autorizada de solicitud
El sistema MUST exponer un único POST api/GestionCorrespondencia/solicitudes/contexto-documental con ApiController, Authorize, AppResponses y DI modular. Las identidades y alias deben proceder del servidor, nunca del cuerpo.

#### Scenario: Radicación o Workflow sin clave de respuesta
- **WHEN** el consumidor envía referencias válidas de RADICACION o WORKFLOW y omite idRespuestaRadicado o lo informa null
- **THEN** se conserva el recorrido del resolutor existente, se consulta el listado legacy con campos acreditados y se autoriza cada documento antes de publicar datos o conteos

#### Scenario: Fuente adicional de Gestión de respuestas
- **WHEN** el origen es GESTION_RESPUESTA con radicado o se informa una clave exacta de respuesta
- **THEN** se resuelve ra_respuesta_radicado sin exigir una fila de estados de Radicación y se validan permiso, identidad habilitada, empresa, área, responsable, referencias redundantes y Workflow persistido

### Requirement: Preparación faltante y cobertura verificable
La base contractual MUST devolver partial cuando falte integrar contexto preparado, sin abrir originales, ejecutar OCR, disparar jobs ni fabricar texto, versiones, resúmenes o fragmentos. Solo podrá devolver empty con inventario autorizado completo sin documentos elegibles.

#### Scenario: Metadata documental sin lector preparado integrado
- **WHEN** existen documentos autorizados pero esta fase no integra el lector preparado
- **THEN** se conservan identidades opacas del núcleo, fragments vacíos y versiones/resumen null, con motivo PREPARED_CONTEXT_NOT_INTEGRATED; no se emite ready

#### Scenario: Presupuesto o revocación
- **WHEN** se supera el inventario de 200 candidatos, el límite público de documentos o se revoca acceso antes de entregar
- **THEN** se declara cobertura incompleta/truncamiento real o se rechaza la entrega; no se publican conteos legacy de documentos no autorizados ni se declara empty por un conjunto incompleto

### Requirement: Errores HTTP y evidencia separada
La nueva API MUST aplicar ERR-01..08 con estados HTTP efectivos, código y mensaje funcional controlados, diagnóstico disponible sanitizado y correlación común a logs, header y sobre. Las pruebas HTTP con persistencia doblada y el E2E con login/base reales deberán conservarse y reportarse por separado.

#### Scenario: JSON inválido o fallo de dependencia
- **WHEN** falla el binding, la autorización o una lectura de dependencia
- **THEN** se entrega el sobre seguro del catálogo sin exponer mensajes de parser/proveedor, SQL, rutas, secretos ni contenido documental; causa desconocida no se inventa

#### Scenario: Configuración común ausente en E2E
- **WHEN** la API real no tiene BaseScopes para el alias documental acreditado
- **THEN** se registra el error real y el E2E positivo permanece bloqueado; no se elige arbitrariamente un ámbito de pruebas ni se declara PASS

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-431.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-431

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

