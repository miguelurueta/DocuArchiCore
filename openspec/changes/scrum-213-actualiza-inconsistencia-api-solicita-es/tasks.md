## 1. Discovery and Alignment

- [ ] 1.1 Confirmar alcance exacto de SCRUM-213: fallback workflow + sincronización técnica por radicado + reconsulta condicional.
- [ ] 1.2 Confirmar que no se crea endpoint público nuevo y que se mantiene contrato del GET actual.
- [ ] 1.3 Confirmar path documental objetivo: `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/`.
- [ ] 1.4 Confirmar reglas de `OPSXJ_BACKEND_RULES` aplicables al cambio.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `design.md` con flujo final, no-objetivos, data-access path, observabilidad y estrategia de pruebas.
- [x] 2.2 Refinar `specs/jira-scrum-213/spec.md` con requisitos verificables y escenarios.
- [x] 2.3 Refinar `tasks.md` con pasos ejecutables por capa y evidencia esperada.

## 3. Service Implementation

- [ ] 3.1 Actualizar `ServiceSolicitaEstructuraRespuesta` para:
- [ ] 3.2 Ejecutar consulta primaria por `ID_TAREA_WF`.
- [ ] 3.3 Activar fallback workflow cuando `data=[]`.
- [ ] 3.4 Resolver radicado vía `ISolicitaGabineteRadicadoWorkflowService.SolicitaPorIdTareaWorkflowAsync(...)`.
- [ ] 3.5 Invocar sincronización repository cuando haya radicado válido.
- [ ] 3.6 Reconsultar sólo cuando `RowsAffected > 0`.
- [ ] 3.7 Mantener semántica de vacío (`success=true`, `message="Sin resultados"`, `data=[]`) cuando fallback/update no recuperan datos.
- [ ] 3.8 Consolidar `try/catch` y logging estructurado sin exponer stacktrace.

## 4. Repository Implementation

- [ ] 4.1 Agregar contrato técnico `UpdateIdTareaWfResult` (`Success`, `RowsAffected`, `ErrorMessage`).
- [ ] 4.2 Agregar método `ActualizaIdTareaWfPorRadicadoAsync(long idTareaWf, string radicado, string defaultDbAlias)`.
- [ ] 4.3 Implementar update condicional por `RADICADO` con criterio `ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0`.
- [ ] 4.4 Aplicar validaciones defensivas (`idTareaWf`, `radicado`, `defaultDbAlias`).
- [ ] 4.5 Implementar acceso mediante `DapperCrudEngine + QueryOptions`.
- [ ] 4.6 Evitar uso de `QueryAsync/ExecuteAsync` directo para este fix.
- [ ] 4.7 Mantener `try/catch` y retorno técnico controlado.

## 5. Dependency Wiring

- [ ] 5.1 Verificar interfaces y clases impactadas.
- [ ] 5.2 Ajustar `DocuArchi.Api/Program.cs` sólo si se introducen dependencias nuevas.
- [ ] 5.3 Validar que wiring actual no se rompe para controller/service/repository/workflow-service.

## 6. Automated Tests

- [ ] 6.1 Unit tests service:
- [ ] 6.2 Primaria con datos (sin fallback).
- [ ] 6.3 Primaria vacía + fallback con radicado + update con filas + reconsulta con datos.
- [ ] 6.4 Primaria vacía + fallback sin radicado.
- [ ] 6.5 Primaria vacía + update 0 filas (sin reconsulta innecesaria).
- [ ] 6.6 Excepciones controladas de workflow/repository.
- [ ] 6.7 Unit tests repository:
- [ ] 6.8 Alias vacío, `idTareaWf <= 0`, radicado vacío.
- [ ] 6.9 Update exitoso y update con 0 filas.
- [ ] 6.10 Excepción de data-access controlada.
- [ ] 6.11 Contract/API tests:
- [ ] 6.12 Mantener shape de respuesta y status codes del endpoint actual.

## 7. Technical Documentation

- [ ] 7.1 Actualizar `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/09-BE-ApiSolicitaEstructuraRespuestaIdTarea.md` con sección FIX SCRUM-212/213.
- [ ] 7.2 Crear `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/SCRUM-212-FIX-Implementacion-Detallada.md`.
- [ ] 7.3 Crear/actualizar `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/SCRUM-212-FIX-Integracion-Frontend.md`.
- [ ] 7.4 Crear `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/SCRUM-212-FIX-Pruebas.md`.
- [ ] 7.5 Crear `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/SCRUM-213-Observabilidad.md`.
- [ ] 7.6 Crear `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/SCRUM-213-Metadata.md`.
- [ ] 7.7 Corregir referencias cruzadas que todavía apunten a rutas antiguas.

## 8. Build and Validation

- [ ] 8.1 Ejecutar `dotnet build` en solución.
- [ ] 8.2 Ejecutar `dotnet test` en suites impactadas.
- [ ] 8.3 Registrar evidencia de `passed/failed/skipped` y warnings relevantes.
- [ ] 8.4 Ejecutar `openspec validate scrum-213-actualiza-inconsistencia-api-solicita-es`.
- [ ] 8.5 Preparar change para `opsxj:orchestrate:publish` al cerrar implementación.
