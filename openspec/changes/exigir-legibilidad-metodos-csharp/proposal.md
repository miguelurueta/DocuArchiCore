## Why

Los artefactos de `opsxj:orchestrate:new` no exigen nombres de métodos descriptivos en español ni documentación XML útil. La revisión actual puede aprobar instrucciones sobre documentación sin inspeccionar los métodos implementados.

## What Changes

- Establecer reglas centrales de nombres y XML para métodos C# de producción nuevos o modificados, interfaces y constructores, incluidos los primarios.
- Transportar las reglas en propuesta, diseño, especificación, tareas y traspasos generados; conservar artefactos refinados existentes.
- Incorporar un validador Roslyn sobre el diff Git y evidencia de revisión semántica por miembro, con excepciones justificadas de compatibilidad.
- Exigir evidencia vigente antes de publicar cambios nuevos que adoptan la política; mantener los modos actuales del control arquitectónico.
- Añadir pruebas locales del generador, del análisis y de la integración de publicación.
- Extender `prompt-review` y su suite para exigir instrucciones LEG-01..08 en prompts que crean o modifican funciones C# de producción; no certificar implementación por un PASS textual.

## Capabilities

### New Capabilities

- `opsxj-code-readability`: reglas, análisis y evidencia verificable de legibilidad de métodos C# dentro del flujo OPSXJ.

### Modified Capabilities

Ninguna.

## Impact

- Repositorio afectado: DocuArchiCore, en `Tools/jira-open`, `openspec` y documentación del coordinador.
- Referencias previas: `openspec/context/OPSXJ_BACKEND_RULES.md`, `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` y `Tools/jira-open/README.md`.
- No code changes in executor repositories. Las futuras entregas a repos hermanos incluirán explícitamente la norma.
- Sin cambios de API ni contratos de error: ERR-01..08 no aplican a esta implementación de tooling.
- Identificador SCRUM pendiente de confirmación; no se inventa un ticket ni se publica en Jira.
