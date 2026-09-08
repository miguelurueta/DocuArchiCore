# SCRUM-316 Lista Documentos Radicados Anexos Paginacion

## SCRUM

SCRUM-316

## Modulo

GestorDocumental / Documentos / ListaDocumentosRadicados

## Objetivo

Corregir `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` para respetar `EnablePagination=false` y permitir que el consumidor decida si incluye anexos de respuesta.

## Repos Impactados

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Sin cambio funcional de controller. Mantiene endpoint y claims. |
| MiApp.DTOs | Agrega `DocumentRelationScope` y resultado interno `ListaDocumentosRadicadosQueryResultDto`. |
| MiApp.Services | Valida scope, propaga total real y observabilidad. |
| MiApp.Repository | Aplica paginacion condicional, total real y filtros `EXISTS` parametrizados. |
| DocuArchiCore | Tests, OpenSpec y documentacion. |

## Rutas De Codigo Modificadas

- `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs`
- `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs`
- `MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.cs`
- `tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadosRepositoryTests.cs`
- `tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadoServiceTests.cs`
- `tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadosContractRegressionTests.cs`

## Documentacion Existente Revisada

Se revisaron y actualizaron:

- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-212-Implementacion-Detallada.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-212-Integracion-Frontend.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-212-Pruebas.md`

## Fuera De Alcance

- No se cambia almacenamiento documental.
- No se cambia escritura en `ra_anexos_respuesta`.
- No se crea endpoint nuevo.
- No se consume ASMX legacy.
