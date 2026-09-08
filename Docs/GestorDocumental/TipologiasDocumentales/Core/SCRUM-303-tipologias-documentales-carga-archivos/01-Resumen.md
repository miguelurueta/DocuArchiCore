# SCRUM-303 - Resumen

> Evolucion vigente: SCRUM-393 agrega el contrato opt-in `versionContrato=2` con politica global, obligatoriedad y unicidad. Véase `../SCRUM-393-obligatoriedad-tipologias-documentales/`.

## Identificacion

SCRUM: SCRUM-303
Modulo: GestorDocumental / TipologiasDocumentales
Tipo de cambio: API nueva backend multi-repo
Endpoint: `GET /api/gestor-documental/tipologias-documentales`

## Objetivo

Estandarizar la consulta de tipologias documentales para carga de archivos en los modulos de produccion documental, radicacion, workflow, TRD y migracion. El endpoint evita que cada modulo use listas legacy con identificadores distintos y define un contrato unico basado en `ResponseDropdownDto`.

## Repos impactados

| Repo | Impacto | Ruta |
|---|---|---|
| `DocuArchi.Api` | Controller y DI modular | `Controllers/GestorDocumental/TipologiasDocumentales/`, `Infrastructure/DependencyInjection/` |
| `MiApp.DTOs` | Request DTO publico | `DTOs/GestorDocumental/TipologiasDocumentales/` |
| `MiApp.Services` | Caso de uso, validaciones y errores | `Service/GestorDocumental/TipologiasDocumentales/` |
| `MiApp.Repository` | Persistencia y SQL parametrizado | `Repositorio/GestorDocumental/TipologiasDocumentales/` |
| `DocuArchiCore` | Pruebas, OpenSpec y documentacion | `tests/TramiteDiasVencimiento.Tests/`, `openspec/changes/...`, `Docs/...` |
| `MiApp.Models` | Sin cambio | No se requieren modelos nuevos |

## Contratos afectados

- Request: `SolicitaListaTipologiasDocumentalesRequest`.
- Response: `AppResponses<List<ResponseDropdownDto>>`.
- `ResponseDropdownDto.Id` siempre representa `tipo_doc_series.Id_Tipo_Doc_Series`.
- `ResponseDropdownDto.Descripcion` siempre representa `tipo_doc_series.Descripcion_Documento`.
- `ID_TIPO_DOCUMENTAL_CHEQUEO` no se expone en el contrato publico.

## Flujo funcional

1. El frontend invoca el endpoint con `contexto` y el parametro requerido por contexto.
2. El controller valida `[Authorize]`, `defaulalias` y opcionalmente `usuarioid`.
3. El service valida contexto, parametros y direccion entrante/saliente.
4. El repository ejecuta la consulta parametrizada correspondiente.
5. El service filtra `Id <= 0`, deduplica por `Id`, ordena por `Descripcion` y retorna `AppResponses`.

## Validaciones principales

- `defaulalias` obligatorio.
- `contexto` obligatorio y canonico.
- Parametros obligatorios por contexto.
- Sanitizacion de errores antes de responder al frontend.
- No transformar `Id` a ningun valor distinto de `Id_Tipo_Doc_Series`.

## Pruebas ejecutadas

- `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`: PASS, 0 errores.
- `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales`: PASS, 16/16.
- `npm.cmd --prefix Tools/e2e-agent run test -- test/scrum303TipologiasDocumentales.live.e2e.test.js`: PASS, 1/1, login real y datos reales.
- `openspec.cmd validate scrum-303-implementacion-api-tipologias-documental --strict`: PASS.

## Riesgos residuales

- La paridad exacta con legacy depende de datos reales en `tipo_doc_series`, `ra_dig_tipos_docum_lista_chequeo` y `expediente_archivo`.
- El contexto `MIGRACION` prioriza `idSubSerie` cuando llegan `idSerie` e `idSubSerie`.
- El E2E real valida datos vivos para `TRD_SERIE` y `RADICACION`; quedan pendientes escenarios vivos adicionales para `PRODUCCION`, `WORKFLOW`, `TRD_SUBSERIE` y `MIGRACION`.
