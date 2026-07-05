# Pruebas

## Comando Ejecutado

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaDocumentosRadicados|FullyQualifiedName~ListaDocumentosRadicado"
```

## Resultado

- Passed: 27
- Failed: 0
- Skipped: 1

## Cobertura

- `EnablePagination=false` no aplica `Limit`.
- `EnablePagination=false` no aplica `Offset`.
- `EnablePagination=true` aplica `Limit` y `Offset`.
- `EnablePagination=true` propaga `TotalRecords` real.
- `DocumentRelationScope` ausente usa `documentsOnly`.
- `documentsOnly` agrega `NOT EXISTS`.
- `includeResponseAttachments` no agrega condicion de anexos.
- `responseAttachmentsOnly` agrega `EXISTS`.
- Scope invalido retorna validacion controlada.
- `NombreGabinete` invalido no consulta Dapper.
- `CampoRadicado` invalido no consulta Dapper.
- Structured filters fuera de whitelist se ignoran.
- Sort fuera de whitelist vuelve a `ID`.
- Contrato request mantiene default compatible.

## Integracion

`ListaDocumentosRadicadosRepositoryIntegrationTests` permanece omitida porque requiere MySQL Testcontainers/Docker. La cobertura focal valida construccion de `QueryOptions` y parametros sin depender de ambiente externo.

## E2E API

### Dry Run

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target "ListaDocumentosRadicados/query"
```

Resultado:

- Status: `passed`
- Planned steps: 1
- Endpoint: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`
- Inputs generados: `Tools/e2e-agent/reports/api-e2e-auto-20260705T025324Z-listadocumentosradicados-query/api-e2e-auto-20260705T025324Z.inputs.json`

### Flow Auto

Input usado:

- `NombreGabinete=CORRESPO`
- `CampoRadicado=ENLASE`
- `Radicado=2500466700035`
- `DocumentRelationScope=includeResponseAttachments`
- `EnablePagination=false`
- `StructuredFilters=[]`

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target "ListaDocumentosRadicados/query" --input-file "Tools/e2e-agent/reports/api-e2e-auto-20260705T025324Z-listadocumentosradicados-query/api-e2e-auto-20260705T025324Z.inputs.json" --allow-mutations
```

Resultado:

- Status: `passed`
- HTTP: `200`
- Contrato `AppResponses`: valido
- Reporte: `Tools/e2e-agent/reports/api-e2e-auto-20260705T025351Z-listadocumentosradicados-query/api-e2e-auto-20260705T025351Z.summary.json`

### Verificacion Funcional Directa

Se ejecuto llamada autenticada directa reutilizando el login del agente E2E para verificar cuerpo de respuesta.

Primera verificacion sobre `http://localhost:5000` uso una base distinta y no fue tomada como evidencia funcional definitiva. La verificacion valida se hizo sobre el contexto historico E2E `https://localhost:7101`.

Parametros:

- `NombreGabinete=CORRESPO`
- `CampoRadicado=ENLASE`
- `Radicado=2200466700018`
- `EnablePagination=false`

Resultados por scope:

| Scope | HTTP | success | Total | Rows | IDs |
|---|---:|---|---:|---:|---|
| `documentsOnly` | 200 | true | 5 | 5 | `9567`, `9568`, `9986`, `9987`, `9988` |
| `includeResponseAttachments` | 200 | true | 7 | 7 | `9567`, `9568`, `9606`, `9986`, `9987`, `9988`, `9989` |
| `responseAttachmentsOnly` | 200 | true | 2 | 2 | `9606`, `9989` |

`includeResponseAttachments + EnablePagination=true + PageSize=2`:

- HTTP: `200`
- `success=true`
- `meta.Total=7`
- `rowCount=2`
- `Pagination.Total=7`
- IDs primera pagina: `9567`, `9568`

### Resultado Funcional

La BD correcta confirma el comportamiento esperado del scope: `includeResponseAttachments` contiene los documentos base mas anexos, `documentsOnly` excluye los anexos, y `responseAttachmentsOnly` devuelve solo anexos.
