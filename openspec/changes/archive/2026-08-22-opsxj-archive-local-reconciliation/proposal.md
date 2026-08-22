## Why

Un archive que ya fue integrado y confirmado en remoto puede dejar en la estación coordinadora el worktree temporal y el checkout de la rama anterior. Esa desincronización hace que OpenSpec local muestre el cambio archivado como activo y deja una recuperación manual innecesaria tras un resultado exitoso.

## What Changes

- Añadir una reconciliación local al resultado exitoso de `opsxj:orchestrate:archive`, incluso cuando la reanudación detecta que el archive ya existe en `origin/main`.
- Eliminar únicamente el worktree temporal administrado por ese archive y su metadato asociado cuando ambos estén limpios y puedan validarse de forma segura.
- Devolver el checkout coordinador a la rama base configurada (normalmente `main`) sin sobrescribir cambios locales ni referencias divergentes.
- Exponer un estado de reconciliación local pendiente, con su causa, cuando las salvaguardas impidan limpiar o cambiar de rama.
- Cubrir los caminos de archive normal y de reanudación con pruebas automatizadas y documentación operativa.

## Capabilities

### New Capabilities

- Ninguna.

### Modified Capabilities

- `opsxj-archive-validation`: un archive integrado y confirmado también debe reconciliar de forma segura los recursos locales administrados por el flujo.

## Impact

- Repositorio afectado: `DocuArchiCore` (coordinador OPSXJ).
- Código afectado: `Tools/jira-open/opsxj.ps1`, sus pruebas de archive y documentación operativa.
- No hay cambios de código en repositorios ejecutores ni cambios de API, DTO, modelos o servicios.
- No se requieren dependencias nuevas. El comportamiento conserva las restricciones de `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
