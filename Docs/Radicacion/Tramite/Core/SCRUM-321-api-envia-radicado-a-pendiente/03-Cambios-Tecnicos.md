| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/Tramite/RadicacionPendientesController.cs` | Endpoint | `EnviarPendiente` valida claims y delega al service | `idEstadoRadicado`, body opcional, claims | `ActionResult<AppResponses<EnviarRadicadoPendienteResponseDto>>` | Frontera HTTP |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs` | DI | Registra service/repository | `IServiceCollection` | Servicios registrados scoped | Composicion |
| MiApp.DTOs | `DTOs/Radicacion/Tramite/EnviarRadicadoPendienteDtos.cs` | DTO | Request y response publicos | `Motivo` opcional | Estado anterior/actual y destino | Contrato API |
| MiApp.Services | `Service/Radicacion/Tramite/EnviarRadicadoPendienteService.cs` | Service | Orquesta validaciones y transicion | Usuario gestion, alias, id estado | `AppResponses<EnviarRadicadoPendienteResponseDto>` | Caso de uso |
| MiApp.Repository | `Repositorio/Radicador/Tramite/EnviarRadicadoPendienteRepository.cs` | Repository | Consulta registro y update estricto | Id estado, plantilla, usuario radicador, alias | Filas afectadas | Persistencia parametrizada |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/*` | Tests | Cubre controller, service y repository | Mocks y QueryOptions capturados | 19 tests focales PASS | Verificacion |

## Persistencia

Tabla: `ra_rad_estados_modulo_radicacion`.

Columnas relevantes:

| Columna | Uso |
|---|---|
| `id_estado_radicado` | Identificador del registro |
| `consecutivo_radicado` | Dato de respuesta |
| `estado` | Origen `0`, destino `1` |
| `id_usuario_radicado` | Validacion de pertenencia |
| `system_plantilla_radicado_id_Plantilla` | Validacion de plantilla default |

El update usa `QueryOptions.UpdateValues = { estado = 1 }` y `QueryOptions.Filters` con `estado = 0`. No se usa SQL concatenado con valores dinamicos.

## Seguridad

- `usuarioid`, `defaulalias`, plantilla y radicador no se aceptan por body ni query.
- El usuario radicador se resuelve desde `IRemitDestInternoR`.
- La plantilla default se resuelve desde `ISystemPlantillaRadicadoR`.
- Errores publicos son sanitizados y contienen `requestId`.
