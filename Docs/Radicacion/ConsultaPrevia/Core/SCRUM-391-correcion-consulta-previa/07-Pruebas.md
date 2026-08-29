# Pruebas

| Validación | Comando | Resultado | Evidencia |
|---|---|---|---|
| Build | `dotnet build DocuArchiCore.sln --no-restore -v:q` | Aprobado, 0 errores. | Salida de build integrado. |
| Unitarias | `dotnet test ... --filter FullyQualifiedName~ConsultaPreviaRadicadoServiceTests` | Aprobado, 49/49. | Salida de pruebas focales. |
| E2E | `RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E=1 node --test Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js` | Obligatorio; valida el flujo real. | `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-*.json`. |

El Resultado E2E esperado es login `200`, preview `200`, no mutación del
origen, referencias especiales válidas y negativos `400`, `404` y `401`.
