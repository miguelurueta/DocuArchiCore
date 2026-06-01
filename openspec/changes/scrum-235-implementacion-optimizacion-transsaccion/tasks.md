## 1. Discovery And Baseline

- [x] 1.1 Revisar SCRUM-233 y confirmar baseline de p95 para `POST almacenamiento`, `transaction.identityReserve` y `transaction.lockSystem1`.
- [x] 1.2 Revisar `PROMPT-25.md` y extraer restricciones obligatorias.
- [ ] 1.3 Revisar codigo actual en `StorageTransactionCoordinator`, `StorageIdentityAllocator`, `SystemStorageRepository` y `StorageDiskQuotaRepository`.
- [ ] 1.4 Confirmar repos impactados reales antes de abrir branches satelite.

## 2. Documentation Inventory

- [ ] 2.1 Identificar documentacion existente en rutas obligatorias.
- [ ] 2.2 Crear matriz `Documento | Existe | Tema | Debe actualizarse | Cambio requerido | Estado`.
- [ ] 2.3 Marcar documentos que deben actualizarse, complementarse o enlazarse.

## 3. OpenSpec Refinement

- [x] 3.1 Refinar `proposal.md` con problema real, alcance, no alcance e impacto multi-repo.
- [x] 3.2 Refinar `design.md` con arquitectura objetivo, decisiones y estrategia de pruebas.
- [x] 3.3 Refinar `specs/jira-scrum-235/spec.md` con requisitos testeables.
- [x] 3.4 Refinar `tasks.md` con fases de implementacion y validacion.
- [x] 3.5 Ejecutar `openspec.cmd validate scrum-235-implementacion-optimizacion-transsaccion`.

## 4. Repo Orchestration

- [ ] 4.1 Actualizar `sync.md` con impacto real por repo.
- [ ] 4.2 Ejecutar `opsxj:new SCRUM-235` en `MiApp.Services` si se confirma implementacion.
- [ ] 4.3 Ejecutar `opsxj:new SCRUM-235` en `MiApp.Repository` si se requieren cambios de repositorio.
- [ ] 4.4 Ejecutar `opsxj:new SCRUM-235` en `DocuArchi.Api` si se requiere DI/Program.cs.
- [ ] 4.5 Mantener `MiApp.DTOs`, `MiApp.Models` y frontend sin diff salvo evidencia.

## 5. Identity Reservation Design

- [ ] 5.1 Definir `IStorageIdentityReservationCoordinator`.
- [ ] 5.2 Definir `StorageIdentityReservationCoordinator`.
- [ ] 5.3 Definir politica de aislamiento para reserva corta.
- [ ] 5.4 Definir politica `PROXID` monotonicamente creciente/no reversible.
- [ ] 5.5 Definir estrategia de rollback local en reserva.

## 6. Implementation

- [ ] 6.1 Implementar reserva corta con conexion/transaccion propia.
- [ ] 6.2 Consolidar lock/update de `system1`.
- [ ] 6.3 Consolidar lock/update de `disco_detalle` y eliminar doble lock si aplica.
- [ ] 6.4 Adaptar `DocumentStorageOrchestrator` para reservar identidad antes de transaccion documental.
- [ ] 6.5 Adaptar `StorageTransactionCoordinator` para recibir identidad reservada.
- [ ] 6.6 Ajustar compensacion post-reserva sin reutilizar `PROXID`.
- [ ] 6.7 Registrar DI en `Program.cs` si se agregan servicios.

## 7. Observability

- [ ] 7.1 Agregar stages `identityReservation.*`.
- [ ] 7.2 Diferenciar stages de transaccion documental si aplica.
- [ ] 7.3 Mantener compatibilidad o documentar renombre de stages SCRUM-233.
- [ ] 7.4 Confirmar logs con `requestId`, `nombreGabinete`, `usuarioId`, `idAlmacen`, `idExpediente`, `disco`, `carpeta`.

## 8. Tests

- [ ] 8.1 Unitarias de reserva exitosa, invalidaciones y rotacion de carpeta.
- [ ] 8.2 Unitarias de rollback en falla update `system1`/`disco_detalle`.
- [ ] 8.3 Unitarias para confirmar que `StorageTransactionCoordinator` no invoca reserva.
- [ ] 8.4 Tests de compensacion: no decrementa ni reutiliza `PROXID`.
- [ ] 8.5 Tests de logs `StoragePerf` en stages nuevos.
- [ ] 8.6 Integracion/concurrencia: reservas concurrentes mismo gabinete sin IDs duplicados.

## 9. E2E And Performance Evidence

- [ ] 9.1 Ejecutar E2E 20 usuarios x 3 iteraciones.
- [ ] 9.2 Ejecutar E2E 50 usuarios x 3 iteraciones con `--force`.
- [ ] 9.3 Comparar p95 antes/despues contra SCRUM-233.
- [ ] 9.4 Confirmar 0 HTTP 500, 0 timeouts, 0 IDs duplicados.
- [ ] 9.5 Registrar resultados JSON/HTML y tabla de stages.

## 10. Documentation

- [ ] 10.1 Actualizar documento SCRUM-233 o crear complemento SCRUM-235 con enlace cruzado.
- [ ] 10.2 Crear/actualizar ADR de politica `PROXID`.
- [ ] 10.3 Crear/actualizar runbook de contencion `system1`.
- [ ] 10.4 Documentar flujo actual vs objetivo con Mermaid.
- [ ] 10.5 Documentar riesgos residuales y Go/No-Go.

## 11. Validation And Closure

- [ ] 11.1 Ejecutar build de proyectos impactados.
- [ ] 11.2 Ejecutar pruebas focalizadas.
- [ ] 11.3 Ejecutar `openspec.cmd validate scrum-235-implementacion-optimizacion-transsaccion`.
- [ ] 11.4 Actualizar `sync.md` con PRs/estado reales.
- [ ] 11.5 Mergear PRs impactados.
- [ ] 11.6 Archivar OpenSpec y sincronizar spec principal.
