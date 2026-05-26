## 1. Discovery and Baseline

- [ ] 1.1 Confirmar alcance SCRUM-221: ownership WORKFLOW por gabinete.
- [ ] 1.2 Confirmar reglas actuales que no deben cambiar (`DeleteOwnershipRule` GD_PRODUCCION, `DeleteWorkflowStateRule`, controller/usecase mapping).
- [ ] 1.3 Confirmar tablas y campos fuente para ownership (`permisos_usuarios_gabinetes`, `<gabinete>.USER`).

## 2. Spec and Design Refinement

- [ ] 2.1 Alinear `design.md` con decision flow definitivo por modulo.
- [ ] 2.2 Completar `specs/jira-scrum-221/spec.md` con escenarios positivos/negativos y no-regresion.
- [ ] 2.3 Validar consistencia con `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [ ] 2.4 Definir y documentar criterio de prioridad de reglas segun logica existente del pipeline (`Order` ascendente).
- [ ] 2.5 Clasificar reglas actuales en: globales (runtime/snapshot/base) vs modulo-especificas (ownership por sourceModule), y dejar matriz de precedencia.

## 3. Application Changes

- [ ] 3.1 Actualizar `DeleteSourceModuleCatalog` para incluir `WORKFLOW`.
- [ ] 3.2 Extender `DeleteOwnershipRule` con rama WORKFLOW sin alterar semantica GD_PRODUCCION.
- [ ] 3.3 Extender `IStorageDeleteRestrictionDataProvider` con metodos de master delete y owner por gabinete.
- [ ] 3.4 Extender `IStorageDeleteLookupRepository` con consultas read-only requeridas.
- [ ] 3.5 Verificar controller/use case para mantener contratos HTTP/AppResponses sin ruptura.

## 4. Security and Compatibility Controls

- [ ] 4.1 Validar `nombreGabinete` como identificador SQL seguro antes de table name dinamico.
- [ ] 4.2 Asegurar uso de `DapperCrudEngine + QueryOptions`.
- [ ] 4.3 Garantizar que ownership WORKFLOW no use `logdocuarchi` como source-of-truth.
- [ ] 4.4 Verificar coexistencia sin ambiguedad con `DeleteWorkflowStateRule`.
- [ ] 4.5 Verificar que la nueva logica no genere doble causal de bloqueo con reglas existentes (una misma causa en dos reglas distintas).
- [ ] 4.6 Confirmar y respetar prioridad de ejecucion: primero validaciones globales ya existentes del pipeline y luego validaciones modulo-especificas segun `Order` vigente.
- [ ] 4.7 Si se requiere ajustar `Order`, justificar tecnicamente el cambio y demostrar no-regresion en GD_PRODUCCION y reglas globales.

## 5. Tests

- [ ] 5.1 Extender `DeleteOwnershipRuleTests` con casos WORKFLOW (master/owner match/owner mismatch/owner missing/login missing).
- [ ] 5.2 Agregar pruebas de provider/repository para resolucion de master delete y owner por gabinete.
- [ ] 5.3 Ejecutar `dotnet build` y `dotnet test` (o documentar skipped con causa).
- [ ] 5.4 Validar no-regresion de GD_PRODUCCION.
- [ ] 5.5 Agregar prueba de orden de ejecucion para validar prioridad efectiva (globales vs modulo) conforme a `Order` actual del pipeline.
- [ ] 5.6 Agregar prueba de anti-ambiguedad para confirmar que un escenario no dispara bloqueos contradictorios entre reglas coexistentes.

## 6. Technical Documentation Update

- [ ] 6.1 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`.
- [ ] 6.2 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`.
- [ ] 6.3 Documentar flujo WORKFLOW, fuentes de verdad, matriz de escenarios y coexistencia de reglas.
- [ ] 6.4 Registrar evidencia de pruebas ejecutadas para escenarios SCRUM-221.
- [ ] 6.5 Documentar indice/orden de ejecucion vigente y la prioridad entre reglas globales y modulo-especificas.
- [ ] 6.6 Documentar criterios anti-ambiguedad y decision final de precedencia aplicada en SCRUM-221.
- [ ] 6.7 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Implementacion-Validacion-Ownership-Workflow-Delete-StorageEngine.md`.
- [ ] 6.8 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Pruebas-Validacion-Ownership-Workflow-Delete-StorageEngine.md`.
- [ ] 6.9 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Observabilidad-Validacion-Ownership-Workflow-Delete-StorageEngine.md`.
- [ ] 6.10 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Metadata.md`.
- [ ] 6.11 Verificar que el paquete SCRUM-221 siga convención de nombres de StorageEngine (prefijo SCRUM + tema + sufijo StorageEngine).

## 7. Validation and Closure

- [ ] 7.1 Ejecutar `openspec validate scrum-221-implementa-validacion-usuario-propietari --strict`.
- [ ] 7.2 Corregir hallazgos hasta validacion OK.
- [ ] 7.3 Dejar artifacts (`proposal/design/spec/tasks/sync`) consistentes para implementacion.
