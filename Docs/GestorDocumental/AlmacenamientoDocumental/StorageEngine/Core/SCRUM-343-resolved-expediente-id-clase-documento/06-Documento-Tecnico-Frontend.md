# Documento Tecnico Frontend

## Objetivo

Mantener el flujo actual de adjuntar anexos desde Gestion Respuesta/Workflow sin obligar al frontend a enviar `Expediente`.

## Alcance Funcional Para UI

La UI conserva el flujo existente de carga temporal y confirmacion de almacenamiento. El cambio esta en backend.

## Seguridad

Se conserva autenticacion Bearer y permisos vigentes del endpoint de almacenamiento. No se agregan permisos ni claims nuevos.

## Tabla De Flujo

| Paso | Endpoint | Request | Response | Uso UI |
|---|---|---|---|---|
| 1 | `POST /api/gestor-documental/almacenamiento/upload-temporal/init` | metadata de archivo | `RutaTemporalId`, `ArchivoTemporalId` | iniciar carga |
| 2 | `PUT /api/gestor-documental/almacenamiento/upload-temporal/{ruta}/{archivo}/chunk/{chunk}` | binario | confirmacion chunk | subir archivo |
| 3 | `GET /api/gestor-documental/almacenamiento/upload-temporal/{ruta}/{archivo}/status` | path params | estado upload | verificar carga |
| 4 | `POST /api/gestor-documental/almacenamiento/upload-temporal/{ruta}/{archivo}/complete` | path params | confirmacion | cerrar temporal |
| 5 | `POST /api/gestor-documental/almacenamiento` | payload almacenamiento | `AppResponses` | persistir documento |

## Request

El frontend debe enviar `Trd.IdTipoDocumento`, `Trd.NombreTipoDocumento`, `Workflow` y `CabinetIndexSeed` cuando aplique.

No debe enviar `Expediente` para forzar este caso.

## Response

No cambia el contrato. El frontend recibe la misma respuesta `AppResponses<T>` del endpoint.

## Valores Que Frontend Debe Conservar

- `RutaTemporalId`.
- `ArchivoTemporalId`.
- `RequestId`.
- `Trd.IdTipoDocumento`.
- `Trd.NombreTipoDocumento`.
- `Workflow.IdTareaWorkflow`.
- `Workflow.IdRutaWorkflow`.
- `AnexoRespuesta.IdRespuestaRadicado`.

## Estados UI

- Loading durante upload y almacenamiento.
- Success cuando almacenamiento retorna 200.
- Error funcional cuando API retorna `success=false`.
- Retry controlado solo antes de que el almacenamiento confirme persistencia.

## Manejo De Errores

Si aparece error de validacion, mostrar mensaje funcional del backend. Despues del fix no debe aparecer `IdClaseDocumento requerido cuando se informa IdExpediente` para el caso con TRD valido.

## Checklist

- Enviar `CabinetIndexSeed.ProviderKey=RADICACION`.
- Enviar `CabinetIndexSeed.SourceModule=RADICACION`.
- Enviar `Trd.IdTipoDocumento > 0`.
- No agregar `Expediente` al payload solo para este fix.
- No registrar contenido documental en consola o telemetry.
