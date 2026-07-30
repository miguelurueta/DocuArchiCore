# Riesgos Y Compatibilidad

## Riesgos Residuales

| Riesgo | Estado | Mitigacion |
|---|---|---|
| No existe endpoint independiente de documentos dentro del controller Consulta Previa. | Observado | El detalle expone `PuedeVerDocumentos`; documentar endpoint documental cuando se implemente como capacidad propia. |
| Checks GitHub pueden quedar fallidos por job de deteccion en repos privados. | Operativo | Usar evidencia local y merge admin segun flujo OPSXJ si el PR esta mergeable. |
| E2E requiere ambiente local con API y datos reales. | Controlado | Mantener pruebas live bajo variables `RUN_*` y evidencia JSON. |

## Compatibilidad

- No hay breaking change de contrato.
- No se cambia ruta HTTP.
- No se cambia forma `AppResponses<T>`.
- No se cambia persistencia.
- Frontend React puede seguir usando los contratos entregados en SCRUM-350 a SCRUM-354.

## Rollback

SCRUM-355 no modifica runtime productivo. El rollback operativo consiste en revertir el commit de pruebas/documentacion/OpenSpec del repo `DocuArchiCore`.

Impacto del rollback:

- No cambia comportamiento de API.
- No cambia base de datos.
- No cambia DTOs, models, services ni repositories productivos.
- Se perderia la proteccion automatizada agregada para Consulta Previa.

Condicion para rollback:

- Solo aplicar si la suite focal bloquea falsos positivos demostrados o si el flujo OPSXJ requiere reconstruir el cambio con otra estrategia documental.

## Decision De Cierre

SCRUM-355 se considera cierre de calidad. Si una prueba falla por deuda real, se debe abrir correccion en el repo satelite correspondiente antes de publicar.
