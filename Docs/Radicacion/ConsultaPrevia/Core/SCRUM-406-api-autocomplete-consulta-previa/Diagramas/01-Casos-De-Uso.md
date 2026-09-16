# Casos de uso implementados

## Convención

- `EXTERNAL:` actor o sistema fuera del código revisado; no se resuelve contra assemblies.
- `CODE:` símbolo compilado que debe existir y está incluido en `diagram-contract.json`.
- `CONCEPT:` decisión o estado del flujo; no representa una clase.

```mermaid
flowchart LR
  Cliente[EXTERNAL: Cliente autenticado] --> Controller[CODE: ConsultaPreviaRadicadoController]
  Controller --> UC1[CONCEPT: Validar body y claims]
  UC1 --> Servicio[CODE: ConsultaPreviaRadicadoAutocompleteService]
  Servicio --> UC2[CONCEPT: Resolver estructura y campo autorizado]
  UC2 --> Catalogo[CODE: ConsultaPreviaRadicadoAutocompleteCatalog]
  Catalogo --> UC3{CONCEPT: Autocomplete habilitado}
  UC3 -->|Si| Provider[CODE: IConsultaPreviaRadicadoAutocompleteProvider]
  UC3 -->|No| Error400[CONCEPT: HTTP 400]
  Provider --> Repo[CODE: ConsultaPreviaRadicadoAutocompleteRepository]
  Repo --> Resultado{CONCEPT: Resultado}
  Resultado -->|Valores| Ok[CONCEPT: HTTP 200 status ok]
  Resultado -->|Sin valores| Vacio[CONCEPT: HTTP 200 status empty]
  Resultado -->|Fallo| Error500[CONCEPT: HTTP 500]
```

## UC-406-01 Buscar sugerencias

| Aspecto | Implementación comprobada |
|---|---|
| Actor | Cliente autenticado por el esquema configurado para `[Authorize]`. |
| Precondiciones | Token aceptado; claims `defaulalias` y `usuarioid`; plantilla/campo publicados por estructura. |
| Entrada | `idPlantilla: long`, `nombreCanonico: string`, `ConsultaPreviaRadicadoAutocompleteRequestDto`, `CancellationToken`. |
| Flujo principal | Controller valida body/claims; fachada delega; servicio valida contrato; obtiene estructura; catálogo resuelve estrategia/campo; provider consulta valores distintos; se proyecta `{ value, label }`. |
| Alternativas | Cero coincidencias devuelve 200, `items: []`, `hasMore: false`, `meta.status: empty`. `limite` ausente usa 20; el máximo absoluto y por política es 50. |
| Errores | 401 por middleware si no autentica; 400 por request, claims internos, campo o estrategia; 500 por repository o excepción inesperada. La cancelación se relanza. |
| Resultado | `AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>`. |
| Trazabilidad | Endpoint `GetAutocompleteAsync`; fachada `IConsultaPreviaRadicadoService.GetAutocompleteAsync`; aplicación `IConsultaPreviaRadicadoAutocompleteService.GetAutocompleteAsync`; repository `IConsultaPreviaRadicadoAutocompleteRepository.GetDistinctValuesAsync`. |

## UC-406-02 Seleccionar estrategia autorizada

| Aspecto | Implementación comprobada |
|---|---|
| Actor | `ConsultaPreviaRadicadoAutocompleteService`. |
| Precondiciones | La estructura retornó success y el campo es visible. |
| Flujo principal | `ConsultaPreviaRadicadoAutocompleteCatalog.Resolve` localiza el campo y `IConsultaPreviaRadicadoFieldResolver.ResolveAllowedFields` resuelve la columna backend. |
| Alternativas | Fijos: radicado, código de barras, remitente, destinatario, cargo, área, asunto, expediente y descripción. Dinámicos: únicamente visible, no fijo, `CampoSistema == 0`, `ComportamientoCampo == DIGITACION` y nombre seguro. |
| Error | Campo no resuelto o `fechaRadicacion` devuelve 400 `AUTOCOMPLETE_NO_HABILITADO`. |
| Resultado | `ConsultaPreviaRadicadoAutocompletePolicy` o `null`. |

## UC-406-03 Consultar valores distintos

| Aspecto | Implementación comprobada |
|---|---|
| Actor | Provider seleccionado. |
| Precondiciones | Query interna con campo visible/consultable y columna `r.<identificador>`. |
| Flujo principal | Filtra plantilla, tipo entrante=1/saliente=2, no nulos/no vacíos y `LIKE` parametrizado; ordena ascendente y solicita `limite + 1`. |
| Alternativas | Los providers de radicado, remitente y destinatario validan nombre/columna especializados antes de delegar. |
| Error | Query inválida produce `ArgumentException`; fallo del motor produce `InvalidOperationException`, transformado en respuesta 500. |
| Resultado | `ConsultaPreviaRadicadoAutocompleteResult` con `Values` y `HasMore`. |

<!-- CODE-REF: DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoController.GetAutocompleteAsync(System.Int64,System.String,MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.Radicacion.ConsultaPrevia.Autocomplete.ConsultaPreviaRadicadoAutocompleteCatalog.Resolve(System.String,System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCampoDto>) : MiApp.Services.Service.Radicacion.ConsultaPrevia.Autocomplete.ConsultaPreviaRadicadoAutocompletePolicy? -->
