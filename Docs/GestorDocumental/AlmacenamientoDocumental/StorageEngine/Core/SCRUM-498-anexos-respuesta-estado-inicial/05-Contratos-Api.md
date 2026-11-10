# Contrato API existente y límites de la revisión

El FIX no agrega endpoints ni modifica DTOs. La frontera descrita aquí se inspeccionó manualmente; no está incluida como endpoint Roslyn en el inventario acotado del validador. La evidencia HTTP ejecutada se registra en [fase 6](Evidencias/08-Cierre-Fase6.json).

| Método | Ruta | Uso |
|---|---|---|
| POST | /api/gestor-documental/almacenamiento/upload-temporal/init | Iniciar temporal |
| PUT | /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex} | Subir bytes |
| GET | /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status | Consultar progreso |
| POST | /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete | Completar temporal |
| POST | /api/gestor-documental/almacenamiento | Almacenar y relacionar el anexo opcional |

El controlador declara `[Authorize]` y `[ApiController]`; el POST final resuelve `defaulalias`, usuario actual y flag `StorageEngineV2`. El mismo usuario del temporal debe completar la secuencia; SCRUM-498 no altera autenticación ni autoriza por estado de respuesta. No se certifican políticas globales adicionales por los atributos locales.

`AlmacenarDocumentoRequest.AnexoRespuesta` es opcional y contiene `AnexoRespuestaStorageDto`:

| Propiedad | Tipo declarado | Validación/uso observado |
|---|---|---|
| IdRespuestaRadicado | long | Debe ser positivo si se informa el bloque; el padre debe existir |
| NombreArchivo | string nullable | Nombre original requerido por el flujo de anexos; se valida y el coordinador trunca a 120 |
| TipoAdjunto | string nullable | Metadata funcional; no se añade columna a ra_anexos_respuesta |
| Observacion | string nullable | Metadata funcional sin nueva persistencia en la relación |

El DTO no declara atributos required ni validadores de esas propiedades; obligatoriedad funcional y nulabilidad no son equivalentes. El payload sigue sujeto a los validadores de StorageEngine; no se elimina el bloque para evadir el control ni se envía EstadoRespuesta como decisión del cliente.

## Respuesta y errores

D-11 añade `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` en fallos de anexos. `RollbackFailed` y `CompensationFailed` distinguen fallos secundarios. Se conserva el fallback HTTP 500, los códigos de anexos y sus mensajes funcionales. El detalle de validación procede del coordinador. El proveedor aporta solo causas reconocidas mediante código y descripción controlada.

Se conserva `AppResponses`, `success`, `message`, `data`, `errors[].Code`, `errors[].UserMessage` y `meta.RequestId`. La fábrica de anexos conserva detalle sanitizado en `message` y el campo `anexoRespuesta`; no se declara implementada aquí una metadata Stage/Operation/TechnicalCode/TechnicalDetail nueva. Su equivalencia y las causas/logs se revisarán en ERR-01..08 con HTTP Production en fases 6/7.

| Condición | Código del componente | Declaración del catálogo de anexos | Resolución del controlador inspeccionada |
|---|---|---|---|
| Padre no encontrado | STORAGE_ANEXO_RESPUESTA_NOT_FOUND | 404 | Fallback 500 observado en E2E-05 |
| ID o estados restrictivos | STORAGE_ANEXO_RESPUESTA_INACTIVE | 409 | Fallback 500 observado en E2E-04 |
| Relación duplicada | STORAGE_ANEXO_RESPUESTA_DUPLICATED | 409 | Fallback 500 observado en el host de contrato con doble |
| Padre inicial elegible | Sin error de ValidateParent | No aplica | Puede continuar, pero otros pasos todavía pueden rechazar el almacenamiento |

H-01 se conserva documentado sin reparar status. No se atribuye al incidente original un HTTP inferido del catálogo, del código o de un video. Los rechazos E2E-04/05 registraron status, cuerpo sanitizado y requestId con fixtures propios. La revisión ERR final queda en fase 7.
