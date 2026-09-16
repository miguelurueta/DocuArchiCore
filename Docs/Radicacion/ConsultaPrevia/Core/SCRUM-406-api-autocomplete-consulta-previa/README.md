# SCRUM-406 — API de autocomplete para Consulta Previa

## Alcance implementado

SCRUM-406 agrega un endpoint autenticado para obtener sugerencias de filtros de Consulta Previa sin permitir que el navegador controle alias, tabla, columna, provider o SQL. La autorización funcional combina metadata real de la plantilla, una política interna versionada y la allowlist física compartida con Query.

Documentos relacionados:

- [Flujo técnico](FLUJO-TECNICO-AUTOCOMPLETE.md).
- [Casos de uso](Diagramas/01-Casos-De-Uso.md), [secuencia](Diagramas/02-Secuencia.md), [estados](Diagramas/03-Estados.md) y [clases](Diagramas/04-Clases.md).
- [Inventario técnico AS-BUILT](10-Inventario-Tecnico.md).
- [Contrato ejecutable de diagramas](Diagramas/diagram-contract.json).
- `Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/PROMPT-FE-AUTOCOMPLETE-CONSULTA-PREVIA.md`.
- `Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md` (se actualiza contra el código estabilizado como gate final).
- `Tools/e2e-agent/docs/SCRUM-406-E2E-real.md`.

## Contrato HTTP

`POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete`

Seguridad: `[Authorize]`; `defaulalias` y `usuarioid` se extraen con `IClaimValidationService`. No existe una policy o bifurcación por rol adicional.

Request público:

```json
{
  "tipo": "entrante",
  "texto": "AB",
  "limite": 20,
  "contexto": {}
}
```

- `tipo`: obligatorio; `entrante` o `saliente`.
- `texto`: se normaliza con `Trim`; mínimo configurado: 2.
- `limite`: opcional; predeterminado 20; rango válido 1..50.
- `contexto`: obligatorio como objeto vacío en v1; cualquier clave produce 400.
- Las propiedades JSON desconocidas no agregan capacidades ni modifican identificadores internos.

Respuesta exitosa:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "nombreCanonico": "placa",
    "items": [
      { "value": "ABC123", "label": "ABC123" }
    ],
    "hasMore": false
  },
  "errors": [],
  "meta": {
    "status": "ok",
    "requestId": "...",
    "responseVersion": "1.0",
    "metadata": { "catalogVersion": "1" }
  }
}
```

Sin coincidencias se retorna 200, `items: []`, `hasMore: false` y `meta.status: empty`.

## Reglas de negocio y seguridad

1. Un campo dinámico requiere simultáneamente pertenencia a la plantilla, visibilidad, `CampoSistema=0`, `Comportamiento_Campo=DIGITACION`, nombre físico seguro y entrada en la política v1. `CampoSistema` se deriva en backend: los registros de `detalle_plantilla_radicado` son dinámicos salvo `CITARADICADO` y `FECHALIMITERESPUESTA`, clasificados como sistema, según el comportamiento legacy comprobado.
2. Los diez campos fijos permanecen clasificados. `fechaRadicacion` conserva control `date` y no habilita autocomplete.
3. `radicado` usa provider especializado y exige `r.Consecutivo_Rad`.
4. `remitente` y `destinatario` usan providers especializados que aceptan únicamente `r.Remitente_Cor` y `r.Destinatario_Cor`. Retornan el texto histórico como `value/label`; no reutilizan IDs técnicos ni contratos legacy.
5. Los demás campos fijos autorizados y dinámicos válidos usan `distinct_values`.
6. La fuente histórica es siempre `rad_gestion AS r`; se filtra por plantilla y `Tipo_radicado_plantilla` (`1` entrante, `2` saliente).
7. El texto viaja en `RawParameters`; los identificadores físicos proceden de allowlists del backend.
8. El Repository solicita `limite+1`, elimina duplicados y calcula `hasMore` sin ejecutar `COUNT`.
9. Los errores se sanitizan antes de responder; no deben exponer SQL, rutas, secretos, conexión o stack trace.

## Códigos HTTP reales

| HTTP | Código/causa |
|---|---|
| 200 | Resultados o colección vacía |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_REQUEST_INVALIDO` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_CLAIM_REQUIRED` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_CAMPO_NO_PERMITIDO` |
| 400 | `CONSULTA_PREVIA_AUTOCOMPLETE_NO_HABILITADO` |
| 401 | Middleware `[Authorize]` cuando no existe autenticación válida |
| 500 | `CONSULTA_PREVIA_AUTOCOMPLETE_REPOSITORY_ERROR` |
| 500 | `CONSULTA_PREVIA_AUTOCOMPLETE_UNEXPECTED` |

La operación no implementa 403, 404, 409, 422 ni 429.

## Requisito para frontend

El frontend debe consumir únicamente la metadata `control`/`autocomplete` y enviar `idPlantilla`, `nombreCanonico`, `tipo`, `texto`, `limite` y `contexto:{}`. Queda prohibido construir o enviar `defaultDbAlias`, tabla, columna, provider o SQL.

La integración debe quedar aislada en `src/modules/radicacion/consulta`; no debe modificar `documentalWorkbench`, `CampoPlantillaDTO`, el hook legacy ni su renderer. Los detalles y pruebas de regresión esperadas están en el prompt frontend relacionado.

## Inventario técnico

| Tipo | Repositorio | Ruta | Símbolo y firma principal | Relación |
|---|---|---|---|---|
| DTO | MiApp.DTOs | `DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs` | `ConsultaPreviaRadicadoAutocompleteRequestDto` | Entrada pública |
| DTO | MiApp.DTOs | misma ruta | `ConsultaPreviaRadicadoAutocompleteResponseDto` / `ConsultaPreviaRadicadoAutocompleteItemDto` | Respuesta `{value,label}` |
| DTO | MiApp.DTOs | misma ruta | `ConsultaPreviaRadicadoAutocompleteConfigDto` | Metadata aditiva |
| Modelo | MiApp.Models | `Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs` | `ConsultaPreviaRadicadoAutocompleteQuery`, `Result`, `Row` | Contrato interno |
| Controller | DocuArchi.Api | `Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | `GetAutocompleteAsync(long,string,request,CancellationToken)` | Claims, HTTP y fachada |
| Fachada | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs` | `GetAutocompleteAsync(...)` | Contrato de aplicación |
| Fachada | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs` | `GetAutocompleteAsync(...)` | Delegación |
| Servicio | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteService.cs` | `GetAutocompleteAsync(...)` | Validación y orquestación |
| Catálogo | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteCatalog.cs` | `Resolve(string,IReadOnlyList<...>)` | Política híbrida v1 |
| Resolvedor | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Fields/ConsultaPreviaRadicadoFieldResolver.cs` | `ResolveAllowedFields(...)` | Allowlist compartida Query/Autocomplete |
| Provider | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteProviders.cs` | `ConsultaPreviaRadicadoDistinctValuesProvider.GetValuesAsync(...)` | Valores históricos |
| Provider | MiApp.Services | misma ruta | `ConsultaPreviaRadicadoNumberProvider.GetValuesAsync(...)` | Radicado especializado |
| Provider | MiApp.Services | misma ruta | `ConsultaPreviaRadicadoRemitenteProvider.GetValuesAsync(...)` | Texto de `r.Remitente_Cor` |
| Provider | MiApp.Services | misma ruta | `ConsultaPreviaRadicadoDestinatarioProvider.GetValuesAsync(...)` | Texto de `r.Destinatario_Cor` |
| Repository | MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs` | `GetDistinctValuesAsync(query,alias,requestId,CancellationToken)` | QueryOptions/Dapper |
| Repository | MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraRepository.cs` | `GetCamposEstructuraAsync(...)` | Lee comportamiento y deriva `CampoSistema` con `CASE` cerrado |
| DI | DocuArchi.Api | `Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs` | `AddConsultaPreviaRadicado(...)` | Registra grafo completo |
| Errores | MiApp.Services | `Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs` | códigos `Autocomplete*` | HTTP estable |

## Verificación ejecutada

- Suite focal: `dotnet test ... --filter "FullyQualifiedName~Autocomplete" --no-restore` → 67 aprobadas, 0 fallidas.
- Builds ordenados de `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` y `DocuArchi.Api` → 0 errores.
- Host API: advertencia preexistente `NU1903` para `Microsoft.OpenApi 2.3.0`.
- E2E matricial real: 1 aprobada, 0 fallidas, 0 omitidas; nueve campos ejecutaron estructura → autocomplete → query con HTTP 200. `remitente` usó semilla `EMS`. `fechaRadicacion` conservó control `date` y rechazó autocomplete con HTTP 400 esperado.
- Contrato documental SCRUM-406: 4 aprobadas, 0 fallidas, 0 omitidas; valida los cuatro diagramas requeridos y referencias estructurales contra código compilado.

## Riesgos y pendientes

1. Debe resolverse o aceptarse formalmente la vulnerabilidad reportada para `Microsoft.OpenApi 2.3.0`.
2. La revisión arquitectónica y el checkpoint explícito siguen siendo gates previos a publicación/merge.
