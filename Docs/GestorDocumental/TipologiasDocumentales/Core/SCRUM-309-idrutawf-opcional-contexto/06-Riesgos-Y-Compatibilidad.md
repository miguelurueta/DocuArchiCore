# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia la ruta HTTP.
- No cambia el response exitoso.
- No rompe el flujo directo con `idTipoTramite`.
- Frontend puede seguir enviando `idRutaWf` si ya lo tiene, pero deja de ser obligatorio.

## Riesgos Controlados

| Riesgo | Control |
|---|---|
| Frontend envia ruta incorrecta | Error `TIPDOC-WF-ROUTE-MISMATCH` |
| Tarea workflow sin ruta | Error `TIPDOC-WF-ROUTE-NOT-RESOLVED` |
| Consulta dinamica insegura | Mantener validacion de identificadores en `DynamicTableQueryOptions` |
| Regresion del flujo directo | Prueba que confirma que no consulta ruta por tarea cuando existe `idTipoTramite` |
| Deuda por SQL manual | Nueva consulta implementada con `DapperCrudEngine + QueryOptions` |

## Decision Arquitectonica

La ruta workflow no debe venir obligatoriamente desde frontend porque no es un dato confiable de UI. El backend posee la relacion oficial entre tarea y ruta en `INICIO_TAREAS_WORKFLOW`; por eso esa tabla es la fuente de verdad.
