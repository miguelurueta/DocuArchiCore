## 1. Discovery and Alignment

- [ ] 1.1 Confirmar alcance exacto SCRUM-218: fase DB transaccional (sin fase fisica).
- [ ] 1.2 Confirmar dependencias previas: restriction pipeline y snapshot ya validados.
- [ ] 1.3 Confirmar repos impactados y rutas de implementacion por capa.
- [ ] 1.4 Confirmar codigos de error funcional DB-phase y mapping esperado.

## 2. OpenSpec Refinement

- [ ] 2.1 Completar `design.md` con arquitectura transaccional, locks y frontera de fases.
- [ ] 2.2 Completar `specs/jira-scrum-218/spec.md` con requisitos verificables y escenarios.
- [ ] 2.3 Completar `tasks.md` con pasos ejecutables por componente.

## 3. Models and Contracts

- [ ] 3.1 Definir/ajustar contratos de transaction layer:
  - `IStorageDeleteTransactionCoordinator`
  - `StorageDeleteTransactionResult`
  - `StorageDeleteMutationReport`
- [ ] 3.2 Definir/ajustar contrato de write repository ejecutable:
  - `IStorageDeleteWriteRepository`
- [ ] 3.3 Confirmar que contratos preservan handoff a fase fisica (sin ejecutar FS).

## 4. Write Repository Execution

- [ ] 4.1 Implementar operaciones DB ejecutables requeridas por secuencia transaccional.
- [ ] 4.2 Aplicar lock strategy/queries lockeables en orden estable.
- [ ] 4.3 Validar `rowsAffected` por paso critico.
- [ ] 4.4 Usar `DapperCrudEngine + QueryOptions` en todas las operaciones.
- [ ] 4.5 Implementar manejo de errores controlados por paso.

## 5. Transaction Coordinator

- [ ] 5.1 Implementar apertura de transaccion y aislamiento aprobado (`Serializable` o equivalente).
- [ ] 5.2 Ejecutar secuencia de mutaciones con guardas de concurrencia.
- [ ] 5.3 Implementar commit y rollback deterministico.
- [ ] 5.4 Construir `StorageDeleteMutationReport` al commit exitoso.
- [ ] 5.5 Garantizar frontera: no delete fisico/no recalculo de snapshot.

## 6. Orchestrator and Integration

- [ ] 6.1 Integrar coordinator en `StorageDeleteOrchestrator`.
- [ ] 6.2 Mantener orden de fases: restriction -> DB transaction -> handoff.
- [ ] 6.3 Confirmar no ambiguedad con reglas existentes (no duplicar bloqueos funcionales).
- [ ] 6.4 Registrar componentes en `DocuArchi.Api/Program.cs`.

## 7. Tests

- [ ] 7.1 Crear/ajustar `StorageDeleteTransactionCoordinatorTests`.
- [ ] 7.2 Crear/ajustar `StorageDeleteWriteRepositoryTests`.
- [ ] 7.3 Crear/ajustar `StorageDeleteDbIntegrationTests`.
- [ ] 7.4 Cubrir casos de commit, rollback, lock conflict y concurrency conflict.
- [ ] 7.5 Validar que no se ejecuta fase fisica en SCRUM-218.

## 8. Technical Documentation

- [ ] 8.1 Actualizar `Docs/.../SCRUM-214-Arquitectura-Delete-StorageEngine.md`.
- [ ] 8.2 Actualizar `Docs/.../SCRUM-214-Implementacion-Detallada-Delete-StorageEngine.md`.
- [ ] 8.3 Actualizar `Docs/.../SCRUM-214-Pruebas-Delete-StorageEngine.md`.
- [ ] 8.4 Actualizar `Docs/.../SCRUM-214-Observabilidad-Delete-StorageEngine.md`.
- [ ] 8.5 Actualizar `Docs/.../SCRUM-214-Metadata.md`.
- [ ] 8.6 Documentar explicitamente no ambiguedad de fases (DB vs Physical).

## 9. Validation and Publish Readiness

- [ ] 9.1 Ejecutar `openspec validate scrum-218-implementacion-orchestador-eliminar-bd-d`.
- [ ] 9.2 Ejecutar `dotnet build` y `dotnet test` en scope impactado.
- [ ] 9.3 Consolidar evidencia de resultados (`passed/failed/skipped` + warnings relevantes).
- [ ] 9.4 Preparar evidencia para `opsxj:orchestrate:publish -- SCRUM-218 -NonInteractive`.
