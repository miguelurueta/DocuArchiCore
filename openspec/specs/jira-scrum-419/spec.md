# jira-scrum-419 Specification

## Purpose
TBD - created by archiving change scrum-419-terminar-tarea-corregir-contrato-token. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Trazabilidad y arquitectura

El cambio MUST identificar SCRUM-419, respetar `OPSXJ_BACKEND_RULES.md` y limitarse a unificar el contrato de concurrencia sin rediseñar la terminación.

#### Scenario: Revisión del cambio
- **WHEN** se revisan proposal, design, spec, tasks y PRs
- **THEN** se identifican decisiones, repositorios, archivos, pruebas y dependencias de SCRUM-419

### Requirement: RQ-02 Contrato numérico del preview

`WorkflowTransitionPreviewDto.TokenVersion` MUST ser `long` y `GET /api/workflow/tareas/{idTarea}/transiciones` MUST serializar `tokenVersion` como número JSON.

#### Scenario: Preview exitoso
- **WHEN** la tarea seleccionada y activa tiene `StateId = 92731`
- **THEN** el response contiene `"tokenVersion": 92731` y no una cadena o hash

### Requirement: RQ-03 Semántica exacta y fallo cerrado

El preview MUST publicar exactamente el `StateId` del estado activo seleccionado y MUST rechazar contexto incompleto cuando el valor sea menor o igual a cero.

#### Scenario: Estado válido
- **WHEN** dos lecturas observan el mismo `StateId`
- **THEN** ambas retornan el mismo `tokenVersion`

#### Scenario: Estado inválido
- **WHEN** `StateId <= 0`
- **THEN** no se devuelve un preview exitoso ni `tokenVersion = 0`

### Requirement: RQ-04 Retiro del hash incompatible

El preview MUST dejar de calcular SHA-256 para `tokenVersion`; no MUST existir conversión hash→long, truncamiento, Base64, `GetHashCode` ni contrato dual.

#### Scenario: Inspección estática
- **WHEN** se revisa el flujo del preview
- **THEN** no existe `CreateOpaqueToken` ni criptografía usada para construir `tokenVersion`

### Requirement: RQ-05 Continuidad preview a ejecución

El valor retornado por el preview MUST poder copiarse sin transformación a `CompleteWorkflowTaskRequestDto.TokenVersion`, y preparación y bloqueo MUST compararlo contra el mismo `StateId`.

#### Scenario: Versión vigente
- **WHEN** el POST recibe el `tokenVersion` del preview y el estado activo no cambió
- **THEN** supera la validación de versión y continúa con autorización y conector

#### Scenario: Versión obsoleta o tarea cerrada
- **WHEN** el estado cambió o dejó de estar activo después del preview
- **THEN** la terminación se rechaza de forma tipada y sin escrituras parciales

### Requirement: RQ-06 Seguridad y reglas preservadas

Coincidir en `tokenVersion` MUST NOT sustituir autenticación, pertenencia, selección activa, conector autorizado, idempotencia o revalidación transaccional.

#### Scenario: Token correcto sin autorización
- **WHEN** el token coincide pero el usuario no es propietario o el conector es ajeno
- **THEN** la operación se rechaza

### Requirement: RQ-07 Política de Radicación alineada

Los contratos de `WorkflowManagedDestination` y Radicación MUST mantener `TokenVersion` como `long` positivo y usar el `StateId` resuelto por Workflow, sin fabricar otra versión.

#### Scenario: Política gestionada preparada
- **WHEN** la política retorna modo `WorkflowManagedDestination`
- **THEN** el token es positivo, numérico y coincide con el estado activo resuelto

### Requirement: RQ-08 Mecanismos independientes

La documentación y los contratos MUST distinguir `tokenVersion`, `managedDestinationPreviewToken` e `Idempotency-Key`.

#### Scenario: Revisión contractual
- **WHEN** se inspeccionan DTOs, ejemplos y documentación
- **THEN** cada mecanismo conserva su campo, tipo y finalidad sin reutilización cruzada

### Requirement: RQ-09 Compatibilidad y OpenAPI

Swagger/OpenAPI MUST describir `tokenVersion` como entero de 64 bits en preview, ejecución y política cuando aplique; el cambio MUST volver a auditar consumidores antes de publicación.

#### Scenario: Contrato oficial
- **WHEN** se genera el documento OpenAPI de Workflow
- **THEN** preview y POST exponen el mismo tipo numérico y no una unión string|number

### Requirement: RQ-10 Pruebas, documentación y evidencia

El cambio MUST incluir pruebas focales, E2E real controlada, build multi-repo y actualización de la documentación canónica de preview y terminación.

#### Scenario: Cierre incompleto
- **WHEN** falta evidencia de JSON numérico, continuidad, rechazo obsoleto, bloqueo, E2E o documentación
- **THEN** SCRUM-419 no puede publicarse ni archivarse

### Requirement: RQ-11 Responsable interno compatible con persistencia legacy

La terminación con destino `USUARIORESPONSABLE` MUST obtener el identificador interno desde `Destinatario_Externo_id_Dest_Ext`, conforme al contrato físico usado por el escritor moderno y el legacy. MUST NOT probar alternativamente `Remit_Dest_Interno_id_Remit_Dest_Int` ni escoger una columna por coincidencia de identificadores.

#### Scenario: Responsable interno resoluble
- **WHEN** el radicado almacena el responsable interno `223` en `Destinatario_Externo_id_Dest_Ext`
- **AND** `remit_dest_interno(223)` relaciona un único usuario Workflow activo
- **THEN** Ruta y Flujo preparan ese usuario como destino responsable

#### Scenario: Colisión con identificador externo
- **WHEN** `Remit_Dest_Interno_id_Remit_Dest_Int` coincide numéricamente con otra fila de `remit_dest_interno`
- **THEN** esa coincidencia no cambia el responsable ni permite enrutar la tarea hacia ese otro usuario

#### Scenario: Relación interna ausente
- **WHEN** el valor autoritativo no tiene una relación interna única y activa
- **THEN** se retorna `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` antes de idempotencia o escritura

