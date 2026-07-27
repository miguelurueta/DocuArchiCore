# Riesgos Y Compatibilidad

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Fuente real de metadata difiere del prompt | Documentar tabla/columnas reales antes de codificar repository |
| Frontend usa nombres legacy como contrato estable | Exponer `nombreCanonico` y conservar `nombreCampo` solo como dato tecnico |
| Exposicion accidental de WebForms | Tests y E2E validan ausencia de controles legacy |
| E2E live sin ambiente | Registrar bloqueo tecnico, evidencia y plan de reejecucion |

## Compatibilidad

El endpoint es aditivo. No reemplaza APIs existentes de radicacion ni modifica contratos de registro, pendientes, terceros o validacion dinamica.

## Rollback

- Retirar llamada `builder.Services.AddConsultaPreviaRadicado(builder.Configuration)` en `DocuArchi.Api/Program.cs`.
- Revertir controller `Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`.
- Revertir DTOs, models, services, repository y extension method del modulo.
- Mantener documentacion como evidencia historica si el PR ya fue publicado; si no fue publicado, revertir carpeta `SCRUM-350-*`.
