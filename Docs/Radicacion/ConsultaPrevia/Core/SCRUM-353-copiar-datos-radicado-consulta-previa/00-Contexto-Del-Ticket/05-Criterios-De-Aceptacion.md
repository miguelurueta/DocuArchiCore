# Criterios De Aceptacion

## Criterios adicionales SCRUM-391

- Un `remitente` externo válido retorna `rol`, `tipo`, `id` y `nombreCampoIdDestino` permitidos.
- Un `destinatario` interno solo retorna referencia si su usuario está activo.
- IDs nulos, cero, inexistentes o inactivos conservan el campo visible de SCRUM-353 y omiten la referencia.
- No hay cambio de códigos HTTP, autorización, detalle, persistencia ni comportamiento de campos no especiales.

| Criterio | Estado | Evidencia |
|---|---|---|
| Existe `POST /api/radicacion/consulta-previa/copiar-datos` | Cumple | Controller actualizado. |
| Retorna `AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>` | Cumple | Build y pruebas focales. |
| No guarda automaticamente | Cumple | E2E compara detalle antes/despues sin mutacion de negocio. |
| Entrega campos mapeados y no mapeados | Cumple | E2E: 14 mapeados, 3 no mapeados. |
| Informa sobrescritura | Cumple | E2E: `requiereConfirmacionSobrescritura=true`, campo `remitente`. |
| Usa claims y `[Authorize]` | Cumple | Controller reutiliza seguridad del modulo. |
| No arrastra WebForms legacy | Cumple | E2E valida ausencia de `Button_`, `Hidden_`, `FindControl`, `UpdatePanel`, `__doPostBack`. |
| E2E real con datos | Cumple | `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-2026-07-29T16-54-58-366Z.json`. |

