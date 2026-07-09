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
| `RADICACION SIMPLIFICADA` | `RADICACION` |
| `RADICACION INTERNA` | `RADICACION` |
| `RADICACION PUBLICA` | `RADICACION` |
| `RADICACIÓN SIMPLIFICADA` | `RADICACION` |
| `RADICACIÓN INTERNA` | `RADICACION` |
| `RADICACIÓN PUBLICA` | `RADICACION` |
| otro modulo oficial o invalido | error controlado |

## Componentes

- `MiApp.Models/Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs`
- `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroLogRespuestalBuilder.cs`
- `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`
- `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`

## Prueba

`RegistrarRadicacionEntranteRepositoryTransactionTests` valida normalizacion a `RADICACION` y rechazo de modulos no pertenecientes a Radicacion.

## SCRUM-326

SCRUM-326 corrige el flujo de radicacion entrante para que `Descripcion_tipo_radicacion` se conserve como modalidad funcional de plantilla, pero no se use como `MODULO_REGISTRO` de Q07. El service valida que la descripcion exista y envia `AuditModuleCatalog.Radicacion`; el catalogo mantiene aliases defensivos para datos historicos o llamadas internas que aun envien modalidades.
