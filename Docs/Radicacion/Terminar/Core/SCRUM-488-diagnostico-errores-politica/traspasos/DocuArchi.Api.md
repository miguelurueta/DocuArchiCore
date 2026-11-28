# Traspaso SCRUM-488 — DocuArchi.Api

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
Archivos autorizados:
- Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs

Ampliación autorizada por el usuario al corregir el arranque y la publicación: `DocuArchi.Api.csproj` incorpora UserSecretsId (commit `0f7af005892c09ca2ed437ab917393f9f2610000`) y `.gitignore` excluye `/appsettings.Production.json`. No se modifica Program.cs, el contrato HTTP ni el manejo de errores por estos ajustes. El perfil Production y el almacén User Secrets contienen credenciales locales y se excluyen de Git/PR/evidencias. Ver [Development y proxy React](../08-Configuracion-Local-Jwt.md), [publicación Production](../09-Configuracion-Production.md) y sus evidencias sanitizadas; no editar las configuraciones ajenas preexistentes. Aplican los enlaces AGENTS/ERR/LEG/DOC indicados arriba; no hay métodos C# nuevos o modificados en esta ampliación.

Reutilizar DatabaseOperationDiagnostics, WorkflowTerminationDiagnostic y proyecciones/fábricas existentes. No serializar excepciones, datos de proveedor ni contexto interno; no modificar el AppResponses global. Mantener GetPolicy/GetAsync/ResolveAsync compatibles cuando los contratos/consumidores históricos lo requieren y registrar la justificación LEG por miembro. Los helpers nuevos expresan finalidad en español. Cancelación se propaga.

Documentación/evidencias del incremento en Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/. Conservar antecedentes 374/417/418/421/428 y sus evidencias. Registrar commits finales por repo, comandos y resultados realmente ejecutados; apiErrorReview cubre exactamente ERR-01..08 con fuentes/pruebas/resultados/hash; codeReadabilityReview enlaza cada miembro/hash. Baseline por repo en ../evidencias/inspeccion-planificacion.json; revalidar el diff actual antes de publicar. No incluir configuraciones locales ajenas de la API.

No crear APIs, modelos de tabla, asignaciones, tareas ni reparaciones históricas. No retirar token/destino gestionado del GET. No ejecutar E2E sobre 271/1070/1071 ni documentos del actor. La preparación mutante live requiere autorización específica del entorno/fixtures y supervisión.

Continuación CI autorizada: el workflow usa github.token en checkout, no persiste credenciales y descarga las dependencias públicas sin el PAT configurado. En privado exige acceso de lectura y falla si es rechazado. Archivo adicional: .github/workflows/multirepo-backend-build.yml. Evidencia: ../14-CI-Github-Token.md y ../evidencias/ci-github-token/. Se conservan expresamente las obligaciones ERR/LEG/DOC enlazadas en este traspaso para los cambios C# previos; esta continuación no cambia C# ni el contrato API. No se crean worktrees ni se versionan secretos.

Entrega CI final verificada: HEAD da3a08ef5f3f0285bdb2c4971c6c5645f45d7ca0, PR 270, run 46165260374 success, merge 7d974af32c2d2b0ef6d9161fdf1964f758b6588e. Checkout usa acción propia fijada en 3e670f636a909b3b8d4bd28e87669dc5eca387aa; no guarda el token ni recorre el gitlink histórico. Normas ERR/LEG/DOC y evidencias indicadas arriba permanecen aplicables a la implementación revisada.
