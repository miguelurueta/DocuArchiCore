# Pruebas

## Build

Comando:

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado obtenido: compilacion correcta, 163 advertencias, 0 errores. Las advertencias corresponden a nulabilidad, APIs obsoletas y compatibilidad Windows en codigo existente fuera del alcance SCRUM-305.

## Tests focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~OcrArtifactServicesTests|FullyQualifiedName~OcrDependencyInjectionTests"
```

Escenarios cubiertos:

| Test | Parametros principales | Resultado esperado |
|---|---|---|
| `DeliveryPolicy_PdfNormal_NoSolicitaPdfa` | `OutputPdfMode=pdf` | `Status=ready`, `PdfaRequested=false`. |
| `DeliveryPolicy_PdfaRequeridoYValido_RetornaPdfaReady` | `OutputPdfMode=pdfa`, `ValidatePdfa=true`, `IsValid=true` | `Status=pdfa_ready`. |
| `DeliveryPolicy_FalloPdfaConFailJob_FallaJob` | `PdfaFailureAction=fail_job` | `Status=failed`, error `OCR_PDFA_VALIDATION_FAILED`. |
| `DeliveryPolicy_FalloPdfaConDeliverPdfWithAlert_EntregaPdfConAlerta` | `PdfaFailureAction=deliver_pdf_with_alert` | `Status=ready_with_alert`, alerta `pdfa_validation_failed`. |
| `DeliveryPolicy_FalloPdfaConKeepTextOnly_ConservaTextoYReporte` | `PdfaFailureAction=keep_text_only` | Solo `plain_text` y `quality_report`. |
| `RetentionPolicy_ResuelvePoliticasEsperadas` | `default`, `success_minimal`, `failure_diagnostic`, `audit_full` | Flags de conservacion esperados. |
| `ArtifactStore_RegistraArtefactoConHashSinExponerRutaPublica` | Archivo temporal real, `ArtifactType=plain_text` | Hash SHA-256, persistencia en repo in-memory, `IsPubliclyAddressable=false`. |

## E2E real

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum305OcrArtifacts.e2e.test.js
```

El E2E ejecuta desde Node:

- `dotnet test --no-build` focal real contra `OcrArtifactServicesTests` y `OcrDependencyInjectionTests` despues del build.
- Lectura de codigo real en `MiApp.Services`, `MiApp.Repository` y `DocuArchi.Api`.
- Validacion de `DapperCrudEngine + QueryOptions` en repositorio.
- Validacion de ausencia de controller OCR publico.
- Validacion de documentacion tecnica.
- Consulta real de `ocrmypdf --version`.
- Generacion real de PDF/A con `ocrmypdf --output-type pdfa --skip-text Tools/e2e-agent/fixtures/files/small.pdf <temp>/small.pdfa.pdf` cuando la herramienta esta instalada.

## PDF/A

En esta estacion `ocrmypdf --version` responde `17.7.0`. Se ejecuto conversion real contra `Tools/e2e-agent/fixtures/files/small.pdf` y la herramienta reporto salida `PDF/A-2b`.

Si `ocrmypdf` no esta instalado, la validacion PDF/A completa no ejecutada queda documentada como limitacion tecnica. No se simula exito PDF/A.

## Swagger local

Comando ejecutado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
```

Resultado obtenido: `FAIL api:run`, error `swagger_unreachable` para `http://localhost:5022/swagger/v1/swagger.json`.

Impacto sobre SCRUM-305: no bloquea los contratos OCR porque este SCRUM no crea API publica, controller ni Swagger nuevo. El fallo queda como validacion local pendiente del entorno API general.
