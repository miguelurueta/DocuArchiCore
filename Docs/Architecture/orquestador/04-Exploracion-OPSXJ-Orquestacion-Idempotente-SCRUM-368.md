# Exploracion arquitectonica - Orquestacion OPSXJ idempotente

## Contexto y objetivo

SCRUM-368 confirmo que el codigo multi-repo puede integrarse correctamente, pero el flujo operativo depende de memoria de conversacion, cambios manuales de estado y evidencia local. El objetivo es reducir el tiempo operativo de cambios multi-repo sin migrar los repositorios a un monorepo.

Esta exploracion es documental; no implementa cambios de tooling.

## Evidencia observada en SCRUM-368

| Medicion | Resultado observado | Lectura arquitectonica |
|---|---:|---|
| Analisis/OpenSpec | 2 h 55 min | El plan y el grafo se reconstruyen manualmente antes de empezar a integrar. |
| Implementacion e integracion | 46 min | DTOs -> Services -> API -> Core fue correcto, pero el agente tuvo que relanzar CI y promover PRs manualmente. |
| CI completo | 4 min 21 s promedio | El build no es el cuello de botella principal. |
| PRs satelite | 11 min 42 s promedio | Incluye espera de dependencias y acciones humanas. |
| Evidencia y cierre administrativo | 23 min 38 s | La evidencia se registro fuera del PR y requirio un PR adicional de gobernanza. |
| Archive | 17 min 18 s | El primer archive creo el PR correctamente; el reintento `-AutoMerge` fallo porque el cambio ya no estaba activo en el worktree. |

## Estado actual de los comandos

| Comando | Responsabilidad actual | Fortaleza | Brecha confirmada |
|---|---|---|---|
| `orchestrate:new` | Crea cambio, PR coordinador y `sync.md`. | Detecta repos y prepara el coordinador. | No persiste el grafo, SHA, CI, PR ni estado de cada nodo como fuente de verdad. |
| `orchestrate:publish` | Detecta diffs y crea/reutiliza PRs. | Valida dependencias antes de publicar. | Si se reintenta despues de un merge, ausencia de diff puede reclasificar una implementacion real como `traceability_only`. |
| `orchestrate:status` | Calcula estado desde Markdown, GitHub y evidencia. | Entrega una siguiente accion. | Hace consultas remotas repetidas y no dispone de un historial durable de duraciones ni de estados de reintento. |
| `validation:evidence` | Guarda checks de build/API. | Valida issue, tipo, scope y SHA. | Escribe en `Tools/jira-open/.opsxj/reports`, una ubicacion local/ignorada que no acompana necesariamente el PR ni el worktree de archive. |
| `orchestrate:archive` | Crea worktree, sincroniza specs y abre PR de archive. | Verifica remoto antes de Jira Done. | En un reintento con archive ya preparado ejecuta primero gates que esperan el cambio activo; por ello no llega a reutilizar el archive existente. |

## Diagnostico

El problema no es multi-repo por si mismo. El problema es que el estado operacional vive repartido entre `design.md`, `sync.md`, GitHub, archivos locales ignorados y memoria del operador.

```text
Estado actual
Markdown + GitHub + logs locales + operador
                 |
                 v
        decisiones manuales/reintentos fragiles

Estado objetivo
orchestration-state.json versionado
                 |
                 +--> sync.md (vista humana)
                 +--> status (vista operativa)
                 +--> publish --resume
                 +--> archive --resume
                 +--> metricas historicas
```

## Arquitectura objetivo

Agregar al cambio OpenSpec una fuente de verdad versionada:

`openspec/changes/<change>/orchestration-state.json`

Campos minimos:

```json
{
  "schemaVersion": "1.0",
  "issueKey": "SCRUM-000",
  "changeName": "...",
  "phase": "planning|publishing|integrating|archiving|completed|blocked",
  "repos": [
    {
      "name": "MiApp.Services",
      "impactType": "implementation_required",
      "dependsOn": ["MiApp.DTOs"],
      "branch": "...",
      "pr": { "url": "", "number": 0, "state": "planned" },
      "validation": { "mode": "repo_build", "runId": "", "conclusion": "pending" },
      "merge": { "sha": "", "mergedAtUtc": "" }
    }
  ],
  "archive": { "state": "not_started", "prUrl": "", "commitSha": "" }
}
```

`sync.md` conserva su valor de trazabilidad humana, pero se actualiza desde este estado y no se usa como maquina de estados primaria.

## Decisiones recomendadas

1. No migrar a monorepo como respuesta inmediata. Primero automatizar el grafo y los reintentos; el build promedio ya es bajo.
2. Mantener merge automatico solo bajo una bandera explicita (`-AutoMerge` o `-Finalize`) y despues de checks exitosos verificables.
3. Guardar evidencia y metricas junto al cambio OpenSpec, no solo en `.opsxj/reports`.
4. Hacer que `publish` y `archive` sean reanudables: ejecutar dos veces debe devolver el mismo estado o avanzar, nunca reclasificar ni crear PR duplicado.
5. Registrar mediciones por fase en el archive para medir reduccion real de tiempos.

## Backlog propuesto

| Orden | Entregable | Dependencia | Resultado esperado |
|---:|---|---|---|
| 1 | Estado persistido y plantillas de grafo en `orchestrate:new` | Ninguna | Plan reproducible antes de crear PRs. |
| 2 | `publish --resume` y reconciliacion con GitHub | 1 | PRs dependientes se reanudan sin perder clasificacion. |
| 3 | Evidencia versionada, estado rapido y concurrencia CI | 1, 2 | Menos operaciones manuales y medicion durable. |
| 4 | `archive --resume` / `-AutoMerge` idempotente | 1, 3 | Archive, merge y Jira Done sin fallback manual. |

## Criterios de exito

- Un cambio con DTOs -> Services -> API -> Core puede reanudarse despues de cualquier interrupcion.
- Ningun repo fusionado pasa a `traceability_only` por ausencia de diff posterior.
- Un archive preparado puede finalizarse sin requerir artefactos activos.
- La transicion Jira ocurre solo despues de verificar archive remoto en `main`.
- Cada archive conserva `flow-metrics.json` con tiempos de planificacion, CI, espera, merges, evidencia y cierre.
- Objetivo inicial: reducir el tiempo operativo de 46 minutos a 15-20 minutos y el cierre a menos de 10 minutos.

## Archivos y puntos de extension

| Archivo | Punto de extension |
|---|---|
| `Tools/jira-open/opsxj.ps1` | `Invoke-OrchestrateNew`, `Invoke-OrchestratePublish`, `Invoke-OrchestrateStatus`, `Invoke-ValidationEvidence`, `Invoke-OrchestrateArchive`. |
| `Tools/jira-open/ci-pr-validation.ps1` | Exponer metadata de validacion y tests focales requeridos. |
| `.github/workflows/reusable-multirepo-backend-build.yml` | Concurrencia por PR/cambio, reporte de CI y tests focales. |
| `Tools/jira-open/test-opsxj-*.ps1` | Cobertura de reintentos, reconciliacion remota, evidencia y archive idempotente. |

## Documentos relacionados

- `PROMPT-05-CORREGIR-CIERRE-ARCHIVE-OPSXJ-CONSISTENCIA-REMOTA.md`
- `PROMPT-06-CORREGIR-PUBLISH-COMPOSICION-MULTIREPO-EVIDENCIA.md`
- `PROMPT-07-ESTADO-PERSISTIDO-ORCHESTRATE-NEW.md`
- `PROMPT-08-PUBLISH-RESUME-Y-RECONCILIACION-REMOTA.md`
- `PROMPT-09-ARCHIVE-IDEMPOTENTE-EVIDENCIA-Y-METRICAS.md`
