# Modelo de requerimientos

## Objetivo

Reanudar publicación sin perder el historial remoto de implementación.

## Actores

Operador técnico autorizado de OPSXJ y GitHub Actions.

## Precondiciones

Cambio OpenSpec, `orchestration-state.json`, repos configurados y autenticación GitHub disponibles.

| Requisito | Decisión |
|---|---|
| Reanudar | Leer estado antes de evaluar diff. |
| PR fusionado | Mantener `implementation_required`, SHA y fecha. |
| Dependencias | Esperar merge de predecesores antes de crear PR. |
| CI | Reintentar una sola vez por huella nueva de SHA. |
| Auto merge | Solo por bandera y checks exitosos. |
| Compatibilidad | Sin banderas conserva publish histórico. |

## Reglas

GitHub es fuente remota; `sync.md` se deriva del estado. Auto merge requiere bandera y checks exitosos.

## Flujo

Leer estado → reconciliar PR/checks → evaluar dependencias → persistir/proyectar → informar siguiente acción.

## Postcondiciones

El estado y `sync.md` representan la transición aplicada sin duplicar PR ni CI por la misma SHA.

## Criterios

PR merged conserva implementación; dependientes esperan; reintentos son idempotentes.

## Fuera De Alcance

No hay requisitos HTTP, tabla, DTO, modelo ni frontend de negocio.
