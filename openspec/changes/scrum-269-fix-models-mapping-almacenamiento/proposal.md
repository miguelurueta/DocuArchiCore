## Why

El modulo de almacenamiento documental tiene deuda tecnica estructural porque `MiApp.Models` referencia DTOs publicos de `MiApp.DTOs` dentro del flujo interno de StorageEngineV2.

La direccion actual:

```text
MiApp.Models -> MiApp.DTOs
```

acopla modelos internos, modelos de tabla/proceso y resultados de gabinete al contrato HTTP publico. Esto dificulta evolucionar almacenamiento documental sin arrastrar cambios de API, aumenta el riesgo de regresiones en StorageEngineV2 y contradice la separacion real del proyecto por repositorios.

## What Changes

- Eliminar la dependencia `MiApp.Models -> MiApp.DTOs` dentro de `GestorDocumental/AlmacenamientoDocumental`.
- Crear modelos internos minimos en `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/`.
- Migrar `AlmacenarDocumentoCommand`, `StorageContext`, `CabinetIndexCommonContext` y `CabinetIndexEffectiveFieldsResult` para que usen modelos internos.
- Aplicar la migracion entre repos en fases aciclicas: primero agregar propiedades internas paralelas en `MiApp.Models`, luego migrar `MiApp.Services` a `Storage*`, y finalmente retirar propiedades legacy DTO cuando Services ya este mergeado.
- Centralizar mapping DTO publico -> modelo interno en `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.
- Registrar mappings en `MiApp.Services/Service/Mapping/AutoMapperProfile.cs`.
- Eliminar `ProjectReference` de `MiApp.Models` hacia `MiApp.DTOs` solo despues de compilar sin DTOs.
- Extraer DI de almacenamiento documental a `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs` con `AddStorageEngine(...)`, preservando lifetimes.
- Revisar repositorios de almacenamiento y separar interfaz/implementacion solo cuando reduzca deuda sin aumentar riesgo.
- Actualizar documentacion tecnica relacionada con almacenamiento documental, StorageEngineV2, mapping, DI y reglas estructurales.

## Scope

Repos con impacto esperado:

- `MiApp.Models`: cambio principal; modelos internos y eliminacion de referencia a DTOs.
- `MiApp.Services`: mapping oficial y ajustes de servicios/use cases afectados.
- `DocuArchi.Api`: composicion DI `AddStorageEngine(...)` y preservacion de frontera HTTP.
- `MiApp.Repository`: solo si firmas internas deben ajustarse por modelos internos; SQL intacto.
- `MiApp.DTOs`: contratos publicos intactos; no modificar salvo hallazgo inevitable y justificado.
- `DocuArchiCore`: coordinacion OpenSpec, documentacion y validacion multi-repo.

Fuera de alcance:

- Cambiar endpoints, rutas, contratos JSON, `AppResponses`, SQL funcional o reglas de negocio.
- Introducir Entity Framework.
- Refactor cosmetico fuera de almacenamiento documental.
- Reescribir StorageEngineV2.
- Cambiar TemporaryUpload, Workflow, Expediente, AnexoRespuesta, Inventario, Gabinete o XML.

## Capabilities

### New Capabilities

- `jira-scrum-269`: Gobernanza estructural de modelos, mapping y DI para almacenamiento documental.

### Modified Capabilities

- Almacenamiento documental debe operar internamente con modelos propios y no con DTOs publicos.
- La composicion DI del Storage Engine debe quedar centralizada en `AddStorageEngine(...)`.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-269
- OpenSpec change path: `openspec/changes/scrum-269-fix-models-mapping-almacenamiento/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Multi-repo context reference: `openspec/context/multi-repo-context.md`

## Acceptance Summary

- `rg "MiApp.DTOs" MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental -g "*.cs"` retorna 0 coincidencias.
- Durante la fase de compatibilidad multi-repo, `MiApp.Models` puede mantener propiedades legacy DTO paralelas solo para permitir merge lineal. La aceptacion final exige retirarlas despues de mergear Services.
- `MiApp.Models.csproj` no referencia `MiApp.DTOs.csproj` solo si no existen dependencias no-storage pendientes; si existen, quedan documentadas como bloqueo externo.
- DTOs publicos y JSON HTTP se preservan.
- Mapping oficial vive en `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.
- `Program.cs` delega DI de Storage en `AddStorageEngine(...)`.
- Build multi-repo pasa.
- Pruebas focales, contract tests y E2E quedan ejecutados o justificados con cobertura alternativa.
