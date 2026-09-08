# Contratos API

## Endpoint

Metodo: `POST`

Ruta: `/api/gestor-documental/almacenamiento`

Controller: `DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`

## Request

Sin cambios. El frontend sigue enviando el request actual para anexo workflow, incluyendo `Trd`, `CabinetIndexSeed`, `AnexoRespuesta` y documentos temporales previamente cargados.

## Response Success 1.1

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Documento": {
      "IdAlmacen": 9967,
      "IdRegistroProduccionDocumental": 23040,
      "NombreArchivoFinal": "DIG00009967.pdf"
    },
    "AnexoRespuesta": {
      "IdAnexoRespuesta": 150,
      "IdRespuestaRadicado": 672,
      "IdAlmacen": 9967,
      "NombreGabinete": "CORRESPO",
      "NombreArchivo": "soporte-respuesta.pdf",
      "Created": true
    },
    "Indice": {
      "ProviderKey": "RADICACION",
      "Resolved": true,
      "SourceTrace": "ra_respuesta_radicado"
    },
    "Workflow": {
      "LogInserted": true,
      "IdTareaWorkflow": 933,
      "IdRutaWorkflow": 9
    }
  },
  "meta": {
    "Status": "success",
    "RequestId": "workflow-anexo-2600466700021-001",
    "ResponseVersion": "1.1"
  },
  "errors": []
}
```

## Bloques Opcionales

`AnexoRespuesta`, `Indice` y `Workflow` pueden ser `null` si el request no activa ese subflujo o si no existe evidencia asociada. `Documento` siempre se devuelve en success.

## Compatibilidad Frontend

El frontend debe leer:

- `data.Documento.IdAlmacen` en lugar de `data.IdAlmacen`.
- `meta.RequestId` en lugar de `data.RequestId`.
- `meta.ResponseVersion` para bifurcar manejo si conviven clientes 1.0 y 1.1.
