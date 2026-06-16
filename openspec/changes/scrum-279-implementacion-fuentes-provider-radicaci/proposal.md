## Why

SCRUM-279 implementa las fuentes internas que el futuro `RadicacionCabinetIndexProvider` necesita para completar TRD heredable sin acoplar el provider a SQL, tablas dinamicas ni legacy.

La prioridad funcional aprobada es:

```text
1. Expediente relacionado.
2. Documento/radicado origen si no existe expediente.
3. Seed frontend como fallback permitido.
```

El tipo documental no se resuelve en este ticket: `IdTipoDocumento` y `NombreTipoDocumento` siguen siendo propiedad del frontend.

## What Changes

- Crear modelos internos de resultado para fuentes RADICACION.
- Crear repositorios/adaptadores de lectura para expediente, documento origen, contexto respuesta/radicado y gabinete/plantilla solo cuando no exista equivalente moderno reutilizable.
- Reutilizar `IStorageGabineteMetadataProvider` para validar metadata antes de leer tablas dinamicas.
- Implementar seguridad de consultas dinamicas: nombre de gabinete validado por metadata/catalogo, valores parametrizados y resultados tipados.
- Diferenciar `Found`, `NotFound`, warnings funcionales y error tecnico.
- Agregar servicios de resolucion de fuentes para que el provider consuma una interfaz limpia, sin SQL.
- Registrar DI nuevo en extension method modular del Storage Engine.
- Agregar pruebas unitarias/focales de fuentes, seguridad de tabla dinamica y estados.
- Documentar fuentes legacy consultadas, decisiones, SQL dinamico y riesgos.

## Out Of Scope

- Crear o modificar controllers/endpoints.
- Cambiar contrato HTTP/JSON.
- Crear API externa o llamar servicios externos.
- Persistir datos, abrir transacciones o modificar compensaciones.
- Construir indices finales.
- Implementar merge de precedencia.
- Sobrescribir `IdTipoDocumento` o `NombreTipoDocumento`.
- Modificar upload temporal.

## Capabilities

### New Capabilities

- `jira-scrum-279`: fuentes internas RADICACION para Cabinet Index Providers.

### Modified Capabilities

- `gestor-documental-almacenamiento-cabinet-index`: agrega fuentes seguras de TRD heredable para provider RADICACION.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-279
- OpenSpec change path: `openspec/changes/scrum-279-implementacion-fuentes-provider-radicaci/`
- Prompt fuente: `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-02-repositorios-fuentes-radicacion.md`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Rationale:

- `MiApp.Models` debe contener modelos internos de fuentes/resultados.
- `MiApp.Repository` debe contener repositorios/adaptadores de lectura con `DapperCrudEngine + QueryOptions`.
- `MiApp.Services` debe contener resolucion/orquestacion de fuentes y validacion runtime.
- `DocuArchi.Api` puede requerir DI modular si se agregan interfaces concretas.
- `DocuArchiCore` contiene OpenSpec, documentacion y pruebas.

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | modelos internos compilan |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | repositorios usan DapperCrudEngine + QueryOptions |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | servicios/resolutores compilan y pruebas focales pasan |
| 4 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services | DI modular sin registros directos nuevos en Program.cs |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | workspace reconstruct/build/tests/documentacion |

## Validation

- `openspec.cmd validate scrum-279-implementacion-fuentes-provider-radicaci --strict`
- `dotnet build DocuArchiCore.sln`
- Tests unitarios/focales de fuentes RADICACION y seguridad de tabla dinamica.
- Tests de DI si se agregan interfaces nuevas.
- E2E solo si la implementacion termina tocando API, flujo StorageEngineV2 funcional o integracion end-to-end.
