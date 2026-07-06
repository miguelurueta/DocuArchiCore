SCRUM: SCRUM-321
Modulo: Radicacion / Tramite
Objetivo: exponer una API backend para enviar un radicado activo de gestion documental a pendiente mediante transicion estricta `estado = 0` a `estado = 1`.

## Alcance

- Nueva ruta: `POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente`.
- Contrato: `AppResponses<EnviarRadicadoPendienteResponseDto>`.
- Claims requeridos: `defaulalias`, `usuarioid`.
- Persistencia sobre `ra_rad_estados_modulo_radicacion`.
- Update condicionado por `id_estado_radicado`, `estado = 0`, `id_usuario_radicado` y `system_plantilla_radicado_id_Plantilla`.

## Repos Impactados

| Repo | Impacto |
|---|---|
| DocuArchi.Api | Controller y DI modular |
| MiApp.DTOs | Request/response DTO |
| MiApp.Services | Caso de uso, validaciones funcionales y sanitizacion |
| MiApp.Repository | Consulta y update parametrizado |
| DocuArchiCore | Tests, OpenSpec, E2E y documentacion |

No se creo modelo nuevo en `MiApp.Models`; la operacion usa la tabla existente y un row interno del repositorio.

## Documentacion Relacionada

Se revisaron las carpetas tecnicas previas de `Docs/Radicacion/Tramite/Core/` para SCRUM-318, SCRUM-319 y SCRUM-320. Esta carpeta documenta el nuevo caso de mutacion que complementa listado, estado activo y contador.
