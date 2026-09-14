# Contrato API

`GET /api/instrumentos-archivisticos/{idInstrumento}/retencion?idSerie={int}&idSubSerie={int?}&fechaBase={yyyy-MM-dd}` devuelve `AppResponses<InstrumentoArchivisticoRetencionDto>`. `fechaBase` es obligatoria y estricta para esta consulta; no representa autorización para que el frontend defina la fecha oficial al crear un expediente.

Estados documentados: 200, 400, 401, 403, 404, 422 y 500. El `requestId` se devuelve en `meta.RequestId` y `X-Correlation-ID`.

No hay body de entrada. DTO de salida: `InstrumentoArchivisticoRetencionDto`; sus propiedades y obligatoriedad están en el [inventario técnico](04-Funciones.md).

Véanse el [flujo técnico detallado](03-Flujo-Tecnico-Detallado.md) y la [secuencia](Diagramas/02-Secuencia.md).

Ejemplo 200 real (campos de wrapper abreviados):

```json
{"success":true,"data":{"idInstrumento":3,"idTipoInstrumento":1,"tipoInstrumento":"TRD","idSerie":1,"idSubSerie":null,"fechaBase":"2024-02-29","fechaRetencionGestion":"2025-02-28","fechaRetencionCentral":"2035-02-28","warnings":[]},"meta":{"status":"success","requestId":"scrum398-trd-..."}}
```

Ejemplo 400:

```json
{"success":false,"data":null,"meta":{"status":"invalid_request","requestId":"scrum398-invalid-..."},"errors":[{"code":"INSTRUMENTO_FECHA_BASE_INVALID","field":"fechaBase","userMessage":"La fecha base debe usar el formato yyyy-MM-dd."}]}
```
