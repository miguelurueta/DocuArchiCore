# Riesgos Y Compatibilidad

| Riesgo | Estado | Mitigación |
|---|---|---|
| Login E2E puede fallar por fixture local | Mitigado | La ejecución final usó login real 200 en `5288`; el test conserva fallback JWT firmado. |
| `DapperCrudEngine` no soporta join en `TableName` | Mitigado | Lectura de radicado se ajustó a `rad_gestion AS r` sin join. |
| Errores MySQL exponían fragmento SQL `near` | Mitigado | Se reforzó sanitización en `ConsultaPreviaRadicadoErrorResponseFactory`. |
| Radicación temporal sin radicado destino | Pendiente | Rechazada como destino invalido hasta que exista tabla moderna soportada. |
| Relación E2E confirmada modifica tabla real | Mitigado | La prueba limpia la relación exacta insertada en `ra_entr_relacion_radicados`. |

Compatibilidad:

- No cambia endpoints SCRUM-350/351/352/353.
- No altera query/detalle/copiar datos.
- `ra.radicado.editar` se acepta como permiso equivalente para usuarios existentes.

