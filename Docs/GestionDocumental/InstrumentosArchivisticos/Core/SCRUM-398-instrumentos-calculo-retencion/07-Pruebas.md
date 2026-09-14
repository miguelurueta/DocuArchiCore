# Pruebas

Documento canónico de pruebas. El detalle ejecutable y evidencias se mantiene en [05-Pruebas.md](05-Pruebas.md).

| Prueba | Comando | Resultado |
|---|---|---|
| Focal retención | `dotnet test ... --filter InstrumentoArchivisticoRetencionTests` | 10 aprobadas tras agregar validación DI |
| Contrato documental | `dotnet test ... --filter FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests` | 4 aprobadas, 0 fallidas |
| E2E real | `npm.cmd --prefix Tools/e2e-agent test -- test/scrum398RetencionInstrumentos.live.e2e.test.js` | 1 aprobada, 0 fallidas, 0 omitidas |

Datos E2E descubiertos sin mutación: TRD por serie y TVD por subserie activas. Evidencia: [payload real](Evidencias/e2e-real-payload.json). No quedan pruebas obligatorias omitidas; la reconstrucción multi-repo y los gates de publicación se ejecutan en la fase de publish.
