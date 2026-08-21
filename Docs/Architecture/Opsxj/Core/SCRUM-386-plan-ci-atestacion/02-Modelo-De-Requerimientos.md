# Modelo de requerimientos

## Objetivo

Determinar los checks exactos de una unidad funcional y distinguirla de la
evidencia posterior reutilizable.

## Actores

- GitHub Actions ejecuta el detector y los perfiles.
- Mantenedor de plataforma revisa el gate y la atestación.
- Prompt 15 consumirá la evidencia para su gate remoto.

## Precondiciones

- Base y head son SHA de 40 caracteres verificables.
- Existe un `build-manifest.json` conforme al catálogo de siete repositorios.
- El token de CI puede leer los repositorios y artefactos necesarios.

## Postcondiciones

- Se publica un plan `ready` o un bloqueo visible y explicable.
- Una validación exitosa emite una atestación `origin=remote` inmutable.

## Reglas

- PR usa SHA explícitos de base/head; no usa un rango de push.
- Backend, OPSXJ, Node y documentación forman unión de perfiles.
- Evidencia posterior sólo reutiliza atestación compatible y allowlisted.
- Capacidad, secreto, SHA o manifiesto faltante permanece `blocked`.

## Flujo

Resolver evento → calcular diff → clasificar plan → buscar atestación →
reutilizar gate ligero o ejecutar perfiles → publicar evidencia remota.

El cambio incluye `openspec/changes/scrum-386-plan-ci-atestacion/build-manifest.json`.
Su SHA coordinador es el commit funcional de implementación; los commits
posteriores sólo contienen planificación, documentación y evidencia.

## Criterios

El plan contiene identidad, digest, perfiles, checks, razones y allowlist. La
atestación contiene run ID, conclusión, comandos y heads materializados.

## Fuera De Alcance

No activa branch protection administrativa ni implementa el gate consumidor de
Prompt 15; tampoco crea API, UI, datos o cambios satélite.
