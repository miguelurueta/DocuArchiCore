# SCRUM-387 — validation-gate y archive sin reconstrucción redundante

## Propósito

El check `Immutable validation gate` decide si el `HEAD` actual conserva una
atestación remota válida de la unidad funcional que pretende fusionar. El check
no compila, no publica artefactos y no ejecuta merge: sólo verifica evidencia
inmutable y entrega un código y una acción correctiva.

## Objetivo

Impedir que una PR de tooling o archive se fusione sin una atestación remota
compatible con la unidad funcional que realmente se validó.

## Repos

`DocuArchiCore` es el único repositorio con implementación. Los repositorios
satélite se mantienen como trazabilidad y no contienen cambios de este SCRUM.

## Endpoint

No aplica: no se crea ni modifica un endpoint HTTP, contrato JSON o integración
de frontend.

## Alcance

| Repositorio | Cambio | Motivo |
|---|---|---|
| `DocuArchiCore` | Sí | Workflow, tooling OPSXJ, tests y documentación. |
| `DocuArchi.Api`, DTOs, Models, Services, Repository | No | No cambia contrato HTTP, dominio, persistencia ni DI. |

El arreglo local de `launchSettings.json` que permite iniciar Swagger no forma
parte de este ticket ni de esta rama: se dejó sin commit en el checkout de API
que lo originó.

## Resultado

- Los PR funcionales producen una atestación remota de esquema 2.
- Los commits posteriores permitidos pueden reutilizarla sin reconstruir.
- Un archivo funcional posterior, falta de evidencia, run pendiente/fallido o
  contrato diferente bloquea el merge de forma visible.
- El archive conserva un único commit con su estado y evidencia operacional.
