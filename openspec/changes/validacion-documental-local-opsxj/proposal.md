## Why

La documentación ya se construye durante el flujo, pero su revisión general comprueba principalmente archivos y secciones. Hace falta validar localmente su correspondencia estructural con el código al terminar, sin añadir trabajo a CI.

## What Changes

- Ampliar docs-review con un contrato local explícito de alcance, diagramas requeridos, inventario y casos de uso.
- Reutilizar Mermaid y el enfoque Roslyn existente para comprobar símbolos, propietarios, sobrecargas, parámetros, retornos, propiedades e interfaces.
- Registrar evidencia local vigente por hashes; reutilizar resultados solo cuando no cambian sus entradas.
- Incorporar la tarea de cierre a orchestrate:new y exigir resultado local antes de publicar cambios que adoptan la política.
- Mantener CI, lógica de aplicación y documentación de SCRUM históricos intactos.

## Capabilities

### New Capabilities

- `opsxj-local-documentation`: comprobación local final de documentación contra fuentes explícitas y evidencia vigente antes de publicar.

### Modified Capabilities

Ninguna.

## Impact

- Repositorio: DocuArchiCore; tooling, pruebas y documentación propia.
- Referencias: Tools/documentation-tests, pruebas Roslyn documentales SCRUM-472, estándar backend-architecture-review y openspec/context/OPSXJ_BACKEND_RULES.md.
- No code changes in executor repositories. Sin cambios de API: ERR-01..08 no aplican a esta implementación.
- SCRUM de gobernanza no asignado; documentación en carpeta propia SCRUM-PENDIENTE-Validacion-Documental-Local. SCRUM-452 está archivado y no se reutiliza.
