# Documento Tecnico Frontend

## Objetivo

Consumir el contrato de fila para que la eliminación real se invoque de manera explícita y segura.

## Seguridad

`SourceModule` identifica el origen de la pantalla, pero no concede permiso. Frontend debe respetar `CanDelete`; DELETE vuelve a autorizar en backend.

## Tabla De Flujo

| Paso | Request | Response | Estado UI |
| --- | --- | --- | --- |
| Consultar | POST query con `sourceModule` | Filas y metadata | Cargando/lista. |
| Evaluar | `meta.canDelete` | Acción disponible o ausente | Habilitado/bloqueado. |
| Eliminar | DELETE de tres parámetros | Éxito o error | Confirmando/recargar/error. |

## Request

Enviar `sourceModule` explícitamente al consultar la lista. Usar un valor aceptado por el contrato DELETE.

## Response

Conservar `meta.documentId`, `meta.idAlmacen`, `meta.nombreGabinete`, `meta.sourceModule` y `meta.canDelete`.

## Estados UI

- `CanDelete=true`: mostrar confirmación y permitir DELETE.
- `CanDelete=false`: ocultar o deshabilitar eliminar sin fallar la lista.
- DELETE exitoso: recargar query.
- DELETE rechazado: conservar fila y mostrar error seguro.

## Manejo De Errores

No retirar la fila por una respuesta local de `action`. Mostrar `errors[].UserMessage` del DELETE y conservar `requestId` para soporte.

## Valores Que Frontend Debe Conservar

- `DocumentId` para `ver_documento`.
- `IdAlmacen`, `NombreGabinete` y `SourceModule` para DELETE.

## Checklist

- [ ] Enviar `SourceModule` en query.
- [ ] Validar `CanDelete` antes de pintar la acción.
- [ ] Usar los tres valores y los nombres query correctos.
- [ ] Recargar solo después de DELETE exitoso.

## Endpoint DELETE

```text
DELETE /api/gestor-documental/eliminar-documento/{IdAlmacen}?nombreGabinete={NombreGabinete}&sourceModule={SourceModule}
```

No llamar `POST .../action` para confirmar eliminación; ese endpoint rechaza `eliminar_item` para evitar un éxito ficticio.
