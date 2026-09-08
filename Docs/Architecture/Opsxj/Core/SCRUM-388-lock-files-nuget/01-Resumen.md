# SCRUM-388 — Lock files NuGet y restore reproducible

## Objetivo

Garantizar que la misma unidad de integración Git y el SDK `10.0.302` restauren el mismo grafo de paquetes localmente y en CI.

## Alcance

El cambio versiona la política `RestorePackagesWithLockFile`, cinco archivos `packages.lock.json`, `NuGet.config`, el perfil de validación, el preflight local, el workflow reutilizable, pruebas y artefactos OpenSpec.

Los PRs satélite son [DocuArchi.Api #206](https://github.com/miguelurueta/DocuArchi.Api/pull/206), [MiApp.Services #265](https://github.com/miguelurueta/MiApp.Services/pull/265) y [MiApp.Repository #160](https://github.com/miguelurueta/MiApp.Repository/pull/160). El PR de integración es [DocuArchiCore #544](https://github.com/miguelurueta/DocuArchiCore/pull/544).

## Exclusiones

No cambia endpoints HTTP, controllers, DTOs, modelos, servicios de negocio, repositorios, DI, fuentes privadas, secretos ni dependencias de negocio. `DocuArchiCore.Abstractions`, `MiApp.DTOs` y `MiApp.Models` no tienen `PackageReference` y no reciben locks vacíos.
