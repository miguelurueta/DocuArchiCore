# Traspaso SCRUM-488 — MiApp.Services

Implementar diagnóstico aditivo del GET de política sin cambiar HTTP, códigos públicos, mensajes, permisos, selección, reglas ni éxito. Trabajar en la rama scrum-488-radicacion-actualizacion-politica-errore del checkout principal. Mantener privados los repositorios hasta la etapa de merge final; entonces usar los comandos existentes repo-public/repo-private conforme al plan.

## Normas explícitas

Las instrucciones del coordinador no se heredan automáticamente. Aplicar:
- [AGENTS](../../../../../../AGENTS.md).
- [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): scope existing_api_errors; preservar causa incluso sin excepción, sanitizar antes de truncar, correlacionar HTTP/logs y probar compatibilidad/Production. No aprobar por build o revisión textual.
- [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md): nombres descriptivos españoles/Async y XML útil en métodos nuevos/modificados, interfaces y constructores; justificar por miembro nombres impuestos o preservados por contrato compatible, sin renombrado general.
- [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): inventario/casos/diagramas contra fuentes reales y evidencia local vigente, sin nuevas tareas CI.

## Alcance y evidencia

Fuente por bytes: [prompt-origen.md](../evidencias/prompt-origen.md).
Diseño: [design.md](../../../../../../openspec/changes/archive/2026-11-28-scrum-488-radicacion-actualizacion-politica-errore/design.md).
Requisitos: RQ-01..RQ-12; decisiones D-01..D-09 del cambio.
Ampliación autorizada por el usuario: detallar `errors[].UserMessage` según la condición tipada confirmada en la fábrica `Service/Radicacion/Terminar/Errors/RadicationCompletionPolicyErrors.cs`. Preservar `message`, `errors[].Message`, Code, HTTP, casing, correlación y metadata. La excepción a la igualdad literal del UserMessage genérico queda documentada en el incremento propio SCRUM-488. Reutilizar ERR/LEG/DOC enlazados en este traspaso; no aceptar texto libre del proveedor ni nombres, identificadores o destinos ajenos en el mensaje del usuario. Validar respuesta serializada en Docker, compatibilidad React y actualizar revisión por hash antes de publicar.

Archivos autorizados:
- Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs
- Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs
- Service/Radicacion/Terminar/WorkflowManagedDestinationPolicyResolver.cs
- Service/Radicacion/Terminar/UnavailableWorkflowTerminationPolicyGateway.cs
- Service/Radicacion/Terminar/Errors/RadicationCompletionPolicyErrors.cs
- Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs

Reutilizar DatabaseOperationDiagnostics, WorkflowTerminationDiagnostic y proyecciones/fábricas existentes. No serializar excepciones, datos de proveedor ni contexto interno; no modificar el AppResponses global. Mantener GetPolicy/GetAsync/ResolveAsync compatibles cuando los contratos/consumidores históricos lo requieren y registrar la justificación LEG por miembro. Los helpers nuevos expresan finalidad en español. Cancelación se propaga.

Documentación/evidencias del incremento en Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/. Conservar antecedentes 374/417/418/421/428 y sus evidencias. Registrar commits finales por repo, comandos y resultados realmente ejecutados; apiErrorReview cubre exactamente ERR-01..08 con fuentes/pruebas/resultados/hash; codeReadabilityReview enlaza cada miembro/hash. Baseline por repo en ../evidencias/inspeccion-planificacion.json; revalidar el diff actual antes de publicar. No incluir configuraciones locales ajenas de la API.

No crear APIs, modelos de tabla, asignaciones, tareas ni reparaciones históricas. No retirar token/destino gestionado del GET. No ejecutar E2E sobre 271/1070/1071 ni documentos del actor. La preparación mutante live requiere autorización específica del entorno/fixtures y supervisión.

Continuación CI autorizada: el workflow usa github.token en checkout, no persiste credenciales y descarga las dependencias públicas sin el PAT configurado. En privado exige acceso de lectura y falla si es rechazado. Archivo adicional: .github/workflows/multirepo-backend-build.yml. Evidencia: ../14-CI-Github-Token.md y ../evidencias/ci-github-token/. Se conservan expresamente las obligaciones ERR/LEG/DOC enlazadas en este traspaso para los cambios C# previos; esta continuación no cambia C# ni el contrato API. No se crean worktrees ni se versionan secretos.

Entrega CI final verificada: HEAD 0a18dc1704df6d42b8be18be020368208c81f3cc, PR 344, run 46163767976 success, merge d57fee667ea8b75ae0473b0c098c834f396729a1. Checkout usa acción propia fijada en 3e670f636a909b3b8d4bd28e87669dc5eca387aa; no guarda el token ni recorre el gitlink histórico. Normas ERR/LEG/DOC y evidencias indicadas arriba permanecen aplicables a la implementación revisada.
