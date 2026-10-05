# SCRUM-411 — Pruebas

> Evidencia histórica conservada. La evidencia consolidada, incluida la prueba estructural de diagramas, está en `07-Pruebas.md`.

## Automatizadas

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~EditorImageContent"
```

Resultado inicial registrado: exit code `0`; 26 superadas, 0 fallidas, 0 omitidas.

Cobertura: QueryOptions/empresa/DeletedAt/duplicados, normalización UID, MIME y tamaño, estados tipados, catálogo/sanitización, ruta/autorización, bytes/headers/ETag/304 y DI modular.

El filtro combinado de regresión Editor terminó con exit code `0`: 42 superadas, 0 fallidas, 0 omitidas.

## Inventario E2E

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-411 --format json
```

Resultado histórico: exit code `0`, 12 referencias documentales y `specificCoverageFound=false`. Posteriormente se añadió y ejecutó `scrum411EditorImageContent.live.e2e.test.js`; consultar la evidencia vigente en `07-Pruebas.md`.

## Regresión y validación final

### Build de solución

`dotnet build DocuArchiCore.sln --no-restore --verbosity minimal`: exit code `0`, 0 errores y 9 warnings preexistentes (incluye NU1903 de Microsoft.OpenApi y NU1510).

### Suite completa

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --verbosity minimal`: exit code `1`; 2058 superadas, 6 fallidas y 20 omitidas. Los seis fallos están fuera del diff de SCRUM-411:

- `ServiceSincronizaEditorDocumentImagesTests.SincronizaAsync_CuandoRepoOk_RetornaOk`.
- Dos casos de `InitialContentEditorControllerTests` por `HttpContext` nulo.
- Dos casos de `ConsultaPreviaRadicadoServiceTests` por expectativas/datos ajenos.
- `RespuestaRadicadoAnexoWriteRepositoryTests.RepositorySource_ShouldNotUseDirectSqlExecutionOrInterpolation` por archivo no localizado.

Las suites focales nuevas (`26/26`) y la regresión Editor (`42/42`) pasan. No se corrigieron fallos ajenos al alcance.

Pendientes de registrar al cierre: prompt review, docs review, `git diff --check` y reconstrucción final.

## Contrato documental estructural

`Scrum411DocumentationContractTests`: 4 pruebas superadas localmente. Valida inventario explícito de diagramas, sintaxis Mermaid focal, archivos fuente y firmas/propiedades compiladas mediante reflexión. Está integrado en el perfil CI `docs`; la ejecución remota queda pendiente de publicación.

## E2E HTTP implementado

El runner `Tools/e2e-agent/run-scrum411-real.ps1` levanta una API aislada y el test live autentica un usuario real, resuelve la base desde `defaulalias`, inspecciona el esquema, busca una fixture activa y ejecuta `401`, `400`, `404`, lectura binaria, ETag y concurrencia configurable entre 2 y 50 solicitudes.

La primera ejecución del 2026-10-05 detectó la proyección PascalCase incompatible. Después de corregirla, el E2E terminó con exit code `0`: validó `401`, `400`, `404`, `200`, `304`, 20 lecturas ausentes concurrentes y 20 lecturas positivas concurrentes. La fixture reversible fue eliminada y no quedaron escrituras de negocio.
