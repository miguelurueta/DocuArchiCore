## 1. Discovery and Alignment

- [x] 1.1 Confirmar alcance exacto SCRUM-218: fase DB transaccional (sin fase fisica).
- [x] 1.2 Confirmar dependencias previas: restriction pipeline y snapshot ya validados.
- [x] 1.3 Confirmar repos impactados y rutas de implementacion por capa.
- [x] 1.4 Confirmar codigos de error funcional DB-phase y mapping esperado.

## 2. OpenSpec Refinement

- [x] 2.1 Completar `design.md` con arquitectura transaccional, locks y frontera de fases.
- [x] 2.2 Completar `specs/jira-scrum-218/spec.md` con requisitos verificables y escenarios.
- [x] 2.3 Completar `tasks.md` con pasos ejecutables por componente.

## 3. Models and Contracts

- [x] 3.1 Definir/ajustar contratos de transaction layer:
  - `IStorageDeleteTransactionCoordinator`
  - `StorageDeleteTransactionResult`
  - `StorageDeleteMutationReport`
- [x] 3.2 Definir/ajustar contrato de write repository ejecutable:
  - `IStorageDeleteWriteRepository`
- [x] 3.3 Confirmar que contratos preservan handoff a fase fisica (sin ejecutar FS).

## 4. Write Repository Execution

- [x] 4.1 Implementar operaciones DB ejecutables requeridas por secuencia transaccional.
- [x] 4.2 Aplicar lock strategy/queries lockeables en orden estable.
- [x] 4.3 Validar `rowsAffected` por paso critico.
- [x] 4.4 Usar `DapperCrudEngine + QueryOptions` en todas las operaciones.
- [x] 4.5 Implementar manejo de errores controlados por paso.

## 5. Transaction Coordinator

- [x] 5.1 Implementar apertura de transaccion y aislamiento aprobado (`Serializable` o equivalente).
- [x] 5.2 Ejecutar secuencia de mutaciones con guardas de concurrencia.
- [x] 5.3 Implementar commit y rollback deterministico.
- [x] 5.4 Construir `StorageDeleteMutationReport` al commit exitoso.
- [x] 5.5 Garantizar frontera: no delete fisico/no recalculo de snapshot.

## 6. Orchestrator and Integration

- [x] 6.1 Integrar coordinator en `StorageDeleteOrchestrator`.
- [x] 6.2 Mantener orden de fases: restriction -> DB transaction -> handoff.
- [x] 6.3 Confirmar no ambiguedad con reglas existentes (no duplicar bloqueos funcionales).
- [x] 6.4 Registrar componentes en `DocuArchi.Api/Program.cs`.

## 7. Tests

- [x] 7.1 Crear/ajustar `StorageDeleteTransactionCoordinatorTests`.
- [x] 7.2 Crear/ajustar `StorageDeleteWriteRepositoryTests`.
- [x] 7.3 Crear/ajustar `StorageDeleteDbIntegrationTests`.
- [x] 7.4 Cubrir casos de commit, rollback, lock conflict y concurrency conflict.
- [x] 7.5 Validar que no se ejecuta fase fisica en SCRUM-218.

## 8. Technical Documentation

- [x] 8.1 Crear `Docs/.../SCRUM-218-Implementacion-Orquestador-Eliminar-BD-Delete-StorageEngine.md`.
- [x] 8.2 Crear `Docs/.../SCRUM-218-Pruebas-Orquestador-Eliminar-BD-Delete-StorageEngine.md`.
- [x] 8.3 Crear `Docs/.../SCRUM-218-Observabilidad-Orquestador-Eliminar-BD-Delete-StorageEngine.md`.
- [x] 8.4 Crear `Docs/.../SCRUM-218-Metadata.md`.
- [x] 8.5 Documentar explicitamente no ambiguedad de fases (DB vs Physical).

## 9. Validation and Publish Readiness

- [x] 9.1 Ejecutar `openspec validate scrum-218-implementacion-orchestador-eliminar-bd-d`.
- [x] 9.2 Ejecutar `dotnet build` y `dotnet test` en scope impactado.
- [x] 9.3 Consolidar evidencia de resultados (`passed/failed/skipped` + warnings relevantes).
- [x] 9.4 Preparar evidencia para `opsxj:orchestrate:publish -- SCRUM-218 -NonInteractive`.
