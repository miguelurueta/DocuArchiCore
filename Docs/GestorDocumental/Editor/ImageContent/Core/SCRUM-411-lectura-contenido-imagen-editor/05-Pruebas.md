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

Resultado: exit code `0`, 12 referencias documentales y `specificCoverageFound=false`. No existe un escenario declarativo específico ni un flow genérico que exprese upload→lectura autenticada→eliminada. La ejecución HTTP real queda impedida sin credenciales Bearer, tenant/base autorizada y fixture reversible; la cobertura alternativa son las 26 pruebas focales y las 42 pruebas de regresión Editor. No se declara E2E como ejecutado.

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

## E2E HTTP esperado

1. Subir PNG y capturar UID.
2. Leer con Bearer y comparar bytes/MIME.
3. Repetir sin token y comprobar 401.
4. Marcar fixture eliminado, comprobar 404 y revertir fixture.

El ciclo requiere credenciales y una base de prueba autorizada; si no están disponibles, se documentará el impedimento sin simular éxito.
