# Documento Tecnico Frontend

No aplica integracion frontend directa.

## 1. Objetivo Frontend

Confirmar que SCRUM-313 no introduce consumo directo nuevo para frontend. El flujo Office queda detras de Document Processing.

## 2. Alcance Funcional Para UI

- No hay endpoints Office nuevos.
- No cambian rutas HTTP publicas.
- El frontend debe seguir usando Document Processing para crear y consultar jobs.

## 3. Seguridad Y Permisos

No se agregan permisos UI ni claims nuevos. Se mantienen los permisos del endpoint Document Processing que ya use cada pantalla.

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | API usada | Dato relevante | Cambio SCRUM-313 |
|---|---|---|---|---|
| 1 | Crear procesamiento documental | API Document Processing existente | Archivo Office o referencia documental | Backend selecciona processor `OFFICE` |
| 2 | Consultar estado | API Document Processing existente | `jobId` global | Estado puede reflejar resultado Office |
| 3 | Mostrar resultado/error | API Document Processing existente | estado, mensaje, artefactos permitidos | Sin contrato HTTP nuevo |

## 5. Contratos Por Endpoint

No aplica endpoint Office nuevo. Ver documentacion vigente de Document Processing para contratos publicos.

## 6. Tabla General De Campos

| Campo | Tipo/Formato | Fuente | Uso UI | Regla |
|---|---|---|---|---|
| `jobId` | numerico | API Document Processing | consultar estado | conservar mientras el proceso este activo |
| `status` | texto | API Document Processing | pintar estado | puede reflejar estados Office |
| `errorCode` | texto | API Document Processing/eventos | mostrar soporte tecnico | no mostrar stack trace |
| `operationId` | texto | backend | trazabilidad | no editable por usuario |

## 7. Relacion Entre Pasos

La UI no debe llamar Office directamente. La relacion es `crear job Document Processing -> consultar job Document Processing -> renderizar estado comun`.

## 8. Valores Que Frontend Debe Conservar

Conservar solamente los identificadores publicos que entregue Document Processing. No persistir rutas fisicas, contenido documental ni configuracion Office.

## 9. Reglas De Validacion Y Negocio

La UI no decide si un archivo va a OCR u Office. Esa decision pertenece al backend Document Processing.

## 10. Estados De UI Recomendados

El frontend puede observar estados globales reflejados desde Office:

- `queued`
- `processing`
- `ready`
- `failed`
- `unsupported`
- `low_quality`
- `retry_pending`
- `cancelled`

## 11. Manejo De Errores

Mostrar mensajes sanitizados provenientes del contrato Document Processing. No exponer rutas fisicas, SQL, stack traces ni contenido documental.

## 12. Ejemplos End To End

No aplica ejemplo nuevo de API Office. Un archivo `.docx` enviado por el flujo existente debe terminar en estado comun `queued`, `processing`, `ready` o error controlado.

## 13. Tipos/Helpers Frontend

No se requieren tipos TypeScript nuevos para Office.

## 14. Checklist De Integracion Y Debug

- Confirmar que no se agrego consumo a `/office`.
- Confirmar que la UI consulta Document Processing.
- Confirmar que estados desconocidos se muestren como estado tecnico controlado.
- Confirmar que `errorCode` se conserve para soporte.

## 15. Compatibilidad Y Restricciones

Sin breaking change frontend. La activacion del worker depende de configuracion backend/IIS.
