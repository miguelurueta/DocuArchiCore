# SCRUM-215 - ADR DeleteOverridePolicy

## Decision

Crear `IDeleteOverridePolicy` como punto unico para decidir overrides de eliminacion documental.

## Contexto

Antes de SCRUM-239 algunas reglas contenian directamente la decision de permiso master. Eso hacia dificil auditar que reglas eran realmente anulables y aumentaba el riesgo de que un permiso master se interpretara como bypass global.

## Consecuencias

- Las reglas overrideables consultan una politica comun.
- La politica aplica default deny.
- `DELETE_WORKFLOW_BLOCKED` queda protegido como `NeverOverride`.
- Los permisos por gabinete se siguen resolviendo por provider existente, sin SQL manual nuevo.
- El API solo registra DI; no cambia contrato HTTP.

## Alternativas descartadas

| Alternativa | Motivo de descarte |
|---|---|
| Mantener permisos en cada regla | Duplica politica y dificulta auditoria. |
| Convertir ownership y gabinete a override policy | Mezcla autorizacion base con excepciones de negocio. |
| Permitir override workflow con master | Riesgo alto de inconsistencia funcional en tareas workflow. |

