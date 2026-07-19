# SCRUM-344 - Optimizacion del flujo Git/PR/Merge/Archive de opsxj

## Contexto

SCRUM-343 evidencio que un fix funcional pequeno puede tardar mas en cierre Git/GitHub que en implementacion y prueba E2E. El problema no fue falta de gobernanza, sino orden y granularidad del flujo.

## Objetivo

Reducir tiempos operativos de `opsxj` sin eliminar controles enterprise:

- `orchestrate:status` debe leer changes activos o archivados.
- `orchestrate:archive` no debe dejar duplicado active + archive.
- `orchestrate:publish` debe reportar repos sin diff como trazabilidad, sin PR vacio.
- `publish` y `archive` deben emitir resumen de tiempos por fase.

## Endpoint

No aplica endpoint HTTP. La superficie publica del cambio son comandos CLI:

```powershell
opsxj:orchestrate:status
opsxj:orchestrate:publish
opsxj:orchestrate:archive
```

## Alcance

Impacta solamente el repo coordinador:

```text
DocuArchiCore
Tools/jira-open/opsxj.ps1
Tools/jira-open/test-opsxj-orchestrate-*.ps1
openspec/changes/scrum-344-actualizacion-orchestador-fjujo/
```

No cambia APIs, DTOs, modelos, repositorios de negocio ni servicios satelite.
