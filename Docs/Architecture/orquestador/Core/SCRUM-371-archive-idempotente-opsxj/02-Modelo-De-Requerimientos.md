# Modelo de requerimientos

## Objetivo

Hacer reanudable, verificable y medible el archive OPSXJ.

## Actores

Operador de CLI, GitHub Actions, GitHub Pull Requests y Jira.

## Precondiciones

Existe un cambio OpenSpec válido, un PR coordinador y credenciales disponibles
solo para las operaciones remotas que correspondan.

## Postcondiciones

La evidencia y métricas permanecen en el archive; Jira solo queda finalizado
después de la verificación remota.

## Reglas

No crear PR/worktree duplicado, no fusionar con CI no exitoso y no hacer push
directo a `main`.

## Flujo

Registrar evidencia, preparar archive, consultar PR/checks, fusionar bajo
autorización, verificar remoto y confirmar Jira.

## Criterios de aceptación

`-Resume` no revisa artefactos activos ya movidos; `-AutoMerge` con CI pendiente
no modifica GitHub ni Jira; status archivado incluye métricas.

## Fuera de alcance

API, frontend, Controller, Service, Repository, DTO, DI, base de datos y E2E de
negocio: `no_aplica`.
