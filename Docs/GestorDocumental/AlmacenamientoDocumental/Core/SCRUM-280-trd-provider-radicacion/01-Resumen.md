# SCRUM-280 - Provider RADICACION para CabinetIndex

## Objetivo

Implementar el provider interno `RADICACION` para resolver campos gobernados TRD del `CabinetIndex` durante el flujo de almacenamiento documental.

El provider consume las fuentes creadas en SCRUM-279 mediante `IRadicacionCabinetIndexSourceService` y genera un `StorageCabinetIndexResolution` compatible con el motor existente.

## Alcance

- Se agrega `RadicacionCabinetIndexProvider` en `MiApp.Services`.
- Se registra el provider en `AddStorageEngine(...)`.
- Se agrega `DefaultDbAlias` al contexto interno `CabinetIndexProviderExecutionContext`.
- Se propaga `DefaultDbAlias` desde `CabinetIndexProviderExecutionContextBuilder`.
- Se agregan pruebas focales de provider y DI.

## Fuera de alcance

- No se crean endpoints.
- No se modifican controllers.
- No se modifican DTOs publicos.
- No se modifica JSON publico.
- No se modifica SQL.
- No se crean repositories.
- No se modifica `Program.cs`.
- No se ejecuta E2E porque el cambio es un provider interno sin cambio de frontera HTTP ni flujo end-to-end nuevo.

## Repos afectados

| Repo | Cambio |
| --- | --- |
| `MiApp.Models` | Contexto interno del provider con `DefaultDbAlias`. |
| `MiApp.Services` | Provider RADICACION y propagacion de alias. |
| `DocuArchi.Api` | Registro DI en `AddStorageEngine(...)`. |
| `DocuArchiCore` | Pruebas, OpenSpec y documentacion tecnica. |

