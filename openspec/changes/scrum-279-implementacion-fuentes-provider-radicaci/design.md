## Context

- Jira issue key: `SCRUM-279`
- Jira summary: `IMPLEMENTACION-FUENTES-PROVIDER-RADICACION`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-279
- Prompt fuente: `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-02-repositorios-fuentes-radicacion.md`

## References

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-02-repositorios-fuentes-radicacion.md`

## Problem Statement

El futuro provider RADICACION necesita TRD heredable desde expediente o documento origen. El provider no debe conocer SQL, tablas dinamicas, relaciones legacy ni detalles de radicacion. SCRUM-279 debe crear una capa de fuentes internas segura y testeable.

Riesgos principales:

- Leer tablas dinamicas usando nombres no validados.
- Duplicar repositorios modernos existentes.
- Mezclar reglas de negocio dentro de repositorios.
- Retornar DTOs HTTP/AppResponses desde persistencia.
- Sobrescribir tipo documental frontend-owned.
- Inventar SQL cuando falte estructura real de expediente.

## Current Code Observations

La exploracion local muestra:

- Existen patrones modernos con `DapperCrudEngine + QueryOptions` en repositorios Radicacion/Plantilla.
- Existen rutas `MiApp.Repository/Repositorio/Radicador/...` y `MiApp.Repository/Repositorio/Radicacion/...`; antes de crear rutas nuevas se debe decidir con evidencia si el dato pertenece a `Radicador` legado, `Radicacion` moderno o `GestorDocumental/AlmacenamientoDocumental`.
- `IStorageGabineteMetadataProvider` existe en almacenamiento y debe reutilizarse para metadata de gabinete.
- SCRUM-278 ya consolidó `CabinetIndexSeed`, `Trd`, `StorageContext` y transporte common/payload.

## Decision

Implementar fuentes como adaptadores internos tipados, no como provider ni como API.

El provider RADICACION futuro debe consumir una abstraccion de fuentes, por ejemplo:

```csharp
public interface IRadicacionCabinetIndexSourceService
{
    Task<RadicacionCabinetIndexSourceResult> ResolveAsync(
        CabinetIndexProviderExecutionContext context,
        CancellationToken cancellationToken);
}
```

Los repositorios/adaptadores quedan detras del service. El provider no consulta repositories ni SQL directamente.

## Canonical Routes

### Models

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
```

Modelos esperados:

```text
RadicacionCabinetIndexSourceResult
RadicacionExpedienteSourceResult
RadicacionDocumentoOrigenSourceResult
RadicacionGabineteSourceResult
RadicacionSourceWarning
RadicacionResolvedTrdField
```

### Repository

Usar una de estas rutas segun responsabilidad real:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
MiApp.Repository/Repositorio/Radicacion/CabinetIndexProviders/
```

No crear rutas alternativas sin justificar.

Repositorios candidatos:

```text
IRadicacionRespuestaContextRepository
IRadicacionPlantillaGabineteRepository
IRadicacionWorkflowDocumentoOrigenRepository
IRadicacionDocumentoOrigenIndexRepository
IRadicacionExpedienteGabineteIndexRepository
IRadicacionExpedienteValueRepository
IRadicacionPlantillaGabineteFieldMapRepository
```

Crear solo los repositorios realmente necesarios para el flujo implementado.

### Services

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
```

Servicios candidatos:

```text
IRadicacionCabinetIndexSourceService
RadicacionCabinetIndexSourceService
IRadicacionDynamicCabinetReadGuard
RadicacionDynamicCabinetReadGuard
```

### DI

Si se agregan servicios/repositorios:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

`Program.cs` solo puede contener llamada de alto nivel existente.

### Docs

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-279-fuentes-provider-radicacion/
```

## Source Resolution Flow

```text
CabinetIndexProviderExecutionContext
  -> validar CommonContext y TRD frontend-owned
  -> si Expediente.IdExpediente > 0:
       consultar fuente expediente
       si Found: retornar TRD heredable de expediente
       si NotFound no bloqueante: warning + continuar fallback
       si error tecnico: fail-fast
  -> si no hay expediente Found:
       resolver documento/gabinete origen desde AnexoRespuesta, Workflow, Radicado o Payload.IdDocumentoOrigen
       validar gabinete origen con metadata/catalogo
       consultar documento origen
       ignorar ID_TIPODOCUMENTO/TIPODOCUMENTO como autoridad
  -> si no hay fuente heredable:
       retornar NotFound con warnings y permitir seed frontend como fallback posterior
```

## Dynamic Cabinet Safety

Antes de consultar una tabla dinamica:

1. Resolver gabinete desde metadata/configuracion/catalogo.
2. Validar que el nombre existe.
3. Validar caracteres permitidos del nombre.
4. No aceptar nombres de tabla directamente desde request.
5. Parametrizar `IdImagen`, `Radicado`, `IdTareaWorkflow` y demas valores.
6. Devolver resultados tipados.

## Repository Rules

Todo repository nuevo debe:

- usar `DapperCrudEngine + QueryOptions`;
- mantener SQL parametrizado;
- no contener reglas de negocio;
- no devolver `AppResponses<T>`;
- no depender de controllers;
- diferenciar NotFound de error tecnico;
- no introducir EF u otro ORM.

Si el caso no puede resolverse con `DapperCrudEngine + QueryOptions`, detener implementacion y documentar excepcion tecnica.

## Runtime Validation

Validar:

- repository/service null;
- connection string faltante;
- `IdGabinete <= 0` cuando sea requerido;
- `NombreGabinete` vacio;
- `IdImagen <= 0` para documento origen;
- `Found=true` con campos vacios;
- `NotFound` y error tecnico simultaneo;
- nombres de columnas no permitidos;
- metadata de gabinete ausente;
- mapping TRD incompleto.

## Observability

Campos minimos:

```text
requestId
usuarioId
radicado
idTareaWorkflow
idGabinete
nombreGabinete
sourceName
found
fieldsResolved
durationMs
errorCode
metaStatus
```

No registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
```

## Testing Strategy

Pruebas obligatorias:

- expediente encontrado retorna TRD heredable;
- expediente no encontrado permite fallback;
- documento origen encontrado retorna TRD heredable;
- documento origen ignora `ID_TIPODOCUMENTO` y `TIPODOCUMENTO`;
- gabinete invalido falla;
- metadata faltante falla controlado;
- no se concatena valor de usuario como tabla dinamica;
- NotFound y error tecnico son estados distintos;
- DI resuelve servicios nuevos si aplica.

## Documentation Strategy

Crear:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-279-fuentes-provider-radicacion/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  03-Funciones.md
  04-Contratos.md
  05-Pruebas.md
  06-Observabilidad.md
  07-Riesgos-SQL-Dinamico.md
```

Actualizar documentacion de Cabinet Index Providers si la implementacion agrega reglas generales.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | modelos internos compilan |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | repositories usan DapperCrudEngine + QueryOptions |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | servicios compilan y tests focales pasan |
| 4 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services | DI modular sin Program.cs directo |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | workspace reconstruct/build/tests/documentacion |
