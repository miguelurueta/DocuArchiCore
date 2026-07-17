# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/Radicacion/Tramite/TramiteController.cs` | Controller | Recibir `fechaBase` opcional y delegar. | `idTipoTramite`, `fechaBase`, claim `defaulalias` | `AppResponses<FechaLimiteRespuestaDto>` | Modificado |
| `MiApp.Services` | `Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs` | Service | Calcular fecha limite desde fecha base opcional. | `idTipoTramite`, `defaultDbAlias`, `fechaBase` | `AppResponses<FechaLimiteRespuestaDto>` | Modificado |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/` | Tests | Cubrir fecha base, compatibilidad y sanitizacion. | Casos unitarios/contrato | Resultado xUnit | Modificado |

## Decisiones

- No se modifica `FechaLimiteRespuestaDto` para evitar riesgo en clientes con validacion estricta del shape JSON.
- No se modifica repository porque ya resuelve dias de vencimiento y feriados activos con la arquitectura existente.
- No se agrega DI porque no hay servicios nuevos.

## Compatibilidad

El parametro nuevo es query opcional. Los clientes actuales que solo envian `idTipoTramite` no requieren cambios.

