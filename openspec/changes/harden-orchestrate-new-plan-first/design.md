## Context

Este cambio modifica el coordinador PowerShell `Tools/jira-open/opsxj.ps1`; no modifica código en los repositorios ejecutores. El flujo actual carga Jira dos veces, permite que `Write-ChangeArtifacts` cree contenido genérico y admite una estrategia PR `pending` antes de `Ensure-GitHubPullRequest`.

## Context Reference

- `openspec/context/multi-repo-context.md`: el cambio se ejecuta desde `DocuArchiCore`, pero la matriz gobierna repositorios satélite y sus dependencias.
- `openspec/context/OPSXJ_BACKEND_RULES.md`: se conservan las restricciones de repositorio, arquitectura, manejo seguro de errores y pruebas del tooling.
- Los repositorios satélite no reciben cambios de código en este cambio; Jira, Git y GitHub son las integraciones externas afectadas.

## Goals / Non-Goals

**Goals:**

- Rechazar antes de efectos externos un ticket que no sea un plan de ejecución completo.
- Eliminar lecturas y resoluciones duplicadas dentro de una misma invocación.
- Reutilizar reglas de composición, dependencia, estado, guardas y reintentos existentes mediante una única frontera de validación.
- Mantener reintentos seguros cuando ya existe estado, branch o PR.

**Non-Goals:**

- No cambiar contratos de API, código de negocio, repositorios satélite ni el flujo de implementación de Prompt 10.
- No introducir una base de datos, lock distribuido, transacción SQL, outbox o compensación destructiva de ramas/commits.
- No reemplazar `orchestrate:publish` ni eliminar sus gates de composición, revisión arquitectónica y validación.
- No ejecutar ni publicar `opsxj:orchestrate:new` contra Jira real durante esta implementación.

## Decisions

### 1. Plan validado antes de toda publicación

`Invoke-OrchestrateNew` construirá un único plan desde el snapshot Jira ya cargado. El plan contendrá: repositorios e impacto, composición PR, filas de PR, dependencias y conflictos read-only. Antes de crear `openspec/changes/<change>`, deberá verificar:

- sección de implementación explícita;
- estrategia PR, final integration y full reconstruct sin `pending`;
- filas de PR válidas para todos los repositorios `implementation_required`;
- compatibilidad entre repositorios, dependencias y topología;
- workspace guard estricto;
- prerequisitos y acceso GitHub para el repositorio coordinador.

La alternativa de conservar la inicialización `pending` fue descartada: es incompatible con que el mismo comando cree commit, PR y transiciones Jira.

### 2. Una única frontera de análisis

Se introducirá una representación interna de plan y funciones puras de lectura/validación. `Resolve-ImpactReposForIssue`, `Resolve-OrchestratedImpactTypes`, `Get-OrchestrationDependenciesFromPlan`, `Write-ChangeArtifacts` y la creación de estado consumirán ese resultado; no volverán a recuperar Jira ni a recomputar impacto desde configuración o heurísticas.

Las heurísticas existentes se conservarán exclusivamente para diagnóstico cuando falte el plan y nunca decidirán una publicación. El parser de `Implementación por repositorio` ya presente en el árbol de trabajo se integrará en esta frontera, no como una segunda fuente de verdad.

### 3. Reutilizar, no duplicar, el gate de composición

La semántica hoy contenida en `Assert-PrCompositionStrategy` se extraerá a un validador reutilizable sobre composición y entradas del plan. `orchestrate:new` lo invocará antes de escribir; `publish` y `archive` lo seguirán invocando contra los artefactos persistidos para proteger cambios posteriores.

Esta doble ejecución es defensa contra cambios entre fases, no duplicación de reglas: habrá una sola implementación de las reglas y dos puntos de control con responsabilidades distintas.

### 4. Materialización semántica y estado recuperable

Sólo un plan aprobado permite crear artefactos. `proposal.md`, `design.md`, `tasks.md`, `spec.md` y `sync.md` se derivarán de su alcance, impacto y estrategia; la descripción Jira quedará como referencia, no como sustituto de especificación.

El estado atómico existente se conserva. Después de persistirlo, Git/GitHub seguirán siendo operaciones idempotentes: la rama y el PR existente se reutilizan. Ante fallo de push o PR, no se revierte automáticamente un commit o rama, porque podría destruir trabajo recuperable; tampoco se cambia Jira ni se comenta hasta contar con PR verificable.

### 5. Guardas e integraciones en su capa correcta

El workspace guard existente se invocará como `strict` y `required` antes de materializar/publicar. Los retries y timeouts permanecen en los adapters Jira/GitHub; se agregará una verificación de acceso del repositorio con el cliente GitHub existente antes de crear el commit. No se trasladan estas protecciones al dominio, a repositories de negocio ni a una base de datos.

## Risks / Trade-offs

- [Cambio incompatible para tickets incompletos] → devolver un error `BLOCKED` accionable y actualizar el contrato de prompt/ticket.
- [Permisos GitHub pueden cambiar entre preflight y push] → conservar checkpoints idempotentes y no mutar Jira antes de PR verificable.
- [Jira ADF puede perder formato Markdown] → probar tanto entrada ADF normalizada como texto Markdown y no aceptar una detección ambigua.
- [Guard estricto revela deuda histórica] → reutilizar el baseline versionado; sólo nuevas violaciones bloquean.
- [Cambios locales existentes] → limitar los parches a archivos de tooling/OpenSpec y no tocar documentos de Radicación ajenos.

## Migration Plan

1. Implementar y validar con fixtures locales, sin Jira ni GitHub reales.
2. Ejecutar la suite completa de tooling y el workflow CI equivalente.
3. Probar un ticket incompleto: debe bloquear sin crear cambio ni efectos externos.
4. Probar un ticket completo en entorno controlado con adaptadores simulados.
5. Tras revisión humana, usar el comando endurecido con un Jira real; si falla publicación, reanudar desde el estado persistido, nunca borrar automáticamente commit o branch.
