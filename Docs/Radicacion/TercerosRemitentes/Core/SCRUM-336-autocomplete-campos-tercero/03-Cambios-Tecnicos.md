# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `AutocompleteCampo` expone API REST y valida claim | `TerceroCampoAutocompleteRequestDto` | `AppResponses<List<TerceroCampoAutocompleteOptionDto>>` | API |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTOs | Request y option DTO especificos | `IdScript`, `NombreCampo`, `TextoBuscado` | `IdValue`, `TexValue` | Contrato |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | Valida request, script, metadata y campo permitido | request, alias, requestId, usuarioId | AppResponses tipado | Caso de uso |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | Repository | Consulta opciones con `QueryOptions` | plantilla, campo validado, texto, limite | lista de opciones | Persistencia |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests | Pruebas focales de controller/service/repository | mocks y QueryOptions capturado | 48 tests pasan | Calidad |

## Persistencia

La tabla se resuelve desde `SolicitaScriptFormularioAsync`. La columna se toma de `CAMPOS_PLANTILLA_VALIDACION_PQR` despues de validar que pertenece al `idScript`. El repository vuelve a validar ambos identificadores antes de construir la consulta.

Consulta conceptual:

```sql
SELECT DISTINCT <campo> AS IdValue, <campo> AS TexValue
FROM <plantilla>
WHERE <campo> IS NOT NULL
AND TRIM(<campo>) <> ''
AND <campo> LIKE @textoBuscado
ORDER BY <campo> ASC
LIMIT 10
```

`@textoBuscado` se arma como prefijo normalizado.
