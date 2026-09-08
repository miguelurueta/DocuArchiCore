# Documento tecnico frontend

## No aplica consumo directo

Frontend no debe consumir `IOcrArtifactStore`, `IOcrPdfDeliveryPolicy`, `IOcrPdfaValidator` ni `IOcrRetentionPolicyResolver`.

SCRUM-305 no crea endpoint, no crea DTO publico y no agrega ruta Swagger. Por tanto:

- No hay URL para consumir desde frontend.
- No hay parametros query/body para enviar desde frontend.
- No hay componente UI nuevo.
- No hay formulario ni tabla frontend nueva.

## Regla para integracion futura

Cuando Document Processing exponga artefactos OCR, frontend debe recibir descriptores seguros, no rutas fisicas.

Campos seguros esperados para una futura API superior:

| Campo | Uso UI | Regla |
|---|---|---|
| `artifactId` | Descargar o consultar por endpoint autorizado | Nunca construir ruta fisica. |
| `artifactType` | Mostrar tipo: PDF OCR, PDF/A, texto, reporte | Debe venir de lista controlada. |
| `mimeType` | Seleccionar visor o icono | Informativo. |
| `sizeBytes` | Mostrar tamano | Informativo. |
| `createdAt` | Auditoria UI | Informativo. |
| `hasAlert` | Mostrar alerta PDF/A | Solo si Document Processing lo expone. |
| `alertCode` | Mensaje UI | Ejemplo: `pdfa_validation_failed`. |

## Ejemplo futuro no implementado

```http
GET /api/document-processing/jobs/123/artifacts
Authorization: Bearer <token>
```

Este endpoint no existe en SCRUM-305. Se documenta solo para orientar al frontend sobre la frontera correcta.
