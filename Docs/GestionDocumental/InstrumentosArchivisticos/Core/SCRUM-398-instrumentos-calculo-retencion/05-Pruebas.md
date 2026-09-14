# Pruebas

Pruebas focales: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter InstrumentoArchivisticoRetencionTests`.

La suite cubre TRD, TVD, ausencia de tiempos, fecha inválida, pertenencia serie-instrumento, filtros parametrizados, sanitización, ausencia de permiso manager y correlación.

## E2E vivo

El runner `Tools/e2e-agent/test/scrum398RetencionInstrumentos.live.e2e.test.js` se ejecuta de forma asistida con:

```powershell
Tools/e2e-agent/run-scrum398-real.ps1
```

O directamente contra una API disponible:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum398RetencionInstrumentos.live.e2e.test.js
```

Requiere credenciales JWT locales y conexión MySQL autorizada. Descubre sin mutaciones casos TRD, TVD y sin tiempo obligatorio; valida además fecha inválida, serie inexistente, acceso anónimo, correlación y ausencia de `unexpected_500`. No contiene `skip`: una precondición faltante falla la prueba.

Una corrida aprobada genera `Tools/e2e-agent/reports/scrum-398-retencion-live/summary.json` y `report.html`, sin credenciales, token, conexión ni SQL.

## Resultado ejecutado

Ejecución real: `2026-09-14T15:45:50.110Z`, resultado `passed`, duración total 45,1 s, 1 prueba aprobada, 0 fallidas y 0 omitidas.

| Escenario | HTTP | Resultado |
|---|---:|---|
| TRD con configuración real | 200 | gestión y central calculadas |
| TVD configurada en subserie real | 200 | gestión `null`, central calculada |
| Tiempo obligatorio no configurado | 200 | fechas `null` y warning |
| Fecha base inválida | 400 | `INSTRUMENTO_FECHA_BASE_INVALID` |
| Serie inexistente | 404 | `INSTRUMENTO_SERIE_NOT_FOUND` |
| Acceso anónimo | 401 | rechazado por autenticación |

Evidencias versionadas: [payload real](Evidencias/e2e-real-payload.json), [resumen](Evidencias/e2e-real.json) y [reporte HTML](Evidencias/e2e-real.html). La inspección automática reportó cero marcadores sensibles.

## Contrato automático de documentación

`InstrumentosArchivisticosDocumentationContractTests` descubre cada `diagram-contract.json` bajo `Docs/GestionDocumental/InstrumentosArchivisticos/Core`. Para SCRUM-398 el contrato declara explícitamente cuatro archivos requeridos; por tanto, un diagrama faltante falla aunque no sea descubierto por enumeración de Markdown.

La prueba valida bloques Mermaid cerrados y estructura propia de flowchart, secuencia, estados y clases. Mediante reflexión sobre assemblies compilados verifica tipos, propiedades, propietario del método, sobrecarga exacta, parámetros, nulabilidad y retorno. Los símbolos `EXT:` y `CONCEPT:` quedan excluidos; todo `CODE:` debe declararse en el contrato.

Comando:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests"
```

Resultado local del 2026-09-14: **4 aprobadas, 0 fallidas**. La prueba está integrada en `.github/workflows/reusable-multirepo-backend-build.yml`, paso `Validate documentation diagrams against compiled code`, cuando el plan incluye el perfil `docs`.

Límite: esta prueba demuestra existencia, estructura sintáctica soportada y correspondencia con metadatos compilados. No demuestra por sí sola fidelidad conductual completa, corrección semántica de cada flecha ni cobertura absoluta de casos de uso; esas propiedades requieren revisión arquitectónica y pruebas funcionales/E2E.
