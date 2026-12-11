# jira-scrum-505 Specification

## Purpose
Definir la gestion administrativa de perfiles y asignaciones RBAC de SCRUM-505: seis comandos autorizados R08/R09/R12/R13/R14/R15, revision de impacto y ampliaciones compatibles R02/R06. Preservar identidad y ambito acreditados, idempotencia durable, eventos atomicos y diagnostico sanitizado. Los detalles D-01 a D-08 y sus limites se conservan en el [diseno archivado](../../changes/archive/2026-12-11-scrum-505-rbac-02-gestionar-perfiles-y-asignacione/design.md).
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-505.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-505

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

### Requirement: RQ-01 Seis comandos autorizados
El sistema MUST implementar únicamente R08/R09/R12/R13/R14/R15 con contratos, capacidades e identidad acreditada definidos en D-01/D-02.

#### Scenario: Actor sin capacidad actual
- **WHEN** un token conserva permiso pero la fuente lo revocó
- **THEN** rechazar 403 antes de revelar recurso y sin cambios/eventos

### Requirement: RQ-02 Transiciones explícitas
El sistema MUST aplicar las transiciones, metadatos esperados y guardas D-04 en la unidad compartida con eventos atómicos.

#### Scenario: Creación segura
- **WHEN** se acepta R12 con código ausente
- **THEN** devolver 201 y crear perfil inactivo sin permisos/miembros implícitos

### Requirement: RQ-03 Impacto efectivo verificable
El sistema MUST ofrecer revisión en R02 según D-03 y validar HuellaImpactoEsperada para cuatro operaciones dentro de la transacción nueva.

#### Scenario: Estado cambia con igual cantidad
- **WHEN** se reemplaza una vía relevante después de revisar
- **THEN** 409 sin cambios/eventos propios aunque conteos y Activo sean iguales

### Requirement: RQ-04 Idempotencia y proyección histórica
El sistema MUST cumplir D-05 reutilizando almacenamiento durable sin nuevo DDL y preservando HTTP/envelope/correlación.

#### Scenario: Replay autorizado
- **WHEN** se repite idéntica intención ya confirmada
- **THEN** devolver resultado y HTTP originales con Reproducido true y RequestId actual sin mutación/evento nuevo

### Requirement: RQ-05 Consulta exacta usuario perfil
El sistema MUST ampliar R06 como D-06 sin relajar filtros de auditoría ni cambiar consultas sin PerfilCodigo.

#### Scenario: Vínculo fuera de primera página
- **WHEN** se consulta código exacto sin filtros excluyentes
- **THEN** COUNT y filas reflejan activo/inactivo o Total=0 si ausente, independiente de páginas previas

### Requirement: RQ-06 Compatibilidad y evidencia
El sistema MUST cumplir D-07 y openspec/context/OPSXJ_BACKEND_RULES.md con pruebas observables y documentación propia sin cambios React ni CI nuevo.

#### Scenario: Fallo de persistencia en Production
- **WHEN** el proveedor o auditoría falla
- **THEN** conservar causa interna, rollback/commit diagnosticados y respuesta HTTP sanitizada con correlación; no presentar fallo como lista vacía

### Requirement: RQ-07 R08 Asignar o reactivar usuario perfil
El sistema MUST persona/perfil activos, tercero y contenido delegable; expectativa e impacto coincidentes, usando D-02/D-04/D-05.

#### Scenario: Asignar o reactivar usuario perfil
- **WHEN** el vínculo inactivo se reactiva
- **THEN** conservar otros perfiles, limpiar revocación y confirmar asignación y evento una vez

### Requirement: RQ-08 R09 Revocar usuario perfil
El sistema MUST permitir persona/perfil inactivos y no-op ausente/inactivo con expectativa coincidente, usando D-02/D-04/D-05.

#### Scenario: Revocar usuario perfil
- **WHEN** el vínculo ya no existe
- **THEN** no crear fila y registrar un único resultado no-op para clave nueva

### Requirement: RQ-09 R12 Crear perfil vacío inactivo
El sistema MUST código canónico único, sin pertenencias/permisos implícitos, usando D-02/D-04/D-05.

#### Scenario: Crear perfil vacío inactivo
- **WHEN** se repite el código con otra intención
- **THEN** 409 sin nuevo perfil ni evento confirmado

### Requirement: RQ-10 R13 Editar metadatos perfil
El sistema MUST código/estado/relaciones inmutables y metadatos esperados exactos, usando D-02/D-04/D-05.

#### Scenario: Editar metadatos perfil
- **WHEN** cambió la descripción después de leerla
- **THEN** 409 sin sobrescribir al otro operador ni tratar conflicto como no-op

### Requirement: RQ-11 R14 Activar perfil con revisión
El sistema MUST validar contenido delegable completo, perfil protegido/propio y huella de impacto, usando D-02/D-04/D-05.

#### Scenario: Activar perfil con revisión
- **WHEN** otro perfil conserva un permiso para un miembro
- **THEN** contar solo personas cuyo conjunto efectivo cambia y preservar las vías alternativas

### Requirement: RQ-12 R15 Desactivar perfil conservando historia
El sistema MUST validar perfil protegido/propio, expectativas e impacto antes de desactivar, usando D-02/D-04/D-05.

#### Scenario: Desactivar perfil conservando historia
- **WHEN** se confirma desactivación
- **THEN** cambiar solo estado/auditoría del perfil y conservar todas las relaciones

### Requirement: RQ-13 Integración final verificable
El cierre MUST cumplir D-08 sobre el manifiesto de SHA mergeados; build/pruebas/API y evidencia vigente son obligatorios y no equivalen por sí solos a aceptación de despliegue productivo.

#### Scenario: PR individuales correctos sin validación del conjunto
- **WHEN** falta reconstrucción y comprobación del conjunto final
- **THEN** mantener pendiente el cierre y no declarar listo para despliegue

### Requirement: Precision controlada de validaciones de comandos
Los seis comandos MUST conservar HTTP 400 y RBAC_SOLICITUD_INVALIDA y explicar una clave de idempotencia ausente/invalida o un motivo ausente/largo/no representable cuando la causa este acreditada. MUST mantener contexto, correlacion, privacidad, fallback y prioridad de commit incierto sin inferir causas desconocidas.

#### Scenario: Clave de idempotencia ausente
- **WHEN** un actor autorizado omite Idempotency-Key en un comando
- **THEN** devolver 400, RBAC_CLAVE_IDEMPOTENCIA_AUSENTE como codigo tecnico y una instruccion para enviar UUID valido, sin persistir ni publicar valores recibidos

#### Scenario: Motivo invalido
- **WHEN** el motivo falta, supera 250 caracteres o contiene caracteres no admitidos
- **THEN** devolver 400 con causa controlada y accion correctiva especificas, sin cambios/eventos ni valores privados en respuesta o logs
