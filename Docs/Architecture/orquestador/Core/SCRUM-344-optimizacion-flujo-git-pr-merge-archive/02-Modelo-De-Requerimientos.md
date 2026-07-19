# Modelo De Requerimientos

## Objetivo

Optimizar el flujo enterprise del orquestador `opsxj` para reducir tiempos de Git/PR/Merge/Archive sin bajar controles de OpenSpec, Jira, GitHub, CI ni documentacion.

## Actores

- Agente principal Codex que ejecuta `opsxj`.
- Desarrollador que revisa estado, PRs y evidencia.
- GitHub Actions como validador CI.
- Jira como sistema de trazabilidad.
- OpenSpec como fuente de cambio/spec/archive.

## Precondiciones

- El repo coordinador es `DocuArchiCore`.
- El change OpenSpec existe o existe archivado.
- Git, GitHub CLI y OpenSpec estan disponibles.
- Los repos afectados estan definidos por `sync.md`.

## Postcondiciones

- `orchestrate:status` reporta activo, archivado o no iniciado.
- `orchestrate:archive` no deja duplicado active + archive.
- `orchestrate:publish` no genera PR vacio para repos sin diff.
- `Timing summary` queda visible en publish/archive.

## Reglas

- No eliminar gates enterprise.
- No crear PR satelite cuando no hay diff real.
- Restaurar privacidad si se usa ventana temporal public/private.
- Mantener cleanup final de worktrees, metadata, logs y locks.

## Flujo

1. Resolver issue/change.
2. Buscar change activo.
3. Si no existe, buscar archive.
4. Ejecutar validaciones o reporte.
5. Publicar/archivar segun flujo.
6. Emitir timing.

## Criterios

- Tests focales de status y archive pasan.
- OpenSpec validate pasa.
- docs-review pasa.
- El fallo historico de publish queda diagnosticado si no se corrige en esta iteracion.

## Fuera De Alcance

- APIs HTTP.
- DTOs de negocio.
- Modelos de base de datos.
- Frontend.
- Reescritura completa del orquestador.
