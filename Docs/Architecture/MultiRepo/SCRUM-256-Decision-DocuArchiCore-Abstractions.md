# SCRUM-256 - Decision DocuArchiCore.Abstractions

## Decision

`DocuArchiCore.Abstractions` se preserva. No se elimina, no se renombra y no se migran contratos en SCRUM-256.

La razon es que contiene contratos de sesion productivos consumidos por `DocuArchi.Api`, `DocuArchiCore`, `MiApp.Services` y `MiApp.Repository`.

## Protected Contracts

| Contrato | Ubicacion | Decision | Motivo |
| --- | --- | --- | --- |
| `ISesionActual` | `DocuArchiCore.Abstractions\Security\ISesionActual.cs` | Preservar | Contrato base de sesion actual |
| `ISesionGeneral` | `DocuArchiCore.Abstractions\Security\ISesionGeneral.cs` | Preservar | Contrato general de sesion |
| `ISesionDocuArchi` | `DocuArchiCore.Abstractions\Security\ISesionDocuArchi.cs` | Preservar | Contrato de contexto DocuArchi |
| `ISesionGestionDocumental` | `DocuArchiCore.Abstractions\Security\ISesionGestionDocumental.cs` | Preservar | Contrato de Gestion Documental |
| `ISesionRadicacion` | `DocuArchiCore.Abstractions\Security\ISesionRadicacion.cs` | Preservar | Contrato de Radicacion |
| `ISesionWorkflow` | `DocuArchiCore.Abstractions\Security\ISesionWorkflow.cs` | Preservar | Contrato de Workflow |

## Consumers

| Proyecto | Evidencia | Decision |
| --- | --- | --- |
| `DocuArchi.Api` | ProjectReference a `DocuArchiCore.Abstractions`; DI registra `ISesion*` contra `SesionActual` | Sin cambios |
| `DocuArchiCore` | ProjectReference a `DocuArchiCore.Abstractions`; DI registra `ISesion*` contra `SesionActual` | Sin cambios |
| `MiApp.Services` | ProjectReference a `DocuArchiCore.Abstractions`; servicios consumen `ISesion*` | Sin cambios |
| `MiApp.Repository` | ProjectReference a `DocuArchiCore.Abstractions`; repositorios consumen `ISesionWorkflow`, `ISesionRadicacion`, `ISesionGestionDocumental` | Sin cambios |

## DI Evidence

`DocuArchiCore/Program.cs` conserva registros:

```text
AddScoped<ISesionActual>
AddScoped<ISesionGeneral>
AddScoped<ISesionDocuArchi>
AddScoped<ISesionGestionDocumental>
AddScoped<ISesionRadicacion>
AddScoped<ISesionWorkflow>
```

`DocuArchi.Api/Program.cs` conserva registros equivalentes contra `SesionActual`.

## Out Of Scope

No se realiza en este cambio:

- Migracion de `ISesion*`.
- Cambio de namespace de contratos.
- Movimiento a `DocuArchi.Contracts`.
- Cambio de DI de sesion.
- Cambio de login, sesion, autorizacion, rutas o contratos API.

## Future Recommendation

Crear un ticket separado para evaluar una migracion controlada:

```text
DocuArchiCore.Abstractions -> DocuArchi.Contracts
```

Ese futuro cambio debe incluir:

- Mapa de consumidores.
- Compatibilidad binaria/source.
- Plan de migracion por repositorio.
- Builds y pruebas cross-repo.
- Estrategia de versionamiento si se convierte en paquete compartido.

## Residual Risk

| Riesgo | Mitigacion |
| --- | --- |
| Confundir desacople de `DocuArchiCore.Web` con eliminacion de `Abstractions` | Este documento fija explicitamente que `Abstractions` permanece |
| Migracion futura rompa DI o servicios de sesion | Ejecutarla en ticket separado con pruebas de composicion |
