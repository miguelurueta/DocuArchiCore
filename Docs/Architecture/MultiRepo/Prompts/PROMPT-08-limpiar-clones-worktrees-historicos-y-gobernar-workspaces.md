# Prompt 8 - Limpiar clones/worktrees historicos y gobernar workspaces

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior de flujo Git multi-repo.

Necesito crear un cambio OpenSpec para ordenar los clones/worktrees historicos y evitar que el workspace tenga carpetas ambiguas que confundan builds, diagnosticos y busquedas.

Contexto:

En el workspace existen carpetas tipo:

```text
DocuArchi.Api.scrum110
DocuArchi.Api.scrum111
DocuArchi.Api.scrum126-clean
MiApp.Services.scrum87
.tmp/opsxj
```

Esto puede confundir a Visual Studio, scripts, busquedas `rg`, developers nuevos y diagnosticos.

Objetivo:

Definir una politica de worktrees/clones gestionados y agregar validacion automatica.

Trabajo requerido:

1. Definir carpetas permitidas:
   - repos activos hermanos;
   - `.tmp/opsxj` o `.opsxj/worktrees` para worktrees gestionados;
   - nada mas salvo excepcion documentada.
2. Crear comando o regla:

```powershell
opsxj:workspace:doctor -- -CheckAmbiguousClones
```

3. Detectar carpetas que coincidan con:
   - `*.scrum*`;
   - `*.clean`;
   - `*.local`;
   - repos duplicados con mismo origin.
4. Reportar, no borrar automaticamente.
5. Agregar documentacion de limpieza segura.
6. Integrar warning en `workspace:doctor`.

Entregables OpenSpec:

- `proposal.md`: higiene de workspace.
- `design.md`: politica de carpetas, deteccion y no destruccion.
- `tasks.md`: implementacion y pruebas.
- `sync.md`: impacto por repo.
- specs:
  - doctor detecta clon ambiguo;
  - doctor no elimina carpetas;
  - doctor distingue repo activo vs worktree gestionado;
  - salida indica ruta y accion sugerida.

Restricciones:

- No ejecutar deletes automaticos.
- No tocar cambios no commiteados.
- No asumir que todos los clones historicos son basura.
````

