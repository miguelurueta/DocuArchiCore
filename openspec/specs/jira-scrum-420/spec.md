# jira-scrum-420 Specification

## Purpose
TBD - created by archiving change scrum-420-terminar-tarea-correcion-limite. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Recuperacion completa de conectores de Ruta

La ejecucion MUST recuperar todos los conectores configurados para la ruta y actividad origen efectivas sin establecer `QueryOptions.Limit`.

#### Scenario: Ruta tiene mas de dos conectores

- **WHEN** la ruta y actividad origen autorizadas tienen cuatro conectores diferentes
- **THEN** los cuatro llegan al resolvedor y el primero, uno intermedio o el ultimo pueden ser seleccionados por su id

#### Scenario: Filtros de Ruta permanecen acotados

- **WHEN** se construye la consulta de Ruta
- **THEN** conserva `id_Ruta`, `Listado_Actividades_Workflow_Id_Actividad`, columnas, alias y parametrizacion existentes

### Requirement: RQ-02 Recuperacion completa de conectores de Flujo

La ejecucion MUST recuperar todos los conectores configurados para workflow, actividad de flujo origen y usuario fuente efectivos sin establecer `QueryOptions.Limit`.

#### Scenario: Flujo tiene mas de dos conectores

- **WHEN** el flujo y actividad origen autorizados tienen cuatro conectores diferentes aplicables al usuario fuente
- **THEN** los cuatro llegan al resolvedor y el conector posterior al segundo puede seleccionarse

#### Scenario: Restriccion de usuario permanece parametrizada

- **WHEN** se construye la consulta de Flujo
- **THEN** conserva los filtros de workflow/actividad y usa `@WorkflowUserId` mediante `RawParameters`, sin concatenar el valor

### Requirement: RQ-03 Revalidacion autoritativa y determinista

El backend MUST continuar resolviendo el contexto desde la tarea y MUST validar `(ConnectorSource, IdConector)` contra el conjunto completo recuperado. La deduplicacion y el orden actuales MUST permanecer.

#### Scenario: Se selecciona el cuarto conector

- **WHEN** el POST recibe el id del cuarto conector autorizado de una tarea activa
- **THEN** la preparacion lo encuentra y continua por el recorrido existente sin cambiar contrato, autorizacion, idempotencia, concurrencia ni transaccion

#### Scenario: Conector ajeno permanece rechazado

- **WHEN** el id no pertenece a la fuente y contexto efectivos
- **THEN** la ejecucion lo rechaza mediante las reglas existentes

### Requirement: RQ-04 Limites de unicidad preservados

Los `Limit = 2` usados para detectar que una consulta que debe devolver exactamente una fila es ambigua MUST permanecer intactos.

#### Scenario: Revision focal del diff

- **WHEN** se revisan los cambios en `Workflow/Terminar`
- **THEN** solo desaparecen los dos limites de coleccion de `TransitionConnectorRepository`

### Requirement: RQ-05 Compatibilidad publica y trazabilidad

El cambio MUST conservar los contratos HTTP/DTO/modelos y mantener trazabilidad con SCRUM-420 y `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Cambio de bajo riesgo

- **WHEN** se publica la correccion
- **THEN** no existen diffs funcionales en API, DTOs, Models, frontend ni esquema de datos, y la documentacion explica el alcance y la deuda excluida

