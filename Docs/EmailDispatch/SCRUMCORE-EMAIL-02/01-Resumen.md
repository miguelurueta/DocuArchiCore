# SCRUMCORE-EMAIL-02 - Resumen

## Alcance

SCRUM-241 implementa la capa Repository y, mediante la ampliacion autorizada, el servicio de registro atomico del Email Dispatch Engine. `IServicioCorreo.RegistrarEnvioAsync` valida la solicitud, recupera el envio original en reintentos y registra outbox e idempotencia en una sola transaccion. La DI modular queda en `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs`.

No se implementa API, controller, worker, envio real de correo, Azure ACS, Certimail, webhook, queue producer, ni cambios de tablas.

## Componentes Implementados

| Componente | Ruta |
|---|---|
| Interface repository | `MiApp.Repository/Repositorio/Email/IRepositorioCorreo.cs` |
| Implementacion repository | `MiApp.Repository/Repositorio/Email/RepositorioCorreo.cs` |
| Registro atomico repository | `MiApp.Repository/Repositorio/Email/RepositorioCorreo.Transactions.cs` |
| Transaccion del motor | `MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.Transactions.cs` |
| Servicio y contrato | `MiApp.Services/Service/Email/ServicioCorreo.cs` |
| Health check repository | `MiApp.Repository/Repositorio/Email/RepositorioCorreoHealthCheck.cs` |
| DI modular API | `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` |
| Llamada de alto nivel | `DocuArchi.Api/Program.cs` |

## PRs Relacionados

Referencias historicas de la fase inicial; no acreditan publicacion de la ampliacion ni de este cierre local. La matriz de impacto vigente esta en `openspec/changes/scrum-241-dapper-repositorio-email-service/sync.md`.

| Repo | PR |
|---|---|
| MiApp.Models | https://github.com/miguelurueta/MiApp.Models/pull/78 |
| MiApp.Repository | https://github.com/miguelurueta/MiApp.Repository/pull/107 |
| DocuArchi.Api | https://github.com/miguelurueta/DocuArchi.Api/pull/144 |
| DocuArchiCore | https://github.com/miguelurueta/DocuArchiCore/pull/375 |

## Compatibilidad

El repository usa los modelos Email alineados al DDL canonico de `Docs/DataModel/StorageEngine-Tables.md` y preserva compatibilidad con SCRUMCORE-EMAIL-240.
