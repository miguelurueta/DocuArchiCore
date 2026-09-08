# Riesgos Y Compatibilidad

## Compatibilidad

El cambio es aditivo. Consumidores actuales pueden ignorar `MaxLength` y `ValidaCapitalText`.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Frontend sigue parseando `TipoCampo` | Documentacion actualizada para usar `MaxLength` |
| Tipo no textual recibe limite inventado | `ResolveMaxLength` retorna `null` |
| Campo invisible aparece por metadata | Service mantiene filtro `Visible_Campo = 1` |
| Cambiar obligatoriedad existente | No se modifica `Obligatorio` |

## Decision

No se toca repository porque la metadata necesaria ya existe en `CAMPOS_PLANTILLA_VALIDACION_PQR`.

## Rollback

Rollback tecnico:

- Revertir las propiedades `MaxLength` y `ValidaCapitalText` del DTO.
- Revertir el mapeo en `MapCampo`.
- Revertir `ResolveMaxLength` si no queda usado por otro cambio.

Impacto del rollback: los consumidores actuales siguen funcionando, pero frontend pierde metadata normalizada y volveria a depender de reglas locales o de `TipoCampo`.
