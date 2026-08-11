# Modelo de requerimientos

## Objetivo

Reducir la reconstrucción manual del contexto OPSXJ al guardar el estado de orquestación en el cambio OpenSpec.

## Actores

- Operador de `opsxj`.
- Revisor de OpenSpec y de PR.

## Precondiciones

- Issue Jira válido.
- Cambio OpenSpec con `design.md` y `sync.md`.
- PR Plan explícito o plantilla declarada.

## Postcondiciones

- Existe estado JSON `1.0` válido.
- `sync.md` representa el mismo grafo.

## Reglas

- PR Plan prevalece sobre orden de carpetas o repos.
- Plantilla solo aplica si no hay dependencias explícitas.
- JSON inválido bloquea sin proyectar cambios.

## Flujo

1. Leer Jira y artefactos del cambio.
2. Validar estado existente o construirlo.
3. Proyectar `sync.md`.
4. Confirmar sólo los artefactos del cambio.

## Criterios de aceptación

- Reintento no duplica PR ni nodos.
- DTOs → Services → API → Core queda explícito cuando se declara la plantilla.
- Conflictos, repos fuera del alcance y JSON inválido entregan código seguro y siguiente acción antes de crear el PR coordinador.

## Fuera De Alcance

No incluye API HTTP, UI, bases de datos ni cambios en repos satélite.
