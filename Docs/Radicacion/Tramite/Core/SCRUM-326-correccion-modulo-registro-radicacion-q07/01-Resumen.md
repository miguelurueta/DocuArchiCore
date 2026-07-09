# SCRUM-326 - Correccion ModuloRegistro Radicacion Q07

## SCRUM

SCRUM-326

## Modulo

Radicacion / Tramite / Registrar radicacion entrante.

## Objetivo

Corregir el fallo transaccional Q07 donde `Descripcion_tipo_radicacion` se usaba como `MODULO_REGISTRO`. Las modalidades funcionales `RADICACION SIMPLIFICADA`, `RADICACION INTERNA` y `RADICACION PUBLICA` deben seguir existiendo como configuracion de plantilla, pero Q07 debe persistir siempre el modulo tecnico de auditoria `RADICACION`.

## Diagnostico

El endpoint `POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1` puede recibir `TipoPlantillaRadicado.IdTipoPlantillaRdicado = 2` e `IdPlantilla = 67`. La configuracion de plantilla retorna `Descripcion_tipo_radicacion = RADICACION SIMPLIFICADA`. Antes de este ajuste, el service pasaba esa descripcion al repository como `moduloRegistro`; `RegistroLogRespuestalBuilder` rechazaba el valor porque Q07 solo admite el modulo tecnico `RADICACION`.

## Decision

- `Descripcion_tipo_radicacion`: modalidad funcional de radicacion.
- `MODULO_REGISTRO`: modulo tecnico de auditoria.
- Valor canonico de Q07: `RADICACION`.

## Repos Impactados

| Repo | Alcance |
|---|---|
| MiApp.Models | Aliases defensivos en `AuditModuleCatalog`. |
| MiApp.Services | `RegistrarRadicacionEntranteService` envia `AuditModuleCatalog.Radicacion` a repository. |
| DocuArchiCore | Tests, OpenSpec y documentacion tecnica. |
| MiApp.Repository | Sin cambio funcional; builder conserva frontera fuerte y queda cubierto por pruebas. |
| DocuArchi.Api | Sin cambio de contrato ni controller. |
| MiApp.DTOs | Sin cambio de DTO publico. |

## Compatibilidad Legacy VB

El legacy VB registraba `MODULO_REGISTRO = 'RADICACION'` en `ra_log_respuesta_radicado` para los flujos principales de radicacion. SCRUM-326 mantiene ese contrato.

