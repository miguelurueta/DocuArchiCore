## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Doble click o doble POST | Update condicionado por `estado = 0`; segunda llamada debe fallar |
| Estado local frontend desactualizado | Error funcional y recomendacion de refrescar estado activo |
| Usuario intenta mutar registro ajeno | Validacion de usuario radicador relacionado y filtro de update |
| Cambio concurrente entre consulta y update | Validacion `rowsAffected == 1` |
| Exposicion de detalles tecnicos | Sanitizacion de errores |

## Compatibilidad

- No modifica contratos de listado, estado activo ni contador.
- No exige `id_tarea_workflow`.
- No borra documentos.
- No borra gabinete.
- No crea workflow.
- No consume ASMX ni WebForms.
- No usa Session legacy.
- No introduce SQL concatenado.
