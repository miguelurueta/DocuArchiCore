# PROMPT-06-BE-INSTRUMENTOS-PRUEBAS-CONTRATO-SEGURIDAD

## Objetivo

Cerrar transversalmente las APIs de instrumentos archivisticos con pruebas de contrato, seguridad, Swagger/OpenAPI, DI, errores, observabilidad y E2E real.

No agregar nueva funcionalidad de negocio en este prompt.

## Rol Esperado

Actua como arquitecto backend senior .NET enfocado en calidad enterprise. Aplicar `AppResponses<T>`, `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, DI modular, pruebas unitarias, focales, contrato y E2E real.

## CONTEXTO

Este prompt se ejecuta despues de:

```text
PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md
PROMPT-03-BE-INSTRUMENTOS-SERIES-POR-AREA.md
PROMPT-04-BE-INSTRUMENTOS-CICLOS-ARCHIVO.md
PROMPT-05-BE-INSTRUMENTOS-CALCULO-RETENCION.md
```

## Alcance

- Tests de controller.
- Tests de Swagger/OpenAPI.
- Tests de DI.
- Tests de ErrorCatalog/ErrorDescriptor/ErrorResponseFactory.
- Tests de seguridad/permisos.
- E2E real por capacidades implementadas.
- Documentacion de riesgos y compatibilidad.

## Inyeccion De Dependencias

Validar extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddInstrumentosArchivisticos(builder.Configuration)
```

## Contrato Del Controller

Ruta:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
```

Validar `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI. No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Validar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Todo error debe tener `requestId`, `Code`, `UserMessage`, `metaStatus`.

## Rutas Canonicas Esperadas

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
Tools/e2e-agent/
```

## Validacion Repository

Validar que cualquier repository de instrumentos archivisticos use:

- `DapperCrudEngine`.
- `QueryOptions`.
- parametros.
- `DefaultAlias` desde backend/claim.

Prohibido SQL concatenado con input de usuario.

## RESTRICCIONES CRITICAS

- No agregar funcionalidad de negocio nueva.
- No relajar seguridad para hacer pasar pruebas.
- No desactivar `[Authorize]`.
- No eliminar validaciones de permisos.
- No ocultar fallas de Swagger/OpenAPI.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- No acceder a repositories desde controller.
- Prohibido concatenar SQL.

## Pruebas Obligatorias

Individualizar pruebas:

```text
InstrumentoArchivisticoQueryServiceTests
InstrumentoArchivisticoSerieServiceTests
InstrumentoArchivisticoCicloServiceTests
InstrumentoArchivisticoRetencionServiceTests
InstrumentosArchivisticosErrorCatalogTests
InstrumentosArchivisticosSecurityTests
InstrumentosArchivisticosSwaggerTests
InstrumentosArchivisticosErrorContractTests
InstrumentosArchivisticosDependencyInjectionTests
```

Comandos:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivistico"
dotnet build DocuArchiCore.sln
```

E2E real en:

```text
Tools/e2e-agent/
```

Debe cubrir listado/detalle, series, ciclos y retencion si esas APIs fueron implementadas. Si alguna API no existe aun, dejar justificacion formal en `05-Pruebas.md`.

## Observabilidad

Validar logs con `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## CRITERIOS DE ACEPTACION

- Swagger/OpenAPI expone todos los endpoints implementados.
- Todos los endpoints requieren autorizacion.
- Error contract es estable y sanitizado.
- DI resuelve controller/services/repositories.
- E2E real deja evidencia JSON.
- No hay SQL en controller.
- Documentacion tecnica actualizada.

## DOCUMENTACION TECNICA

Ruta:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-pruebas-contrato-seguridad/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## Entregable Final

Suite transversal PASS, E2E real PASS o justificacion formal por API no implementada, reportes de evidencia y documentacion actualizada.
