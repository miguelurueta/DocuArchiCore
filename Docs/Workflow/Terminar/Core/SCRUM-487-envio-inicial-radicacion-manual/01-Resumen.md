# SCRUM-487 — Envío inicial de Radicación por conector

Estado actual D-07 (2026-11-05): actividad virtual y continuidad corregidas. E2E0129/1115 confirma recepci?n2799 y continuaci?n2800;814pruebas ?nicas aprobadas. El resultado0128 anterior no constituye aceptaci?n de bandeja y no fue reparado. Ver [14 ? resultado y l?mites](14-E2E-Actividad-Virtual-Y-Continuidad.md). Las secciones anteriores se conservan como antecedentes.

Integración principal2026-11-05: [11 — Flujo real0128](11-Integracion-Principal-Y-Flujo-0128.md) y [12 — revisión local](12-Revision-Local-Integracion.md). Se integraron14archivos/nueve pruebas conservando485;792casos únicos aprobados. El POST1114/258 respondió200, DA300→2, origen2796cerrado y nuevo2797enSUPERVISOR, propietario179. Aceptación del usuario, seis variantes restantes y revisión/publicación global pendientes. Los resultados anteriores de esta carpeta corresponden al worktree y se conservan como antecedentes.

Estado: implementación y pruebas locales; primera E2E real Ruta Normal marcador 1 ejecutada, pendiente de aceptación del usuario. Restantes casos pendientes. Sin publicación ni merge. [Resultado y registros](10-E2E-Real-Ruta-Normal-1.md).

Se retiraron los dos vetos automáticos del marcador y se incorporó un plan DA 0→2 únicamente cuando el origen inicial, actor y configuración están acreditados. Normal y Final comparten el contexto. Workflow puro/posterior y gestionado conservan sus recorridos.

Antecedentes: [Prompt 18](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md), SCRUM-377 (motor), SCRUM-418 (gestionado), [SCRUM-428](../SCRUM-428-propagacion-diagnostico-errores/README.md). SCRUM-485 es el productor separado y mantiene sus propios cambios/evidencias; no se modifica su alta en este cambio.

Alcance revisado:

- MiApp.Services: `Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`, `Service/Workflow/Terminar/Errors/WorkflowTerminationDiagnostics.cs`
- MiApp.Repository: `Repositorio/Workflow/Terminar/WorkflowRadicacionManualContextRepository.cs`, `Repositorio/Workflow/Terminar/WorkflowRadicacionTransitionRepository.cs`, `Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs`, `Repositorio/Workflow/Terminar/WorkflowAtomicTopologyGate.cs`, `Repositorio/Workflow/Terminar/MySqlWorkflowDatabaseDialect.cs`, `Repositorio/Workflow/Terminar/SqlServerWorkflowDatabaseDialect.cs`, `Repositorio/Workflow/Terminar/SqlServerWorkflowTopologyMetadataReader.cs`, `Repositorio/Workflow/Terminar/WorkflowTransitionUnitOfWork.cs`
- DocuArchi.Api: `Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs`, `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`
- MiApp.DTOs: `DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs`
- MiApp.Models: `Models/Workflow/Terminar/WorkflowTerminationDiagnostic.cs`, `Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs`, `Models/Radicacion/Terminar/CloseRadicationModels.cs`

Total: 17 archivos, 610 símbolos estructurales y 34 miembros productivos nuevos/modificados revisados bajo LEG. Fuentes compiladas y contexto: openspec/context/multi-repo-context.md y documentation-local.json. Las DLL locales son referencias de resolución, no nuevas funciones implementadas.

Exclusiones justificadas: React se inspecciona como consumidor sin editarlo; alta SCRUM-485, bandejas, carga documental, Gestión de Respuesta y reparación histórica quedan fuera del alcance funcional. Models/CloseRadicationModels se inventaría por su matriz canónica y contratos compartidos, sin modificar su lógica. Program.cs se inspeccionó para autorización/JSON sin modificarlo. Abstractions y resto de repositorios son dependencias de compilación y no se declaran cubiertos.

La documentación local valida correspondencia estructural, firmas y consistencia de este alcance; no demuestra por sí sola fidelidad completa de comportamiento ni cobertura de todo el repositorio.
