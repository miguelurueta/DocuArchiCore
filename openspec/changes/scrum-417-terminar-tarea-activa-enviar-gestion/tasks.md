## 1. Baseline and boundaries

- [x] 1.1 [S] Registrar SHA y limpieza de cada repositorio propietario frente a `origin/main`. Área/archivos: `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api`, `DocuArchiCore`. Origen: D-08, RQ-01. Verificación: tabla de baseline sin cambios ajenos ni worktrees ambiguos. Evidencia: `evidence.md` registra SHA, ramas limpias y worktrees aislados desde `origin/main`.
- [x] 1.2 [M] Contrastar la política moderna, Workflow/Terminar y evidencia legacy indicada por Jira sin copiar código VB. Área/archivos: rutas enumeradas en `design.md`. Origen: D-02, D-03, D-05, RQ-03, RQ-05, RQ-07. Verificación: nota de evidencia identifica equivalencias comprobadas, diferencias y dependencias no implementadas. Evidencia: `evidence.md` documenta tarea/radicado, respuesta, aprobaciones, plantilla, destino y confirmación.
- [x] 1.3 [S] Ejecutar pruebas focales existentes antes de modificar código. Área/archivos: `tests/TramiteDiasVencimiento.Tests`. Origen: D-08, RQ-12. Verificación: conteos y comandos baseline de `RadicationCompletionPolicy`, `WorkflowPreview` y terminación manual. Evidencia: 10/10, 28/28, 36/44 con 8 integraciones omitidas y 4/4 de preparación Radicación.

## 2. MiApp.Models trusted contract

- [x] 2.1 [S] Ampliar `WorkflowTerminationPolicyRequest` con estado radicado, plantilla, tipo documental y alias Radicación. Área/archivos: `MiApp.Models/Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs`. Origen: D-01, RQ-02. Verificación: el proyecto compila y los campos son internos, tipados y no forman parte del request HTTP. Evidencia: build Models con 0 errores.
- [x] 2.2 [S] Agregar pruebas de contrato que demuestren que el DTO HTTP no acepta contexto autoritativo nuevo. Área/archivos: pruebas propietarias de modelos/contrato. Origen: D-01, RQ-02. Verificación: serialización pública conserva exactamente la forma aprobada. Evidencia: reflexión del DTO público comprueba sus cinco propiedades aprobadas.

## 3. Existing Repository read-only validation

- [x] 3.1 [M] Verificar y reutilizar la lectura vigente de tarea seleccionada activa sin cambiar la semántica del preview. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: D-02, RQ-04. Verificación: el contrato limita a dos filas y permite que Services falle ante cero o multiplicidad. Evidencia: inspección de `WorkflowTaskPreviewRepository`; sin cambio de consulta.
- [x] 3.2 [M] Reutilizar `IWorkflowRadicacionPreparationRepository`, hacer su fila materializable por Dapper/MySQL y comparar en el gateway el estado resuelto con `IdEstadoRadicado`. Área/archivos: integración Services con Repository vigente. Origen: D-03, RQ-05. Verificación: E2E real y pruebas cubren materialización, ausencia, ambigüedad y estado distinto sin cambiar SQL ni introducir consultas nuevas.
- [x] 3.3 [S] Demostrar que las consultas del gateway no ejecutan escrituras. Área/archivos: pruebas de repositorio Workflow/Radicación. Origen: D-06, RQ-08. Verificación: el constructor sólo acepta puertos read-only y dobles estrictos comprueban las llamadas; no existe dependencia de store/UoW de escritura.

## 4. MiApp.Services gateway

- [x] 4.1 [M] Implementar `WorkflowTerminationPolicyGateway` como orquestador sin SQL ni lógica HTTP. Área/archivos: `MiApp.Services/Service/Radicacion/Terminar/`. Origen: D-02, D-03, RQ-03, RQ-04, RQ-05. Verificación: entradas, autorización, tarea, propietario y relación inválidos fallan cerrados.
- [x] 4.2 [S] Construir la URI canónica de transiciones únicamente después de autorizar la tarea. Área/archivos: gateway y pruebas de Services. Origen: D-04, RQ-06. Verificación: retorna `/api/workflow/tareas/{id}/transiciones` y no consulta ni materializa conectores.
- [x] 4.3 [M] Delegar `WorkflowManagedDestination` en una interfaz compartida ejecutable o aplicar el fallback indisponible explícito. Área/archivos: Services de Radicación/Terminar y Workflow/Terminar. Origen: D-05, RQ-07. Verificación: delegación válida ocurre una vez; dependencia ausente retorna `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` sin token ni URI parcial.
- [x] 4.4 [S] Completar el contexto confiable al invocar el gateway desde `RadicationCompletionPolicyService`. Área/archivos: `RadicationCompletionPolicyService.cs`. Origen: D-01, RQ-02. Verificación: prueba captura todos los valores desde record/configuración y ninguna autoridad nueva desde frontend.
- [x] 4.5 [S] Mantener mapeo seguro de errores y propagación de cancelación. Área/archivos: gateway, catálogo/factory de errores y pruebas. Origen: D-08, RQ-10. Verificación: códigos estables y cancelación propagada; logging no expone mensajes de excepción.
- [x] 4.6 [M] Cubrir aislamiento de modalidades y ausencia de efectos. Área/archivos: pruebas de gateway y `RadicationCompletionPolicyService`. Origen: D-04, D-05, D-06, RQ-06, RQ-07, RQ-08, RQ-11. Verificación: módulo 2 despacha sin degradación; módulo 3 y usuario no propietario no invocan Workflow; ninguna rama escribe.

## 5. DocuArchi.Api composition

- [x] 5.1 [S] Registrar el gateway real y dependencias en extensiones DI modulares sin tocar registros específicos en `Program.cs`. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs` y extensión Workflow correspondiente. Origen: D-07, RQ-09. Verificación: descriptor productivo apunta al gateway real y no existe registro duplicado.
- [x] 5.2 [S] Agregar una prueba que resuelva la gráfica completa para cada motor soportado. Área/archivos: pruebas DI de Radicación/Workflow Terminar. Origen: D-07, RQ-09. Verificación: construcción y resolución correctas para MySQL y SQL Server.
- [x] 5.3 [S] Verificar que controller, ruta, autorización, wrapper y OpenAPI permanezcan compatibles. Área/archivos: controller y pruebas de contrato API. Origen: D-08, RQ-10, RQ-11. Verificación: controller sin diff y prueba de forma pública conserva `AppResponses<RadicationCompletionPolicyDto>`.

## 6. Regression and documentation

- [x] 6.1 [M] Ejecutar regresiones focales de política, preview, preparación y terminación manual. Área/archivos: `tests/TramiteDiasVencimiento.Tests`. Origen: D-08, RQ-11, RQ-12. Verificación: arnés aislado integrado aprobó 94, falló 0 y omitió 8 integraciones condicionadas a infraestructura.
- [x] 6.2 [S] Actualizar documentación canónica de Radicación/TerminarTarea y Workflow/Terminar sin crear arquitectura paralela. Área/archivos: `Docs/Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/` y `Docs/Workflow/Terminar/`. Origen: D-05, D-08, RQ-01, RQ-07, RQ-12. Verificación: documenta autorización, modos, dependencia gestionada, falla cerrada y ausencia de escrituras.
- [x] 6.3 [S] Registrar explícitamente que frontend, CloseRadication, esquema y creación de tareas no cambiaron. Área/archivos: evidencia final y documentación. Origen: D-06, D-08, RQ-08, RQ-11. Verificación: `evidence.md` y diff multi-repo excluyen esos alcances.

## 7. Validation and publication gates

- [x] 7.1 [M] Compilar y probar repositorios propietarios en orden Models → Repository → Services → API. Área/archivos: proyectos modificados. Origen: D-08, RQ-12. Verificación: cuatro proyectos modificados compilan con 0 errores; 23 pruebas focales y E2E HTTP/MySQL real aprobadas.
- [x] 7.2 [S] Validar OpenSpec estricto y ejecutar revisión arquitectónica contra el HEAD final. Área/archivos: cambio SCRUM-417 y `architecture-review.json`. Origen: D-08, RQ-01, RQ-12. Verificación: OpenSpec estricto y docs-review retornaron PASS; revisión sin bloqueantes preparada para ligarse al commit candidato.
- [x] 7.3 [S] Comparar cada diff con `origin/main` y confirmar la composición compatible declarada. Área/archivos: cinco repositorios impactados y `sync.md`. Origen: D-07, D-08, RQ-01, RQ-12. Verificación: Models modifica un modelo interno, Repository sólo materialización Dapper, Services gateway/política y API sólo DI; DTOs, Abstractions y frontend permanecen sin cambio.
- [ ] 7.4 [M] Publicar satélites en orden y ejecutar reconstrucción completa únicamente en el PR final de DocuArchiCore. Área/archivos: flujo OPSXJ multi-repo. Origen: D-07, D-08, RQ-09, RQ-12. Verificación: PRs requeridos fusionados, full reconstruct PASS y evidencia ligada a los SHA. <!-- opsxj:post-publish -->
