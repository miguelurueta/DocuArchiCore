# SCRUM-304 - Resolver contexto tipologias externas

## Objetivo

Implementar un resolver de contexto para el endpoint de tipologias documentales, de forma que `RADICACION` y `WORKFLOW` no dependan exclusivamente de `IdTipoTramite` explicito.

El cambio cubre tramites que llegan por integracion, radicados externos, workflow dinamico, cache SII y expediente asociado. El contrato publico de respuesta se mantiene como `AppResponses<List<ResponseDropdownDto>>`.

## Contextos canonicos

- `PRODUCCION`
- `RADICACION`
- `WORKFLOW`
- `TRD_SERIE`
- `TRD_SUBSERIE`
- `MIGRACION`

No se aceptan nombres legacy como `radicacion-tramite` o `workflow-tramite` como fallback silencioso.

## Problema funcional

Hay tramites externos que no se registran en la plantilla de radicacion. En esos casos, pedir tipologias solo con `IdTipoTramite` deja al cliente sin datos o fuerza a enviar valores inventados.

El resolver debe usar datos disponibles del workflow, radicado externo o SII/cache para resolver el contexto real antes de consultar tipologias.

## Resultado esperado

- Compatibilidad total con SCRUM-303.
- Resolucion de `IdTipoTramite` desde workflow cuando exista tarea/ruta/nombre de ruta.
- Resolucion de `IdExpediente` desde radicado externo o cache SII.
- Fallback a `PRODUCCION` cuando se resuelve expediente.
- Error funcional trazable cuando no se puede resolver contexto.
- Acceso a datos estandarizado en `DapperCrudEngine + QueryOptions`.
- E2E viva con login real, API real y datos reales.

## Repos impactados

| Repo | Impacto |
|---|---|
| `DocuArchi.Api` | DI modular y verificacion del controller existente |
| `MiApp.DTOs` | Campos adicionales en request |
| `MiApp.Services` | Resolver de contexto, errores y logs |
| `MiApp.Repository` | Queries con `DapperCrudEngine + QueryOptions` |
| `DocuArchiCore` | OpenSpec, documentacion, pruebas/E2E y evidencia |
| `MiApp.Models` | Solo si aparece necesidad real de modelo compartido |

## Criterio de cierre

El cambio no se considera cerrado si solo queda documentado. Deben existir implementacion, pruebas focales, E2E viva, documentacion actualizada y revision `opsxj prompt-review` sin blockers.
