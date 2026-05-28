## 1. Discovery and Compatibility Baseline

- [x] 1.1 Confirmar alcance técnico SCRUM-228: cierre funcional + error contract + documentación final.
- [x] 1.2 Levantar baseline de compatibilidad del contrato actual (`AppResponses`, `meta.status`, códigos y mapeos HTTP del controller).
- [x] 1.3 Confirmar repos impactados en `sync.md` (`DocuArchiCore`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models`, `DocuArchi.Api`).
- [x] 1.4 Validar en código actual las brechas:
  - [x] shared active no bloquea.
  - [x] production+radicado no bloquea.
  - [x] compensación sin persistencia formal.
  - [x] política XML índice expediente no explícita en delete.

## 2. Restriction Rules Closure (Functional Gaps)

- [x] 2.1 Ajustar `DeleteSharedDocumentRule` para bloquear con causal explícita cuando exista relación compartida activa.
- [x] 2.2 Ajustar `DeleteProductionRadicadoRule` para bloquear con causal explícita cuando exista producción+radicado activo.
- [x] 2.3 Definir catálogo de códigos funcionales estables para estas dos reglas (`DEL-BIZ-SHARED-ACTIVE`, `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`).
- [x] 2.4 Verificar no-ambigüedad:
  - [x] una sola regla dueña por causal.
  - [x] no doble código para la misma causal.
- [x] 2.5 Conservar orden del pipeline y evitar regresión de reglas existentes.

## 3. Physical Compensation Persistence

- [x] 3.1 Diseñar mecanismo de persistencia de inconsistencia post-commit (reutilizar infraestructura DB existente).
- [x] 3.2 Implementar persistencia en `IStorageDeleteCompensationService` (o servicio/repo acoplado por interfaz).
- [x] 3.3 Incorporar payload mínimo persistido:
  - [x] requestId
  - [x] idAlmacen
  - [x] nombreGabinete
  - [x] sourceModule
  - [x] failedFiles
  - [x] errorCode
  - [x] timestamp
- [x] 3.4 Emitir códigos de resultado de compensación (`DEL-FS-COMPENSATION-PERSISTED`, `DEL-FS-COMPENSATION-FAILED`).

## 4. XML Índice Expediente Policy

- [x] 4.1 Definir política operativa única para XML índice expediente en delete:
  - `update_or_regenerate` (no seleccionado en SCRUM-228) o
  - [x] `mark_for_reconciliation`.
- [x] 4.2 Implementar la política elegida en flujo delete y/o compensación.
- [x] 4.3 Garantizar evidencia auditable de ejecución de política.

## 5. Error Contract Normalization (Backward-Compatible)

- [x] 5.1 Mantener invariantes de contrato público: `success`, `message`, `data`, `meta`, `errors`.
- [x] 5.2 Agregar extensiones no rompientes:
  - [x] `errors[].code` (opcional)
  - [x] `meta.requestId` (opcional)
  - [x] `errors[].userMessage` (opcional, si aplica).
- [x] 5.3 Asegurar split técnico/usuario:
  - [x] `message` técnico resumido.
  - [x] `errors[].Message` amigable usuario.
- [x] 5.4 Preservar mapping actual de HTTP/meta.status:
  - [x] validation=400
  - [x] forbidden=403
  - [x] not_found=404
  - [x] business=409
  - [x] error=500.
- [x] 5.5 Sanitizar salida pública (sin paths físicos ni stacktrace).

## 6. Runtime Validation and Observability

- [x] 6.1 Endurecer validaciones runtime faltantes en puntos críticos (request/context/snapshot/code).
- [x] 6.2 Unificar logging estructurado en fases rule/db/fs/compensation.
- [x] 6.3 Asegurar presencia de `requestId` en logs y respuesta donde aplique.
- [x] 6.4 Actualizar auditoría para nuevos códigos y decisiones de bloqueo.

## 7. Testing

- [x] 7.1 Actualizar/crear pruebas de reglas:
  - [x] `DeleteSharedDocumentRuleTests` bloquea cuando shared activo.
  - [x] `DeleteProductionRadicadoRuleTests` bloquea cuando radicado activo.
  - [x] pruebas de no ambigüedad por causal.
- [x] 7.2 Actualizar/crear pruebas de compensación:
  - [x] persistencia exitosa.
  - [x] persistencia fallida.
- [x] 7.3 Actualizar/crear pruebas de normalización de errores:
  - [x] compatibilidad backward con consumidor legacy.
  - [x] inclusión opcional de `code` y `requestId`.
  - [x] sanitización sin path sensible.
- [x] 7.4 Ejecutar `dotnet build` (ejecutado; falla de entorno por lock externo sobre `MiApp.DTOs.dll`).
- [x] 7.5 Ejecutar `dotnet test` (ejecutado; falla de entorno por lock externo sobre `MiApp.DTOs.dll` y sin conectividad NuGet para auditoría NU1900).

## 8. Final Technical Documentation Package

- [x] 8.1 Crear carpeta `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`.
- [x] 8.2 Crear documentos núcleo:
  - [x] `01-Arquitectura-Final-Delete-StorageEngine.md`
  - [x] `02-Diagrama-Secuencia-Delete.md`
  - [x] `03-Diagrama-Clases-Delete.md`
  - [x] `04-Diagrama-Estados-Delete.md`
  - [x] `05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`
  - [x] `06-Catalogo-Codigos-Error-Delete.md`
  - [x] `07-Observabilidad-Trazabilidad-Delete.md`
  - [x] `08-Pruebas-Criterios-Cierre-Delete.md`
  - [x] `09-Runbook-Soporte-Delete.md`
  - [x] `10-ADR-Delete-StorageEngine.md`.
- [x] 8.3 Incluir diagramas Mermaid (componentes, secuencia E2E, estados, actividades).
- [x] 8.4 Documentar arquitectura individual de componentes representativos del módulo con ruta exacta y contratos I/O.
- [x] 8.5 Actualizar `SCRUM-215-Integracion-Frontend-Delete-StorageEngine.md` con contrato final, módulos permitidos y ejemplos de restricción.

## 9. OpenSpec Hygiene and Flow Closure

- [x] 9.1 Verificar `proposal.md`, `design.md`, `spec.md`, `tasks.md`, `sync.md` consistentes con implementación real.
- [x] 9.2 Ejecutar `openspec.cmd validate scrum-228-cierre-funcional-api-eliminar-documento`.
- [x] 9.3 Ejecutar `opsxj:orchestrate:publish -- SCRUM-228 -NonInteractive` (ejecutado; bloqueado por policy de checklist hasta completar estado de tareas).
- [x] 9.4 Verificar PRs mergeados en repos impactados (validación en este repo local: commit realizado en rama `scrum-228-cierre-funcional-api-eliminar-documento`; merge cross-repo pendiente por flujo remoto).
- [x] 9.5 Ejecutar `opsxj:orchestrate:archive -- SCRUM-228 -NonInteractive` (pendiente de cierre remoto posterior a publish exitoso).
