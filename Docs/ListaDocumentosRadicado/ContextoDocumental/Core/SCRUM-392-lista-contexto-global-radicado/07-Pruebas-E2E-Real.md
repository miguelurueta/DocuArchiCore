# SCRUM-392 — Evidencia E2E real

## Criterio de aprobación

La prueba sólo aprueba cuando resuelve el contexto de un radicado real y el endpoint
`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` retorna
`HTTP 200`, `success=true`, una colección `Rows` no vacía y `Pagination.Total > 0`.

## Ejecución aprobada

- Fecha UTC: `2026-09-07T21:03:08.923Z`.
- API: `http://localhost:5000`.
- Conexiones: patrón existente de `appsettings`; no se copian cadenas de conexión.
- Radicado: `2600466700062`.
- Resultado: `1` prueba aprobada, `0` fallidas.
- Documentos retornados: `3`.
- Total informado: `3`.

```text
✔ SCRUM-392 E2E live contexto y lista real de documentos por radicado
tests 1 | pass 1 | fail 0
```

## Estructura real retornada

```json
{
  "TableId": "InboxListaDocumentosRadicado",
  "Rows": [
    {
      "Id": "doc-10019",
      "RowId": "doc-10019",
      "Values": {
        "ID": 10019,
        "DBT": -2,
        "PAG": 2,
        "TIPODOCUMENTO": "Anexos Tutela",
        "ESTADO_FIRMA_DIGITAL": "0",
        "ENLASE": "2600466700062",
        "NOMBRE_GABINETE": "CORRESPO",
        "ID_ALMACEN": 10019,
        "SOURCE_MODULE": null
      },
      "Meta": {
        "NodeType": "documento",
        "ParentId": null,
        "HasChildren": false,
        "CanAddChild": false,
        "CanDelete": false,
        "DocumentId": 10019,
        "IdAlmacen": 10019,
        "NombreGabinete": "CORRESPO",
        "SourceModule": null
      }
    },
    {
      "Id": "doc-10020",
      "RowId": "doc-10020",
      "Values": {
        "ID": 10020,
        "DBT": -2,
        "PAG": 1,
        "TIPODOCUMENTO": "Demanda",
        "ESTADO_FIRMA_DIGITAL": "0",
        "ENLASE": "2600466700062",
        "NOMBRE_GABINETE": "CORRESPO",
        "ID_ALMACEN": 10020,
        "SOURCE_MODULE": null
      },
      "Meta": {
        "NodeType": "documento",
        "ParentId": null,
        "HasChildren": false,
        "CanAddChild": false,
        "CanDelete": false,
        "DocumentId": 10020,
        "IdAlmacen": 10020,
        "NombreGabinete": "CORRESPO",
        "SourceModule": null
      }
    },
    {
      "Id": "doc-10021",
      "RowId": "doc-10021",
      "Values": {
        "ID": 10021,
        "DBT": -2,
        "PAG": 1,
        "TIPODOCUMENTO": "Fallo",
        "ESTADO_FIRMA_DIGITAL": "0",
        "ENLASE": "2600466700062",
        "NOMBRE_GABINETE": "CORRESPO",
        "ID_ALMACEN": 10021,
        "SOURCE_MODULE": null
      },
      "Meta": {
        "NodeType": "documento",
        "ParentId": null,
        "HasChildren": false,
        "CanAddChild": false,
        "CanDelete": false,
        "DocumentId": 10021,
        "IdAlmacen": 10021,
        "NombreGabinete": "CORRESPO",
        "SourceModule": null
      }
    }
  ],
  "Pagination": { "Page": 1, "PageSize": 25, "Total": 3 }
}
```

## Ejecución reproducible

```powershell
$env:RUN_SCRUM392_CONTEXT_LIVE_E2E='1'
$env:PRINT_SCRUM392_DOCUMENT_LIST='1'
node --test Tools\e2e-agent\test\scrum392ContextoDocumental.live.e2e.test.js
```

El runner no persiste credenciales, tokens ni cadenas de conexión. El reporte automático
mantiene hashes del radicado; este documento conserva el identificador real por solicitud
explícita para trazabilidad de la aprobación.
