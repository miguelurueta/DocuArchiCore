## Context

- Jira issue key: SCRUM-419
- Jira summary: TERMINAR-TAREA-CORREGIR-CONTRATO-TOKEN
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-419

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 15 — Corregir el contrato tokenVersion entre preview y ejecución CONTEXTO El backend moderno de Workflow ya dispone de dos piezas separadas: GET /api/workflow/tareas/{idTarea}/transiciones
  -> previsualiza conectores autorizados

POST /api/workflow/tareas/{idTarea}/terminaciones
  -> revalida y ejecuta la transición seleccionada Ambas piezas publican o consumen un campo llamado tokenVersion , pero actualmente no comparten ni el tipo ni el significado: Preview
  DTO: string
  valor: SHA-256("v1:{StateId}:{TaskId}:{RouteId}:{ActivityId}")

Ejecución
  DTO/comando: long
  valor esperado: StateId del estado Workflow activo
  validación: task.StateId == command.TokenVersion Por tanto, el token devuelto por el preview no puede enviarse al POST. Un hash hexadecimal no puede convertirse de manera válida al long que la ejecución compara contra StateId . La ejecución, el bloqueo transaccional y sus pruebas ya utilizan StateId como versión de concurrencia. Esta corrección debe preservar esa rama probada y ajustar el preview al contrato canónico existente. ROL ESPERADO Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en contratos HTTP, Workflow, concurrencia optimista, AutoMapper, pruebas de regresión y cambios de bajo riesgo. Antes de modificar código: Inspecciona completamente el preview, sus DTOs, modelos, repositorios, controller y pruebas. Inspecciona el request, mapping, preparación, bloqueo y pruebas de la terminación. Confirma que la ejecución vigente interpreta TokenVersion como el StateId del único estado seleccionado y activo. Localiza todo uso de TokenVersion , tokenVersion , CreateOpaqueToken , SHA-256 y cualquier documentación que describa el valor como hash opaco. Revisa el contrato de política de Radicación para impedir que WorkflowManagedDestination introduzca otra versión incompatible. No reescribas el motor transaccional, el resolvedor de conectores ni la política de destino gestionado dentro de este cambio. EVIDENCIA ACTUAL OBLIGATORIA Revisar como mínimo: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/
  DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs
  DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs
  DTOs/Radicacion/Terminar/RadicationCompletionPolicyDtos.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
  Models/Workflow/Terminar/WorkflowPreviewModels.cs
  Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs
  Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs
  Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs
  Service/Workflow/Terminar/CompleteWorkflowTaskService.cs
  Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Workflow/Terminar/WorkflowTaskTransitionRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/
  Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs
  Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/tests/
  TramiteDiasVencimiento.Tests/Workflow/Terminar/
    WorkflowPreviewContractTests.cs
    WorkflowPreviewServiceTests.cs
    CompleteWorkflowTaskDtoContractTests.cs
    CompleteWorkflowTaskMappingTests.cs
    WorkflowTerminationPreparationResolverTests.cs
    WorkflowTaskTransitionRepositoryTests.cs
    CompleteWorkflowTaskServiceTests.cs Confirmar expresamente la evidencia actual: WorkflowTransitionPreviewDto.TokenVersion es string . ConsultarTransicionesDisponiblesService.CreateOpaqueToken calcula SHA-256 con StateId , TaskId , RouteId y ActivityId . CompleteWorkflowTaskRequestDto.TokenVersion es long . CompleteWorkflowTaskCommand.TokenVersion es long . WorkflowTerminationPreparationResolver exige task.StateId == command.TokenVersion . WorkflowTaskTransitionRepository.LockActiveAsync vuelve a comparar el estado bloqueado contra expectedTokenVersion . WorkflowPreviewServiceTests actualmente exige un hash de 64 caracteres; esa prueba protege el contrato equivocado y debe reemplazarse, no conservarse. OBJETIVO Unificar tokenVersion para que el valor emitido por el preview sea exactamente el que el comando de terminación ya acepta y revalida: tokenVersion := StateId del estado Workflow seleccionado y activo
tipo backend := long
representación JSON := number Flujo esperado: GET preview
  -> lee estado activo StateId = 92731
  -> devuelve tokenVersion = 92731

Frontend futuro
  -> conserva el valor sin interpretarlo
  -> POST tokenVersion = 92731

POST terminaciones
  -> vuelve a leer/bloquear el estado activo
  -> StateId actual == 92731: puede continuar
  -> StateId ausente o diferente: conflicto controlado El frontend todavía no implementa este flujo. No hay código frontend que migrar en este ticket; el contrato backend corregido será la base para su implementación futura. DECISIÓN ARQUITECTÓNICA CERRADA Preservar la semántica probada de ejecución: CompleteWorkflowTaskRequestDto.TokenVersion : long
CompleteWorkflowTaskCommand.TokenVersion    : long
WorkflowTaskTransitionRepository            : compara contra StateId Corregir el preview: WorkflowTransitionPreviewDto.TokenVersion : long
ConsultarTransicionesDisponiblesService    : TokenVersion = task.StateId No cambiar la ejecución para aceptar el hash. No crear un conversor hash → long , no truncar el SHA-256, no usar GetHashCode , no codificar el hash en Base64 y no aceptar simultáneamente string | long como contrato permanente. tokenVersion es un token de concurrencia, no una credencial ni una autorización. Que el cliente conozca el StateId no le permite ejecutar una transición por sí solo: el backend conserva autenticación, pertenencia, tarea activa, selección, conector, revalidación, bloqueo e idempotencia. ALCANCE DE IMPLEMENTACIÓN 1. Contrato de preview Actualizar WorkflowTransitionPreviewDto : public long TokenVersion { get; init; } Requisitos: Serializar tokenVersion como número JSON. No introducir un segundo campo alternativo como tokenVersionNumeric . No mantener compatibilidad dual con el hash bajo el mismo endpoint. Revisar Swagger/OpenAPI y ejemplos contractuales. Validar que el valor sea positivo antes de devolver un preview exitoso. 2. Servicio de preview En ConsultarTransicionesDisponiblesService : Asignar TokenVersion = task.StateId . Eliminar CreateOpaqueToken si deja de tener consumidores. Eliminar imports de System.Security.Cryptography y System.Text si sólo se usaban para ese método. No cambiar la resolución de identidad, tarea, Ruta/Flujo, grupo o conectores. No modificar filtros ni límites de consultas en este ticket. Si StateId <= 0 , fallar cerrado con el resultado tipado existente para contexto o configuración inválida; no devolver cero. 3. Contrato de ejecución Preservar sin reinterpretación: CompleteWorkflowTaskRequestDto.TokenVersion : long . CompleteWorkflowTaskCommand.TokenVersion : long . Mapping HTTP → comando. Comparación previa contra task.StateId . Comparación bajo bloqueo transaccional. Respuesta 409 Conflict o estado tipado equivalente ante versión obsoleta. Sólo modificar archivos de ejecución si una prueba contractual mínima es necesaria para demostrar continuidad con el preview. No refactorizar su lógica. 4. Política de terminación de Radicación La modalidad WorkflowManagedDestination no consulta el preview de conectores, pero también debe enviar el token de concurrencia necesario para el mismo POST canónico. Alinear los contratos internos y públicos para que cualquier tokenVersion expuesto por la política tenga exactamente la misma semántica: WorkflowTerminationPolicyResolution.TokenVersion
  -> long positivo
  -> StateId del estado seleccionado y activo

RadicationCompletionWorkflowDto.TokenVersion
  -> long positivo
  -> mismo valor, sin hash ni conversión Reglas: No calcular un token distinto dentro de RadicationCompletionPolicyService . El gateway Workflow real debe aportar el StateId confiable. WorkflowManagedDestination no puede declararse ejecutable sin TokenVersion > 0 . Para WorkflowConnectorSelection , el preview de conectores continúa siendo la fuente inmediata del token enviado al POST. Si la política también lo expone, debe coincidir exactamente con el mismo StateId ; no mantener dos versiones divergentes. Si los prompts 13 y 14 todavía no están implementados, dejar los contratos preparados y las pruebas correspondientes sin convertir el gateway temporal en una implementación ficticia. 5. Fingerprint opcional No conservar el SHA-256 actual por defecto: hoy no existe una validación equivalente en el comando y mantenerlo sin consumidor aumenta confusión. Si una necesidad aprobada exige conservar una huella del preview, debe ser un campo distinto, por ejemplo previewFingerprint , con semántica documentada y validación server-side propia. Nunca debe llamarse tokenVersion ni reemplazar al StateId . Agregar ese fingerprint queda fuera del alcance de esta corrección salvo evidencia de un consumidor vigente que lo requiera. CONTRATOS HTTP ESPERADOS Preview manual GET /api/workflow/tareas/500/transiciones {
  "success": true,
  "data": {
    "idTarea": 500,
    "estadoTarea": "Activa",
    "tokenVersion": 92731,
    "rutaEfectiva": {
      "idRuta": 9,
      "nombreRuta": "Correspondencia",
      "idActividadActual": 12,
      "nombreActividadActual": "Revisión"
    },
    "transiciones": []
  }
} Ejecución manual POST /api/workflow/tareas/500/terminaciones
Idempotency-Key: <uuid>
Content-Type: application/json {
  "tokenVersion": 92731,
  "idConector": 456
} Política gestionada Cuando estén disponibles los prompts 13 y 14, la política debe incluir: {
  "mode": "WorkflowManagedDestination",
  "workflow": {
    "taskId": "500",
    "tokenVersion": 92731,
    "managedDestinationPreview": {
      "destinationLabel": "Responsable - Actividad",
      "previewToken": "opaque"
    }
  }
} managedDestinationPreview.previewToken es distinto de tokenVersion : tokenVersion verifica que el estado Workflow activo siga siendo el mismo. previewToken protege la intención y el destino calculado por el servidor. Idempotency-Key identifica de forma estable el intento confirmado. No fusionar estos tres mecanismos. COMPATIBILIDAD Y DESPLIEGUE Este es un cambio incompatible del response del preview: pasa de string hexadecimal a número JSON. La auditoría del repositorio React confirma que actualmente no existe un consumidor funcional en src ; sólo existen prompts/documentación. Por tanto, no hay código frontend productivo que migrar en este corte. Antes de desplegar: Buscar nuevamente consumidores internos o externos del endpoint. Revisar Swagger, clientes generados, colecciones Postman y pruebas de contrato. Confirmar que no exista otro frontend o integración que dependa del hash. Si aparece un consumidor externo real, coordinar versionamiento o despliegue compatible de forma explícita; no introducir silenciosamente un contrato dual. Confirmar que los identificadores StateId usan el rango operativo esperado y que la representación numérica coincide con las convenciones existentes del API. RESTRICCIONES CRÍTICAS Cambio focal y de bajo riesgo. No cambiar tokenVersion del POST a string . No modificar la semántica de StateId en ejecución. No reemplazar el bloqueo transaccional por la comprobación del preview. No considerar tokenVersion una autorización. No confiar en datos de ruta, actividad, usuario o conector enviados por el cliente. No cambiar la selección Ruta/Flujo. No cambiar filtros o cantidad de conectores. No modificar idempotencia, auditoría, eventos, notificaciones ni outbox. No implementar CloseRadication . No implementar Enviar a gestión en este ticket; sólo alinear el contrato compartido que necesitará esa modalidad. No modificar frontend. No conservar una ruta legacy como fallback. No exponer hashes, tokens o contenido sensible en logs. PRUEBAS OBLIGATORIAS DTO y contrato JSON WorkflowTransitionPreviewDto.TokenVersion es long . El JSON exitoso serializa tokenVersion como número, no como string. CompleteWorkflowTaskRequestDto.TokenVersion permanece long . El POST continúa rechazando hash hexadecimal, string, cero y valores negativos. Swagger/OpenAPI describe el mismo tipo numérico en preview, política cuando aplique y ejecución. Servicio de preview Dado WorkflowPreviewTaskRow.StateId = 92731 , devuelve TokenVersion = 92731 . No calcula SHA-256 ni concatena tarea/ruta/actividad para tokenVersion . StateId <= 0 falla cerrado. Dos lecturas del mismo estado activo devuelven el mismo token. Un estado activo distinto devuelve su nuevo StateId . Ruta y Flujo conservan sus conectores y requisitos actuales. Reemplazar las pruebas que hoy exigen: TokenVersion.Length == 64
TokenVersion no contiene el TaskId por aserciones sobre igualdad exacta con StateId . Continuidad preview → ejecución Agregar una prueba focal que demuestre: Dado un preview exitoso cuyo estado activo tiene StateId = 92731
cuando el comando usa exactamente preview.TokenVersion
entonces WorkflowTerminationPreparationResolver acepta la versión
y continúa con la revalidación normal del conector. Agregar también: StateId diferente al preview produce conflicto/rechazo tipado. Tarea cerrada después del preview no puede ejecutarse. El bloqueo transaccional vuelve a comprobar la misma versión. La autorización y pertenencia siguen siendo obligatorias aunque el token coincida. Un conector ajeno sigue siendo rechazado aunque el token coincida. Política de Radicación Cuando los contratos relacionados estén disponibles, probar: WorkflowManagedDestination sólo es exitoso con TokenVersion > 0 . El DTO de política serializa el token como número. El valor coincide con el estado activo resuelto por Workflow. No se usa el hash anterior. El gateway temporal no fabrica un token. Regresión Ejecutar las pruebas existentes de: preview; preparación; controller del POST; mapping; bloqueo y transición; idempotencia; concurrencia; terminación completa. Ninguna prueba de ejecución válida debe cambiar de resultado. VERIFICACIÓN TÉCNICA Ejecutar como mínimo, ajustando filtros a los nombres finales: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowPreview"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPreparation"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CompleteWorkflowTask"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTaskTransition" Compilar en orden todos los proyectos satélite modificados. Si el repositorio multi-repo impide un solo comando, reportar cada build y cada prueba por separado. Reportar: comandos exactos; proyectos compilados; pruebas aprobadas, fallidas y omitidas; cambios de contrato detectados; consumidores encontrados; limitaciones reproducibles. DOCUMENTACIÓN Actualizar la documentación técnica existente de Workflow/Terminar y Radicación/TerminarTarea. Registrar explícitamente: tokenVersion es el StateId positivo del estado seleccionado y activo; se transporta como long /número JSON; no es un token criptográfico ni autorización; preview y ejecución usan exactamente el mismo valor; ejecución vuelve a leer y bloquear el estado; conflicto o cierre posterior al preview invalida la intención; managedDestinationPreviewToken e Idempotency-Key tienen finalidades diferentes; el hash SHA-256 anterior fue retirado por incompatibilidad contractual. No crear documentación paralela si ya existe una sección canónica. CRITERIOS DE ACEPTACIÓN Preview devuelve tokenVersion numérico. El valor es exactamente WorkflowPreviewTaskRow.StateId . El hash SHA-256 deja de utilizarse como tokenVersion . El mismo valor puede copiarse sin transformación al POST. El POST conserva long TokenVersion y sus validaciones actuales. Preparación y bloqueo transaccional comparan contra el mismo StateId . Un token obsoleto se rechaza sin escrituras parciales. Autorización, pertenencia, conectores e idempotencia permanecen intactos. La política gestionada, cuando se habilite, expone la misma versión numérica. No se modifica frontend porque todavía no existe un consumidor funcional. Swagger, tests y documentación reflejan un único tipo y significado. Build y pruebas focales finalizan correctamente. FUERA DE ALCANCE Implementar frontend. Implementar o activar el gateway real completo. Implementar la ejecución de WorkflowManagedDestination . Implementar CloseRadication . Corregir filtros o límites de conectores. Cambiar reglas Ruta/Flujo. Cambiar la transacción o el modelo de bloqueo. Agregar un fingerprint sin consumidor aprobado. Ejecutar pruebas contra producción. ENTREGABLE FINAL Entregar: Lista de archivos modificados por repositorio. Contrato anterior y contrato final de tokenVersion . Evidencia de que preview devuelve exactamente StateId . Evidencia de continuidad preview → ejecución. Evidencia de rechazo por estado obsoleto. Confirmación de que la ejecución transaccional no fue rediseñada. Resultado de builds y pruebas focales. Consumidores revisados y riesgos de compatibilidad. Documentación actualizada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-419-terminar-tarea-corregir-contrato-token.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |