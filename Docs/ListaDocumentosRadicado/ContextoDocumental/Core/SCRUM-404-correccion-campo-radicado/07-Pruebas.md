# Pruebas y evidencia

## Build

Comando vigente de reconstrucción backend: `npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot .. -SyncMode none -NonInteractive`. El paquete Release adicional se generó con `opsxdeploy:publish-package` y pasó `opsxdeploy doctor`.

El gate ejecuta el equivalente multirrepositorio de `dotnet build` sobre los proyectos backend coordinados. Resultado observado: compilación aprobada, cero errores.

## Suite focal

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ListaDocumentosRadicadoServiceTests|FullyQualifiedName~ContextoDocumentalRadicadoTests"
```

Último gate ampliado `FullyQualifiedName~ListaDocumentosRadicado`: 34 superadas, 0 fallidas y 1 integración Testcontainers omitida explícitamente.

La cobertura incluye política ENLASE, selección explícita RADICACION/WORKFLOW en el POST, ausencia de fuente, claims, errores 404/409/500, deduplicación, contrato/DI, rechazo de índices funcionales, sólo lectura y sobrescritura de gabinete/campo manipulados.

## E2E live API

Runner: `Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js`.

- `2500496700021`: GET 200, `campoRadicado=ENLASE`; POST 200, un documento real.
- `2600496700085`: GET 404, `GD_DOCUMENT_CONTEXT_NOT_FOUND`; no produjo 500.
- Flujo live completo: 1 prueba superada, 0 fallidas, duración aproximada 54 segundos.

La ejecución posterior al ajuste contractual repitió el flujo con un POST que omite `NombreGabinete` y `CampoRadicado`: 1 prueba superada, 0 fallidas, 56.7 segundos. El backend resolvió ambos valores internamente.

Las credenciales, JWT y cadenas de conexión no se incluyen en evidencia.
