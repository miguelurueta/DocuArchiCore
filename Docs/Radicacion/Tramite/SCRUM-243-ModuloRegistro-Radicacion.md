# SCRUM-243 - ModuloRegistro en Radicacion

## Regla

Radicacion usa `RADICACION` como modulo oficial de auditoria.

`RADICACION` no es `sourceModule` valido para Delete. Es un modulo de auditoria/radicacion, no una rama funcional de eliminacion documental.

## Normalizacion

| Entrada | Resultado |
|---|---|
| null o vacio | `RADICACION` |
| `RADICACION` | `RADICACION` |
| `Radicacion` | `RADICACION` |
| `radicacion` | `RADICACION` |
| `RADICACIÓN` | `RADICACION` |
| otro modulo oficial o invalido | error controlado |

## Componentes

- `MiApp.Services/Service/Radicacion/Tramite/RegistroLogRespuestalBuilder.cs`
- `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`

## Prueba

`RegistrarRadicacionEntranteRepositoryTransactionTests` valida normalizacion a `RADICACION` y rechazo de modulos no pertenecientes a Radicacion.
