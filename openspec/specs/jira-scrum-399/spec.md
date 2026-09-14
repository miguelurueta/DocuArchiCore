# jira-scrum-399 Specification

## Purpose
TBD - created by archiving change scrum-399-implementacion-transversal-apis. Update Purpose after archive.
## Requirements
### Requirement: Trazabilidad transversal al código implementado
La documentación de SCRUM-399 MUST describir únicamente componentes y comportamientos comprobados en el código publicado por SCRUM-398.

#### Scenario: Revisión del flujo técnico
- **WHEN** un revisor abre el flujo técnico de SCRUM-399
- **THEN** encuentra Controller, Service, Repository, DTO, parámetros, retornos, filtros, decisiones, seguridad y errores con trazabilidad a archivos reales
- **AND** los elementos no verificables están identificados explícitamente

### Requirement: Validación automática del diagrama
El cambio MUST reutilizar la prueba documental existente para validar el inventario requerido, la sintaxis Mermaid y las referencias estructurales contra assemblies compilados.

#### Scenario: Referencia válida
- **WHEN** se ejecuta `InstrumentosArchivisticosDocumentationContractTests`
- **THEN** cada clase, interfaz, método y firma declarada existe y pertenece al tipo indicado

#### Scenario: Referencia inconsistente
- **WHEN** falta un diagrama requerido o una firma no coincide
- **THEN** la prueba falla indicando el archivo y símbolo involucrado

### Requirement: Reutilización condicionada de E2E
SCRUM-399 MUST reutilizar la evidencia E2E real aprobada en SCRUM-398 mientras no exista un cambio funcional en API, Service, Repository, DTO, DI, configuración o persistencia.

#### Scenario: Sin cambio funcional
- **WHEN** los checkouts coinciden con los commits funcionales validados de SCRUM-398
- **THEN** se enlaza la evidencia existente y se registra que la E2E no fue reejecutada

#### Scenario: Cambio funcional detectado
- **WHEN** el diff altera cualquiera de las capas o configuraciones cubiertas por la E2E
- **THEN** la E2E real debe reejecutarse y generar evidencia nueva antes de publicar

### Requirement: Restricciones backend
La revisión MUST respetar `openspec/context/OPSXJ_BACKEND_RULES.md` y no debe modificar lógica de aplicación dentro de este cambio documental.

#### Scenario: Publicación
- **WHEN** SCRUM-399 se publica
- **THEN** solo DocuArchiCore contiene cambios y los repositorios satélite permanecen como trazabilidad sin PR funcional

