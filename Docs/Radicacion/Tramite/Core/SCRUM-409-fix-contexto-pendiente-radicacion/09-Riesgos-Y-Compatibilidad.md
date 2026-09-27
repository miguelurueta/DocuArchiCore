# Riesgos Y Compatibilidad

| Riesgo | Mitigacion |
|---|---|
| Datos historicos con `tipo_plantilla_radicado` no canonico. | El campo retorna null; no inventa direccion desde plantilla default. |
| Frontend aun espera solo `IdTipoTramite`. | Cambio aditivo; campos existentes se mantienen. |
| Ambientes sin activo estado 0. | E2E valida contrato base y omite certificacion BD si no hay activo. |
| Diferencia PascalCase/camelCase. | Documentacion mantiene tolerancia de adaptador. |

No hay cambio de esquema, no hay mutacion de estados y no hay consumo interno de Tipologias V2.
