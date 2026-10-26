# Actualización de prompts existentes en Jira — 2026-10-24

Actualización ejecutada con `opsxj:jira-batch update`, `apply` y `verify`. Ambos planes terminaron con `verified: true`; la verificación posterior devolvió `ok: true` y `differences: []`.

| Prompt | Ticket | Plan de actualización | SHA256 del archivo publicado |
|---|---|---|---|
| [06-BE — Formalización](../../Implementacion/BackEnd/06-BE-confirmacion-formalizacion.md) | [SCRUM-478](https://contasoftcompany.atlassian.net/browse/SCRUM-478) | `064da029-f9fd-4525-afd8-c6248be9e630` | `89E7950837E3A2F7E36AD070F76513D593C871BCD24448984BE7CAA5AAD1A2E0` |
| [13-BE — Verificación integrada](../../Implementacion/BackEnd/13-BE-verificacion-integrada-entrega.md) | [SCRUM-483](https://contasoftcompany.atlassian.net/browse/SCRUM-483) | `1db1f0f2-3793-4053-8a5e-931cc283b349` | `110D580FEEAD6AAD8CC00CA42E3BB6CC4719ED7563E0C011639BF0EDC3AB5B3F` |

Se actualizó la descripción de los tickets existentes, conservando las rutas publicadas. No se crearon tickets ni se solicitaron cambios de sprint, estado, responsable o vínculos. El inventario original conserva los hashes de su publicación inicial.

BE-14 (reversión) fue actualizado localmente y BE-16 (integración histórica) fue creado en su propia carpeta; ambos siguen sin ticket publicado en este corte. Las referencias entre prompts son obligaciones de implementación, no evidencia de que los consumidores ya estén implementados.

Los cuatro backend (06, 13, 14 y 16) pasaron `prompt-review` con cero blockers, major y minor; cada uno conserva un info de revisión manual. Reportes y hashes están en las carpetas Revision de cada paquete. No se ejecutaron pruebas runtime, CI ni workflows; el cumplimiento de ERR-01 a ERR-08 requiere las evidencias de implementación exigidas en los prompts.
