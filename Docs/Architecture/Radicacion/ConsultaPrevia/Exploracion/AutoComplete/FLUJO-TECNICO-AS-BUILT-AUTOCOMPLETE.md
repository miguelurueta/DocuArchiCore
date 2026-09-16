# AS-BUILT — Autocomplete de Consulta Previa

## Alcance y convención

Estado revisado: 15 de septiembre de 2026. Repositorios revisados: `DocuArchiCore`, `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`.

- `[CÓDIGO]`: símbolo resoluble en los repositorios revisados.
- `[EXTERNO]`: navegador, middleware, base de datos o usuario.
- `[CONCEPTO]`: decisión del flujo, no un símbolo de código.

El diagrama visual ampliado se conserva en `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-406-api-autocomplete-consulta-previa/FLUJO-TECNICO-AUTOCOMPLETE.md`.

## Flujo end-to-end

```text
┌──────────────────────────────────────────────────────────────────────────┐
│ [EXTERNO] Cliente                                                        │
│ POST /api/radicacion/consulta-previa/                                    │
│ plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete            │
│ Body: { tipo, texto, limite?, contexto:{} }                              │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [EXTERNO] Middleware [Authorize]                                         │
│ JWT inválido → 401; el endpoint no se ejecuta.                           │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoController.GetAutocompleteAsync(          │
│ long idPlantilla, string nombreCanonico,                                 │
│ ConsultaPreviaRadicadoAutocompleteRequestDto request,                    │
│ CancellationToken cancellationToken)                                     │
│                                                                          │
│ Valida request y claims defaulalias/usuarioid con IClaimValidationService│
│ request/claim inválido → 400.                                            │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoService.GetAutocompleteAsync(...)         │
│ Delega en IConsultaPreviaRadicadoAutocompleteService.                    │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoAutocompleteService.GetAutocompleteAsync( │
│ long idPlantilla, string nombreCanonico, request, string defaultDbAlias, │
│ long usuarioId, string requestId, CancellationToken cancellationToken)   │
│                                                                          │
│ idPlantilla>0; nombre requerido; tipo entrante|saliente; contexto vacío; │
│ limite 1..50 (default 20); alias requerido; usuarioId>0.                 │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoEstructuraService.GetEstructuraAsync(...) │
│ [CÓDIGO] ConsultaPreviaRadicadoEstructuraRepository                      │
│          .GetCamposEstructuraAsync(...)                                  │
│                                                                          │
│ detalle_plantilla_radicado filtrada por idPlantilla; lee visibilidad y   │
│ comportamiento. CampoSistema se deriva con CASE cerrado conforme legacy. │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoAutocompleteCatalog.Resolve(...)          │
│ [CÓDIGO] ConsultaPreviaRadicadoFieldResolver.ResolveAllowedFields(...)   │
│ Metadata + catálogo v1 + allowlist. Dinámico: visible, campo_sistema=0,  │
│ DIGITACION y nombre físico seguro. null no autoriza.                     │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
                         ┌───────────────────┐
                         │ [CONCEPTO] ¿Hay  │
                         │ policy/provider? │
                         └─────────┬─────────┘
                              SÍ  │  NO → 400 AUTOCOMPLETE_NO_HABILITADO
                                  ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] IConsultaPreviaRadicadoAutocompleteProvider.GetValuesAsync(...) │
│ distinct_values → ConsultaPreviaRadicadoDistinctValuesProvider           │
│ radicado → ConsultaPreviaRadicadoNumberProvider                          │
│ remitente → ConsultaPreviaRadicadoRemitenteProvider / r.Remitente_Cor    │
│ destinatario → ConsultaPreviaRadicadoDestinatarioProvider /              │
│                r.Destinatario_Cor; ambos sin IDs técnicos legacy.        │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoAutocompleteRepository                    │
│          .GetDistinctValuesAsync(query, alias, requestId, token)          │
│                                                                          │
│ rad_gestion AS r; plantilla; tipo 1|2; no nulos/vacíos; LIKE @texto;     │
│ DISTINCT; Value ASC; limit+1; RawParameters; sin COUNT.                   │
└──────────────────────────────────┬───────────────────────────────────────┘
                                   ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ [CÓDIGO] ConsultaPreviaRadicadoAutocompleteResponseDto                   │
│ 200 con items [{value,label}] o items []; hasMore real.                  │
│ 400 para contrato/claims/campo/estrategia.                               │
│ 500 repository/unexpected sanitizado.                                    │
└──────────────────────────────────────────────────────────────────────────┘
```

## Decisiones y caminos alternativos

| Decisión | Verdadero | Falso |
|---|---|---|
| JWT válido | Controller | 401 middleware |
| Claims válidos | Servicio | 400 `AutocompleteClaimRequired` |
| Request válido | Estructura | 400 `AutocompleteRequestInvalido` |
| Campo en estructura | Catálogo | 400 `AutocompleteCampoNoPermitido` |
| Metadata y policy autorizan | Provider | 400 `AutocompleteNoHabilitado` |
| Texto tiene al menos 2 caracteres | Provider | 400 `AutocompleteRequestInvalido` |
| Provider registrado | Repository | 400 `AutocompleteNoHabilitado` |
| Hay datos | 200 `ok` | 200 `empty`, `items=[]` |
| Acceso a datos correcto | Respuesta | 500 `AutocompleteRepositoryError` |

No existe bifurcación por rol, policy funcional, 403 o 404 en esta operación.

## Fuente física y filtros

`ConsultaPreviaRadicadoAutocompleteRepository.GetDistinctValuesAsync` usa:

- `TableName = "rad_gestion AS r"`;
- `RawSelect = "DISTINCT CAST({columna autorizada} AS CHAR) AS Value"`;
- plantilla mediante `@idPlantilla`;
- tipo mediante `@tipoCodigo`: 1 entrante, 2 saliente;
- valor no nulo y no vacío;
- `LIKE @texto` cuando existe texto;
- `Value ASC`, `Limit=query.Limite+1`, alias obtenido del claim;
- `RawParameters` para los valores del cliente y ningún `COUNT`.

La columna proviene de `ConsultaPreviaRadicadoFieldResolver`, nunca del request. `IDapperCrudEngine.GetAllAsync` no recibe `CancellationToken`: el token se comprueba antes de la llamada, pero no existe cancelación SQL activa demostrada.

## Campos y providers

| Campo | Estrategia/estado |
|---|---|
| `radicado` | Provider especializado; `r.Consecutivo_Rad` |
| `codigoBarras` | `distinct_values` |
| `fechaRadicacion` | Sin autocomplete; control `date` |
| `remitente` | Provider especializado; `r.Remitente_Cor` |
| `destinatario` | Provider especializado; `r.Destinatario_Cor` |
| `cargoDestinatario`, `areaDestinatario`, `asunto` | `distinct_values` |
| `expedienteRelacionado`, `descripcionTramite` | `distinct_values` |
| Dinámico autorizado | `distinct_values` |

## Casos de uso

### CU-01 Obtener metadata

`ConsultaPreviaRadicadoEstructuraService.GetEstructuraAsync` publica `control=autocomplete` solo si campo, policy y provider coinciden. Fecha conserva `date`; remitente y destinatario publican autocomplete mediante sus providers especializados.

### CU-02 Buscar sugerencias

Cliente autenticado → controller → fachada → servicio → catálogo/resolvedor → provider → repository → `{value,label}`.

### CU-03 Cero resultados

Retorna 200, `items=[]`, `hasMore=false`, `meta.status=empty`.

### CU-04 Rechazar campo

Campo inexistente, invisible, sistema nulo/no dinámico, comportamiento distinto, nombre inseguro o provider ausente retorna 400 sin consultar valores.

### CU-05 Aplicar sugerencia

El cliente usa `item.value` como `Filtros[].Valor` con el mismo `nombreCanonico`. El E2E real verificó este recorrido con plantilla 67, tipo entrante y `radicado`.

## Inventario de símbolos

| Tipo | Repositorio / archivo | Símbolo | Firma o responsabilidad |
|---|---|---|---|
| Endpoint | DocuArchi.Api / `ConsultaPreviaRadicadoController.cs` | `GetAutocompleteAsync` | `(long,string,request,CancellationToken)` |
| DTO | MiApp.DTOs / `ConsultaPreviaRadicadoDtos.cs` | `ConsultaPreviaRadicadoAutocompleteRequestDto` | `Tipo`, `Texto`, `Limite`, `Contexto` |
| DTO | MiApp.DTOs / misma ruta | `ConsultaPreviaRadicadoAutocompleteResponseDto` | `NombreCanonico`, `Items`, `HasMore` |
| Interfaz | MiApp.Services / `IConsultaPreviaRadicadoAutocompleteService.cs` | `IConsultaPreviaRadicadoAutocompleteService` | Contrato de aplicación |
| Servicio | MiApp.Services / `ConsultaPreviaRadicadoAutocompleteService.cs` | `GetAutocompleteAsync` | Validación y orquestación |
| Catálogo | MiApp.Services / `ConsultaPreviaRadicadoAutocompleteCatalog.cs` | `Resolve` | Política híbrida v1 |
| Resolvedor | MiApp.Services / `ConsultaPreviaRadicadoFieldResolver.cs` | `ResolveAllowedFields` | Allowlist compartida |
| Provider | MiApp.Services / `ConsultaPreviaRadicadoAutocompleteProviders.cs` | `ConsultaPreviaRadicadoDistinctValuesProvider` | Históricos distintos |
| Provider | MiApp.Services / misma ruta | `ConsultaPreviaRadicadoNumberProvider` | Radicado especializado |
| Provider | MiApp.Services / misma ruta | `ConsultaPreviaRadicadoRemitenteProvider` | Valida `remitente` / `r.Remitente_Cor` |
| Provider | MiApp.Services / misma ruta | `ConsultaPreviaRadicadoDestinatarioProvider` | Valida `destinatario` / `r.Destinatario_Cor` |
| Repository | MiApp.Repository / `ConsultaPreviaRadicadoAutocompleteRepository.cs` | `GetDistinctValuesAsync` | QueryOptions y Dapper |
| Repository | MiApp.Repository / `ConsultaPreviaRadicadoEstructuraRepository.cs` | `GetCamposEstructuraAsync` | Metadata de plantilla |
| DI | DocuArchi.Api / `ConsultaPreviaRadicadoServiceCollectionExtensions.cs` | `AddConsultaPreviaRadicado` | Grafo completo |

## HTTP reales

| HTTP | Código/resultado |
|---|---|
| 200 | `ok` o `empty` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_REQUEST_INVALIDO` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_CLAIM_REQUIRED` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_CAMPO_NO_PERMITIDO` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_NO_HABILITADO` |
| 401 | Middleware `[Authorize]` |
| 500 | `CONSULTA_PREVIA_AUTOCOMPLETE_REPOSITORY_ERROR` |
| 500 | `CONSULTA_PREVIA_AUTOCOMPLETE_UNEXPECTED` |

## Anclas revisadas

Las líneas corresponden al árbol de trabajo revisado y sirven como evidencia puntual; la prueba estructural debe resolver los símbolos sin depender de números de línea.

- `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs:182`: endpoint.
- `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs:50`: request; línea 59: response.
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteService.cs:9`: servicio.
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteCatalog.cs:28`: catálogo.
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Fields/ConsultaPreviaRadicadoFieldResolver.cs:13`: resolvedor.
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteProviders.cs:6`: distinct; línea 29: radicado.
- `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs:29`: repository.

## Verificación y límites

- Suite focal `FullyQualifiedName~Autocomplete`: 67 aprobadas, 0 fallidas.
- Builds DTOs, Models, Repository, Services y API: 0 errores.
- E2E matricial real: 1 aprobada, 0 fallidas, 0 omitidas. Nueve campos recorrieron estructura → autocomplete → query con HTTP 200; `remitente` usó semilla EMS. Fecha conservó `date` y HTTP 400 de autocomplete esperado. Evidencia en `Tools/e2e-agent/reports/scrum-406-todos-campos-fijos/summary.json`.
- La futura prueba estructural documental valida existencia y correspondencia de símbolos; por sí sola no demuestra fidelidad conductual completa ni cobertura total.

## Frontera frontend

El frontend solo envía `idPlantilla`, `nombreCanonico`, `tipo`, `texto`, `limite` y `contexto:{}`. La integración prevista se aísla en `src/modules/radicacion/consulta`; `documentalWorkbench`, `CampoPlantillaDTO` y el renderer/hook legacy quedan fuera de esa implementación.
