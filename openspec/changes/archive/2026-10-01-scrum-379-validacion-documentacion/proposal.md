## Why

La documentación técnica archivada de SCRUM-379 no describía con precisión varias decisiones de la implementación y su prueba documental todavía apuntaba a SCRUM-378 y PlantUML. Se requiere un seguimiento gobernado que incorpore documentación fiel, diagramas trazables y validación automática sin reabrir ni modificar el cambio funcional archivado.

## What Changes

- Revisar controller, servicios, repositorios, modelos y DTOs de terminación Normal/Final en los seis repositorios involucrados.
- Actualizar alcance, casos de uso, contratos, inventario, riesgos y seis diagramas Mermaid de SCRUM-379.
- Sustituir la prueba documental obsoleta por un contrato explícito que valide diagramas requeridos, sintaxis soportada y símbolos compilados mediante reflexión.
- Integrar la prueba al gate documental existente de CI.
- Corregir la selección de manifiesto de CI para que una rama `SCRUM-<n>` use el cambio activo o archivado correspondiente antes del fallback global.
- No modificar lógica productiva ni contratos de aplicación.

## Capabilities

### New Capabilities

No aplica. Es un cambio de documentación, pruebas documentales y configuración CI; `.openspec.yaml` declara `skip_specs: true`.

### Modified Capabilities

No aplica. No cambia requisitos funcionales de `jira-scrum-379`.

## Impact

- `DocuArchiCore`: documentación de SCRUM-379, prueba estructural y workflows CI.
- `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models` y `MiApp.DTOs`: solo lectura y trazabilidad; no hay cambios de código.
- No code changes in executor repositories.
- Contexto aplicable: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
