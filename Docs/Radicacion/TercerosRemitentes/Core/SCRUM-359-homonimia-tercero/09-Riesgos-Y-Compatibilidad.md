# Riesgos Y Compatibilidad

## Compatibilidad

- Requests existentes sin confirmacion siguen funcionando.
- `data.Duplicidad` se mantiene para compatibilidad.
- Se agrega `data.Homonimia` como alias semantico para frontend.

## Riesgos Residuales

- Sin indice fisico normalizado, dos confirmaciones concurrentes pueden crear empresas equivalentes si llegan al mismo tiempo.
- La auditoria queda en logs estructurados; no se agrego tabla dedicada.
- La E2E live generica fue ejecutada contra API y base local real; el riesgo residual no es falta de E2E sino ausencia de un indice fisico normalizado que cierre ventanas de concurrencia.

## Mitigacion Recomendada

Agregar en una fase posterior una tabla de auditoria y, si el motor dinamico lo permite, una columna normalizada persistida o estrategia transaccional para reducir ventanas de concurrencia.
