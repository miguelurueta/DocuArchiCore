# SCRUM-212 Pruebas

## Unit Tests Actualizados

- `ListaDocumentosRadicadoServiceTests`:
  - Casos validos actualizados con `CampoRadicado` y `Radicado`.
  - Nuevo caso: `Radicado` vacio retorna `validation` y no llama repository.
  - Nuevo caso: `CampoRadicado` invalido retorna `validation` y no llama repository.

- `ListaDocumentosRadicadosRepositoryTests`:
  - Caso valido actualizado para usar `Radicado` (sin `Search` fallback).
  - Nuevo caso: `CampoRadicado` invalido retorna `validation` y no llama Dapper.
  - Nuevo caso: `Radicado` vacio con `Search` informado retorna `validation` (sin fallback).

## Ejecucion

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaDocumentosRadicados|FullyQualifiedName~ListaDocumentosRadicado"
```

Resultado:

- Passed: `19`
- Failed: `0`
- Skipped: `1` (`ListaDocumentosRadicadosRepositoryIntegrationTests` requiere Docker/Testcontainers)

## Observaciones

- Se observaron warnings historicos de nulabilidad/plataforma fuera del alcance del ticket.

## Actualizacion SCRUM-316

Se agregaron pruebas focales para:

- `EnablePagination=false` sin `Limit/Offset`.
- `EnablePagination=true` con `TotalRecords` real.
- `DocumentRelationScope` default `documentsOnly`.
- `documentsOnly`, `includeResponseAttachments` y `responseAttachmentsOnly`.
- Scope invalido con validacion controlada.
