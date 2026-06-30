# Modelo De Requerimientos

## Objetivo Funcional

Preparar el procesamiento OCR asincrono para documentos grandes o costosos, sin bloquear requests HTTP largos y sin crear una cola paralela incompatible con Document Processing.

## Actores

| Actor | Responsabilidad |
|---|---|
| Document Processing | Crea `ra_docproc_job` y delega OCR cuando aplique. |
| Servicio OCR interno | Crea o consume `ra_ocr_job`. |
| Worker OCR | Toma jobs pendientes y ejecuta el procesador configurado. |
| Operador tecnico | Solicita retry o cancelacion con razon auditable. |

## Reglas De Negocio

| ID | Regla |
|---|---|
| RN-01 | Solo `queued` y `retry_pending` pueden pasar a `processing`. |
| RN-02 | `ready` no se reprocesa automaticamente. |
| RN-03 | `ready -> retry_pending` requiere `ForceRetryReady=true`. |
| RN-04 | `failed` y `low_quality` pueden pasar a `retry_pending` solo por solicitud explicita. |
| RN-05 | `queued` y `retry_pending` pueden cancelarse; `processing` no se cancela desde esta capa. |
| RN-06 | No se registran rutas fisicas en API publica. |
| RN-07 | Los reportes operativos son internos. |

## Estados

- `queued`
- `processing`
- `ready`
- `failed`
- `low_quality`
- `retry_pending`
- `cancelled`

## Criterios De Aceptacion

- Worker procesa un job `queued` y lo deja en `ready`.
- Worker registra fallo controlado en `failed`.
- Worker no reprocesa `ready` sin retry explicito.
- Retry de `ready` requiere `ForceRetryReady=true`.
- Cancelacion solo aplica a pendientes.
- Reporte operativo agrupa por estado, error, provider y perfil.
- No hay controller OCR publico.

