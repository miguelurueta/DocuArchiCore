# Documento Tecnico Frontend

## Impacto

SCRUM-292 no exige cambio visual directo. Si el frontend consume contexto historico, debe interpretar los nuevos metadatos de gobierno y calidad sin mostrar contenido sensible.

## Estados visuales recomendados

| `contextStatus` | Tratamiento UI | Mensaje esperado |
|---|---|---|
| `ready` | Indicador positivo | Contexto historico disponible. |
| `partial` | Warning | Contexto util pero incompleto. |
| `empty` | Estado vacio | No hay historicos compatibles. |
| `stale` | Warning fuerte | Contexto atrasado frente a fuente. |
| `failed` | Error controlado | No fue posible validar el contexto. |

## Scores

La UI puede mostrar scores como indicadores secundarios:

- `qualityScore`
- `completenessScore`
- `freshnessScore`
- `classificationConfidence`

No se debe bloquear al usuario solo por score bajo; el comportamiento debe depender del flujo funcional y del estado.

## Mala clasificacion

Si `possibleMisclassification = true`, la UI puede mostrar advertencia y listar `candidateTramites` sin modificar automaticamente el tramite fuente.

## Seguridad

La UI no debe mostrar:

- bytes documentales
- paths fisicos
- texto extraido completo
- SQL sensible
- tokens o connection strings

