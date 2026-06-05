# Prompt 3 - Integrar `workspace:guard` en `orchestrate:publish` y CI

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior responsable del flujo Jira/OpenSpec/GitHub de DocuArchi.

Necesito crear un cambio OpenSpec para integrar `opsxj:workspace:guard` al flujo de publicacion y CI, evitando que PRs nuevos introduzcan deuda multi-repo.

Contexto:

- El equipo conserva multi-repo.
- `opsxj:orchestrate:new` crea/refina cambios.
- `opsxj:orchestrate:publish` publica PRs.
- `opsxj:orchestrate:archive` archiva cambios luego del merge.
- `workspace:guard` valida reglas arquitectonicas.

Objetivo:

Agregar gates automaticos sin romper el trabajo existente:

1. `orchestrate:new` puede ejecutar guard en modo advisory.
2. `orchestrate:publish` debe ejecutar guard en modo strict para archivos cambiados.
3. `orchestrate:archive` debe validar que no se archive deuda nueva.
4. CI debe ejecutar guard en modo strict.

Comportamiento esperado:

`orchestrate:new`:

- carga `repo-catalog.json`;
- detecta repos impactados;
- si hay workspace local disponible, ejecuta `workspace:guard --Mode advisory`;
- registra resultado en logs OpenSpec;
- no bloquea por deuda historica.

`orchestrate:publish`:

- ejecuta `workspace:guard --Mode strict --ChangedOnly`;
- si falla, no publica PR;
- el mensaje debe indicar archivo, regla y correccion esperada.

`orchestrate:archive`:

- ejecuta `workspace:guard --Mode strict`;
- no archiva si se detecta deuda nueva no mergeada/corregida.

CI:

- agrega job para:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
```

- debe usar checkout multi-repo o, si no esta disponible, ejecutar al menos reglas sobre el repo coordinador y catalogo.

Entregables OpenSpec:

- `proposal.md`: justificar guard como gate de publicacion.
- `design.md`: definir puntos de integracion, modos, compatibilidad y errores.
- `tasks.md`: modificar `opsxj.ps1`, `package.json`, README y CI.
- `sync.md`: impacto por repo.
- specs:
  - publish bloquea `Compile Include` nuevo;
  - publish permite deuda historica en baseline;
  - archive falla si guard strict detecta deuda nueva;
  - CI ejecuta guard strict;
  - errores quedan en log del issue.

Riesgos:

- No bloquear todos los tickets por deuda historica.
- No exigir que todo el workspace este clonado para tickets de solo documentacion.
- No duplicar logica entre CI y `opsxj`; ambos deben consumir el mismo guard.
````

