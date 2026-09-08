# Modelo de requerimientos

## Objetivo funcional

Registrar artefactos generados por OCR, resolver si el resultado PDF se entrega como PDF normal o PDF/A y aplicar retencion segun el resultado del job.

## Actores

| Actor | Responsabilidad |
|---|---|
| Servicio OCR interno | Genera o recibe rutas internas de artefactos OCR. |
| Document Processing | Orquesta consumo superior y refleja artefactos seguros en `ra_docproc_artifact` cuando aplique. |
| Operacion tecnica | Revisa logs, reportes y fallos PDF/A. |

## Precondiciones

- Existe `ra_ocr_artifact` del modelo base SCRUM-300.
- Existe `ra_ocr_job` para asociar los artefactos.
- El motor OCR o componente anterior entrega archivos fisicos internos.
- El alias de base de datos se recibe como `defaultDbAlias`.

## Reglas de negocio

| Regla | Detalle |
|---|---|
| RN-01 | Solo se aceptan tipos de artefacto controlados. |
| RN-02 | Todo artefacto registrable debe tener ruta interna existente. |
| RN-03 | Si es posible calcular hash, debe guardarse SHA-256. |
| RN-04 | `InternalPath` no se devuelve a clientes externos. |
| RN-05 | PDF/A solo se solicita cuando el perfil indica `output_pdf_mode = pdfa`. |
| RN-06 | Ante fallo PDF/A se aplica `fail_job`, `deliver_pdf_with_alert` o `keep_text_only`. |
| RN-07 | Logs de fallo se conservan con politica diagnostica. |

## Casos de uso

| Caso | Entrada | Resultado |
|---|---|---|
| Registrar artefacto | `OcrArtifactStoreRequest` | Fila en `ra_ocr_artifact` y descriptor interno seguro. |
| Construir manifiesto | `ocrJobId`, `operationId`, `stableSourceId`, alias DB | Lista de artefactos registrados. |
| Resolver entrega PDF | Perfil y artefactos disponibles | Estado `ready`, `pdfa_ready`, `failed`, `ready_with_alert` o `text_only`. |
| Resolver retencion | Politica y resultado del job | Flags de conservacion por tipo de artefacto. |

## Fuera de alcance

- API publica OCR.
- Descarga directa por ruta fisica.
- Conversion Office a PDF/PDF-A.
- Worker OCR asincrono.
- Motor OCR base.
- Cambios DDL sobre `ra_ocr_*`.
