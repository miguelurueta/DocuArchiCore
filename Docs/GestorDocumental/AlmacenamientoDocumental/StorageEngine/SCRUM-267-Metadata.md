# SCRUM-267 Metadata

| Campo | Valor |
|---|---|
| Jira | SCRUM-267 |
| Cambio OpenSpec | `scrum-267-implementacion-extension-contrato-amacen` |
| Modulo | Gestor Documental / Almacenamiento Documental |
| Capacidad | Extension estable del contrato de almacenamiento para Cabinet Index Providers |
| Endpoint | `POST /api/gestor-documental/almacenamiento` |
| Propiedad nueva | `CabinetIndexSeed` |
| Fuente final de indices | `StorageContext.EffectiveCamposIndexacion` |
| Fuente de auditoria | `StorageContext.CabinetIndexResolution` |
| Fecha de documentacion | 2026-06-11 |

## Repos impactados

| Repo | Impacto |
|---|---|
| `DocuArchiCore` | OpenSpec, documentacion, fixtures E2E y pruebas. |
| `DocuArchi.Api` | Registro DI de servicios CabinetIndex. |
| `MiApp.DTOs` | Extension de `AlmacenarDocumentoRequest` y nuevo `CabinetIndexSeedEnvelope`. |
| `MiApp.Models` | Modelos internos de context, policy, resolution y ownership. |
| `MiApp.Services` | Validacion, resolucion, ownership, campos efectivos e integracion en orchestrator. |

## Archivos principales

| Archivo | Rol |
|---|---|
| `MiApp.DTOs/.../AlmacenarDocumentoRequest.cs` | Expone `CabinetIndexSeed` opcional. |
| `MiApp.DTOs/.../CabinetIndexSeedEnvelope.cs` | Envelope especializado. |
| `MiApp.Models/.../StorageContext.cs` | Transporta seed, context, resolution y campos efectivos. |
| `MiApp.Models/.../CabinetIndexProviderCatalogOptions.cs` | Opciones configurables del catalogo de providers. |
| `MiApp.Services/.../DocumentStorageOrchestrator.cs` | Ejecuta resolucion pre-validacion/pre-transaccion. |
| `MiApp.Services/.../StorageCabinetIndexProviderPolicyCatalog.cs` | Resuelve policy desde configuracion. |
| `MiApp.Services/.../CabinetIndexProviders/` | Servicios base del flujo. |
| `DocuArchi.Api/Program.cs` | Registra dependencias. |
| `DocuArchi.Api/appsettings.json` | Registra providers permitidos y reglas de payload/ownership. |

## Politicas aplicadas

- Backward compatible.
- `CabinetIndexSeed` opcional.
- Sin cambios de endpoint.
- Sin cambios en upload temporal.
- Sin propiedades raiz por provider.
- Sin nombres de providers hardcodeados en `StorageCabinetIndexPolicyResolver`.
- Sin SQL dinamico desde payload.
- Sin llamadas externas desde StorageEngine base.
- Sin transaccion durante resolucion de provider.
- Provider resuelto una sola vez.
- `BuildAsync` ejecutado una sola vez.
- `ProviderKey` usado como hint, no como seleccion directa.
- `EffectiveCamposIndexacion` es la fuente interna final.

## Documentacion relacionada

| Documento | Ruta |
|---|---|
| Arquitectura ticket | `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/02-Arquitectura.md` |
| Contrato API | `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/03-Contrato-API.md` |
| Pruebas | `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/08-Pruebas.md` |
| E2E | `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/09-E2E.md` |

## Estado de validacion

| Validacion | Estado |
|---|---|
| Build API | Correcto. |
| Tests CabinetIndex | 8/8 correctos. |
| OpenSpec validate | Valido. |
| E2E agente | Ejecutado con `Tools/e2e-agent`; `passed`, 6/6 pasos, 0 fallos. |

Evidencia E2E:

```text
Tools/e2e-agent/reports/api-e2e-auto-20260611T220733Z-almacenamiento/api-e2e-auto-20260611T220733Z.summary.json
Tools/e2e-agent/reports/api-e2e-auto-20260611T220733Z-almacenamiento/api-e2e-auto-20260611T220733Z.report.html
```
