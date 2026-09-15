# Pruebas y evidencia

## Automatizadas

Comando focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj -c Release --filter "FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~ContextoDocumental"
```

Resultado del 2026-09-15: 59 superadas, 0 fallidas, 1 omitida. La omitida es una integración Testcontainers preexistente marcada como pendiente; no se contabiliza como E2E aprobada.

## E2E live real de solo lectura

Prueba: `Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js`.

Recorrido probado: login real → JWT real → API local compilada → Controller → Services → Repository/Dapper → MySQL real.

```powershell
node --test Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js
```

Resultado real: 1 prueba superada, 0 fallidas, duración 12.15 s.

| Escenario | HTTP | Resultado |
|---|---:|---|
| Operacional positivo descubierto por ownership real | 200 | 1 fila; `requestId` presente |
| CONSULTA con fuente manipulada | 200 | 1 fila; política fail-closed |
| Gabinete manipulado | 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` |

Evidencia local sanitizada: `Tools/e2e-agent/reports/scrum-405-lista-documentos-radicado-operacional-live/summary.json`.

## Límite de certificación

No se ejecutó DELETE. No existía un fixture desechable creado por esta misma corrida y no se autoriza borrar datos preexistentes. Por ello la E2E demuestra listado, resolución/autorización, acceso MySQL y rechazo de manipulación, pero no certifica el ciclo destructivo ni auditoría/compensación del DELETE.
