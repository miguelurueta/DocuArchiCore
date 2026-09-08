# PROMPT-03-BE-INSTRUMENTOS-SERIES-POR-AREA

## Objetivo

Extender la base de instrumentos archivisticos para consultar series por instrumento y area efectiva.

Endpoint:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId=10
```

Wrapper:

```text
AppResponses<List<InstrumentoArchivisticoSerieDto>>
```

## Rol Esperado

Actua como arquitecto backend senior .NET. Respeta `AppResponses<T>`, `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `DapperCrudEngine`, `QueryOptions`, DI modular, pruebas focales y documentacion tecnica.

## CONTEXTO

Este prompt depende de `PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md`. No recrear controller base, error catalog ni policy si ya existen; extenderlos.

Legacy obligatorio:

```text
Class_series_documentales.Lista_series_relacionadas_instrumento_id_area
Class_series_documentales.Lista_series_relacionadas_a_instrumento
```

## Contrato Del Controller

Ruta fisica canonica:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
```

Exigir `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI. No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con `requestId`, `Code`, `UserMessage`, `metaStatus`. No logs de tokens, passwords, connection strings, contenido documental ni SQL sensible.

## Inyeccion De Dependencias

Registrar servicios solo mediante extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddInstrumentosArchivisticos(builder.Configuration)
```

## Rutas Canonicas Esperadas

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

```text
MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieDtos.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoSerieService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieService.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoSerieRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieRepository.cs
```

## DTO

```csharp
public sealed class InstrumentoArchivisticoSerieDto
{
    public int IdSerie { get; set; }
    public string CodigoSerie { get; set; } = string.Empty;
    public string NombreSerie { get; set; } = string.Empty;
    public int IdInstrumento { get; set; }
    public int? IdArea { get; set; }
    public bool Seleccionable { get; set; }
}
```

## Reglas Funcionales

- Validar `idInstrumento > 0`.
- Validar existencia del instrumento usando la base de PROMPT-02.
- Manager lista series por instrumento sin area obligatoria.
- No manager requiere area efectiva o area validada.
- No manager no puede consultar area fuera de su alcance.
- Frontend no decide scope global.

## Acceso A Datos

Usar `DapperCrudEngine`, `QueryOptions`, parametros y `DefaultAlias` backend. Prohibido concatenar SQL con input del usuario.

## RESTRICCIONES CRITICAS

- No implementar listado/detalle, ciclos ni retencion en este prompt.
- No confiar scope al frontend.
- No permitir que usuario no manager fuerce global.
- No aceptar alias de base de datos desde frontend.
- No acceder a repositories desde controller.
- No consumir ASMX legacy ni usar Session.
- Prohibido concatenar SQL.

## Pruebas Obligatorias

- Prueba unit: policy exige area para no manager cuando aplique.
- Manager lista series sin `areaId`.
- No manager sin area recibe error funcional si policy lo exige.
- No manager con area valida recibe series filtradas.
- No manager no puede forzar area externa.
- Instrumento inexistente retorna error funcional.
- Repository sanitiza errores.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoSerie"
dotnet build DocuArchiCore.sln
```

## Observabilidad

Registrar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`.

## CRITERIOS DE ACEPTACION

- Endpoint retorna `AppResponses<List<InstrumentoArchivisticoSerieDto>>`.
- Respeta scope manager/no manager.
- Controller no tiene SQL.
- Pruebas focales pasan.
- Documentacion tecnica actualizada.

## DOCUMENTACION TECNICA

Ruta:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-series-por-area/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## Entregable Final

Endpoint de series, DTO, service, repository, pruebas individualizadas y documentacion.
