# jira-scrum-498 Specification

## Purpose
TBD - created by archiving change scrum-498-corregir-rechazo-de-anexos-de-respuesta. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Estado inicial elegible
ValidateParent MUST aceptar estado de respuesta 0 con padre existente e ID positivo, sin exigir formalización, respuesta contestada o radicado saliente.

#### Scenario: Carga en preparación
- **WHEN** el padre está en estado 0 con aprobación null, 0 o positiva
- **THEN** el flujo crea una relación única, confirma y mantiene estado 0

### Requirement: RQ-02 Rechazos independientes
El sistema MUST conservar padre obligatorio, ID válido, estado negativo y aprobación negativa como controles independientes, y MUST preservar la compatibilidad actual de estado null y positivo.

#### Scenario: Matriz de compatibilidad
- **WHEN** se evalúan por separado estados null/0/positivos/negativos y aprobaciones null/0/positivas/negativas
- **THEN** solo se amplía la aceptación de estado 0; cada rechazo independiente conserva su código

### Requirement: RQ-03 Atomicidad
El almacenamiento MUST conservar bloqueo del padre, conexión y transacción compartidas, duplicados, FK, compensación y rollback.

#### Scenario: Inserción y confirmación
- **WHEN** un padre inicial válido recibe un anexo
- **THEN** se observa una inserción de relación antes del único commit y ausencia de rollback; los fallos conservan rollback sin artefactos parciales

### Requirement: RQ-04 Detalle de rechazo preciso
El detalle controlado MUST describir la restricción efectiva y MUST NOT identificar automáticamente estado 0 o null como inactividad o anulación.

#### Scenario: Aprobación restrictiva en preparación
- **WHEN** un padre en estado 0 tiene aprobación negativa
- **THEN** se conserva INACTIVE y el detalle identifica aprobación restrictiva, sin atribuir inactividad al estado inicial

### Requirement: RQ-05 Contrato y HTTP compatibles
El cambio MUST conservar endpoint, DTOs, catálogo, códigos y resolución HTTP vigentes. H-01 MUST caracterizarse y documentarse sin reparación implícita.

#### Scenario: Respuesta serializada Production
- **WHEN** se produce un rechazo de anexo en el controlador actual
- **THEN** se captura el status efectivo, cuerpo y requestId; no se sustituye el status por el declarado en otro catálogo

### Requirement: RQ-06 Diagnóstico seguro
El cambio MUST aplicar ERR-01..08 según el contrato alternativo existente, con causa preservada, diagnóstico sanitizado, correlación y pruebas Production de compatibilidad.

#### Scenario: Causa conocida y desconocida
- **WHEN** falla validación o una dependencia, incluido resultado fallido sin excepción
- **THEN** el contrato observado conserva código y mensaje funcional, evita contenido sensible y distingue la causa principal de compensación

#### Scenario: Fallo de persistencia y rollback del anexo
- **WHEN** falla la inserción de la relación después de validar el padre y el motor devuelve un resultado fallido
- **THEN** la causa disponible llega a Services por el diagnóstico interno, la API publica datos técnicos controlados y los logs correlacionan el código público sin datos del proveedor ni del archivo
- **AND** la respuesta separa los fallos de rollback y compensación del error primario y conserva los códigos públicos y la resolución HTTP

### Requirement: RQ-07 Cinco E2E reales
E2E-01..05 MUST recorrer init/chunks/status/complete y POST real en Production con autenticación, MySQL y disco aislados; MUST comprobar persistencia y cleanup propios.

#### Scenario: Casos autorizados y controles
- **WHEN** se ejecutan estado 0/aprobación null, 0/0, positivo elegible, 0/negativa y padre inexistente en fixtures separados
- **THEN** tres casos persisten y dos rechazan sin restos transaccionales; se registran HTTP, snapshots y archivo físico, sin aceptar un skip como PASS

### Requirement: RQ-08 Protección y reutilización
El trabajo MUST reutilizar arneses y documentación existentes y MUST NOT modificar ni repetir la carga del incidente 758/1124/2600456700139 ni cambiar React o DI para evadir restricciones.

#### Scenario: Entorno de pruebas propio
- **WHEN** se prepara la validación
- **THEN** se acredita propiedad y aislamiento, se usa PDF sintético y solo se limpian recursos del fixture

### Requirement: RQ-09 Legibilidad y documentación
Los miembros modificados MUST cumplir LEG-01..08 y la documentación propia DOC-01..08 con inventario, cuatro diagramas, casos de uso y revisión ligada a hashes; aplicar openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Revisión antes de publicar
- **WHEN** la implementación está terminada
- **THEN** se valida código, XML, compatibilidad y documentos con evidencia actual; se mantienen antecedentes SCRUM-250/330 y no se agregan tareas CI

### Requirement: RQ-10 Trazabilidad y entrega
El cambio MUST conservar SCRUM-498 y su flowRunId; declarar Services y Core como implementación real, conservar contexto sin PRs vacíos y verificar entrega local antes de API y cierre.

#### Scenario: Publicación y entrega
- **WHEN** se preparan PRs y checkouts principales
- **THEN** la revisión y cinco E2E están aprobadas, el conjunto de commits es coherente y la entrega local es verified sin perder cambios del usuario

