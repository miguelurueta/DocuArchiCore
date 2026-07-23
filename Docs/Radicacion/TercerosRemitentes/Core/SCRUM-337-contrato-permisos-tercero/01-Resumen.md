# SCRUM-337 - Contrato De Permisos Tercero

SCRUM: `SCRUM-337`
Modulo: Radicacion / TercerosRemitentes
Objetivo: asegurar que el contrato backend de terceros/remitentes exponga y aplique permisos JWT reales para adicionar, editar y eliminar.

## Repos Impactados

| Repo | Impacto |
|---|---|
| `DocuArchi.Api` | Actualiza controller y DI modular |
| `MiApp.DTOs` | Reutiliza contrato de permisos como `TerceroPermisosDto` |
| `MiApp.Services` | Agrega servicio de permisos y ajusta `CurrentUserService.HasPermission` |
| `DocuArchiCore` | Pruebas, documentacion y OpenSpec |

No se crean modelos ni repositorios nuevos. Los permisos salen de claims JWT existentes.

## Claims

| Accion | Claim |
|---|---|
| Adicionar tercero | `ra.interna.tercero.adicionar` |
| Editar tercero | `ra.interna.tercero.editar` |
| Eliminar tercero | `ra.interna.tercero.eliminar` |

## Flujo Funcional

1. Login/modulo carga permisos RA desde `perfilar_usuario_radicador`.
2. `RadicacionClaimsBuilder` emite claims `DocuArchiClaimTypes.permisos`.
3. Frontend llama endpoints de terceros con Bearer JWT.
4. Backend valida `defaulalias` y permisos requeridos.
5. El formulario responde `Permisos` con flags derivados del JWT.
6. Crear, editar, eliminar y autocomplete no confian en flags enviados por frontend.

## Riesgos Residuales

- No se ejecuto E2E con ambiente real porque no hay datos/ambiente vivo disponible en esta sesion.
- Los warnings de NuGet/OpenAPI/nullability existentes no se corrigen en este SCRUM.
