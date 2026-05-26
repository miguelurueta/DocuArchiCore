## 1. Discovery and Baseline

- [x] 1.1 Confirmar alcance funcional SCRUM-220: regla radicado/inventario para `GD_PRODUCCION`.
- [x] 1.2 Confirmar que no se modifica comportamiento de reglas existentes (`Ownership`, `Workflow`, `Expediente`, `Signed*`, `SnapshotConsistency`).
- [x] 1.3 Confirmar contratos vigentes del endpoint delete y mapping AppResponses.

## 2. Design and Spec Refinement

- [x] 2.1 Alinear `design.md` con flujo de decision definitivo y controles de ambiguedad.
- [x] 2.2 Completar `specs/jira-scrum-220/spec.md` con escenarios testeables.
- [x] 2.3 Validar que los requisitos cumplan `openspec/context/OPSXJ_BACKEND_RULES.md`.

## 3. Application Changes

- [x] 3.1 Crear `DeleteRadicadoInventarioRule` con `Order=45` y `Code=DELETE_RADICADO_INVENTORY_BLOCKED`.
- [x] 3.2 Extender `IStorageDeleteRestrictionDataProvider` para master delete + inventario + radicado.
- [x] 3.3 Extender `IStorageDeleteLookupRepository` con consultas read-only requeridas.
- [x] 3.4 Registrar la nueva regla en DI (`Program.cs`) sin alterar orden relativo de reglas existentes.
- [x] 3.5 Ajustar mapping de codigo en `EliminarDocumentoUseCase` (`business`/409 para nuevo bloqueo).

## 4. Anti-Regression and Ambiguity Controls

- [x] 4.1 Verificar que `DeleteOwnershipRule` permanece intacta para `GD_PRODUCCION`.
- [x] 4.2 Verificar que la nueva regla hace `Allow()` cuando `IdTareaWorkflow > 0`.
- [x] 4.3 Verificar que la nueva regla no ejecuta operaciones `UPDATE/INSERT/DELETE`.
- [x] 4.4 Verificar validacion de `nombreGabinete` como identificador SQL seguro.

## 5. Tests

- [x] 5.1 Agregar pruebas unitarias de `DeleteRadicadoInventarioRule` (master/no master/radicado/vacio/workflow activo/sourceModule no aplica).
- [x] 5.2 Agregar pruebas de provider/repository para resolucion de inventario y radicado.
- [x] 5.3 Ejecutar `dotnet build` y `dotnet test` (o justificar skipped).
- [x] 5.4 Documentar evidencia de no regresion en reglas existentes.

## 6. Technical Documentation Update

- [x] 6.1 Actualizar `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`.
- [x] 6.2 Incluir objetivo funcional y alcance por modulo (aplica/no aplica).
- [x] 6.3 Documentar contrato de regla (`Order`, `Code`, campos requeridos, codigos de salida).
- [x] 6.4 Documentar secuencia de validacion end-to-end (pipeline -> rule -> provider -> repository -> decision).
- [x] 6.5 Incluir matriz de decisiones por escenarios (minimo 10 escenarios).
- [x] 6.6 Incluir matriz de coexistencia con reglas actuales y controles anti-ambiguedad.
- [x] 6.7 Incluir fuente de verdad de cada dato y fuentes prohibidas para esta regla.
- [x] 6.8 Incluir seccion de seguridad (regex gabinete, solo lecturas, sin side-effects).
- [x] 6.9 Incluir observabilidad minima (campos de log, decisiones allow/block/error).
- [x] 6.10 Incluir trazabilidad prueba <-> escenario <-> regla.
- [x] 6.11 Incluir nota explicita: validacion es fase read-only sin side-effects.

## 7. OpenSpec Validation and Closure

- [x] 7.1 Ejecutar `openspec validate scrum-220-implementacion-test-documentacion-alimin --strict`.
- [x] 7.2 Corregir hallazgos de validacion.
- [x] 7.3 Dejar sync/proposal/design/spec/tasks consistentes para implementacion.
