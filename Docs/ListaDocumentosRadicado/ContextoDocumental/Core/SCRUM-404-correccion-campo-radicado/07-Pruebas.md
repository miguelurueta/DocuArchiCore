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

### E2E WORKFLOW dirigido

Fixture real ejecutado contra el binario local compilado, con autenticación y bases configuradas:

```text
Radicado=2400466700011 | IdRutaWorkflow=9 | IdTareaWorkflow=879
```

GET de contexto: HTTP 200, `RequestId=0HNOF9O6060QV:00000002`, `nombreGabinete=CONTABIL`, `campoRadicado=ENLASE`, `idTareaWorkflow=879` y `businessKey=2400466700011`.

POST de listado: HTTP 200, `Total=3`; documentos `15219`, `15221` y `15222`, todos con `NOMBRE_GABINETE=CONTABIL` y `ENLASE=2400466700011`. El request omitió `NombreGabinete` y `CampoRadicado`.

La evidencia histórica de build corresponde al gate multirrepositorio. Una reconstrucción local puede quedar bloqueada cuando `DocuArchi.Api` se encuentra adelantado respecto de los repositorios paralelos de Email; esa dependencia no pertenece a SCRUM-404 y no se replica en este cambio.

Las credenciales, JWT y cadenas de conexión no se incluyen en evidencia.
