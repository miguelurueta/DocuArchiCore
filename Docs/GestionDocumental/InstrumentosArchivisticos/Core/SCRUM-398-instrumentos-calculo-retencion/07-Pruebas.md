# Pruebas

Documento canónico de pruebas. El detalle ejecutable y evidencias se mantiene en [05-Pruebas.md](05-Pruebas.md).

| Prueba | Comando | Resultado |
|---|---|---|
| Focal retención | `dotnet test ... --filter InstrumentoArchivisticoRetencionTests` | 10 aprobadas tras agregar validación DI |
| Contrato documental | `dotnet test ... --filter FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests` | 4 aprobadas, 0 fallidas |
| E2E real | `npm.cmd --prefix Tools/e2e-agent test -- test/scrum398RetencionInstrumentos.live.e2e.test.js` | 1 aprobada, 0 fallidas, 0 omitidas |

Datos E2E descubiertos sin mutación: TRD por serie y TVD por subserie activas. Evidencia: [payload real](Evidencias/e2e-real-payload.json). No quedan pruebas obligatorias omitidas en la validación local.

## Resultado de CI durante la publicación

Los PR se publicaron el 14 de septiembre de 2026. GitHub Actions no ejecutó la reconstrucción remota: inicialmente la cuenta reportó límite o facturación pendiente y, al reintentar dentro de la ventana pública temporal, `actions/checkout` rechazó el `MULTIREPO_READ_TOKEN`. Este resultado se registra como bloqueo de infraestructura, no como prueba aprobada ni como fallo funcional. Los merges administrativos se sustentaron en el build completo local, las 14 pruebas focales/documentales y la E2E real documentada arriba. Los cinco repositorios fueron verificados nuevamente con visibilidad `PRIVATE` al cerrar la ventana.
