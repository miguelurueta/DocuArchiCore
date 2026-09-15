# Pruebas y evidencia

Este es el documento canónico de validación. `05-Pruebas.md` se conserva como referencia de la primera corrida.

## Matriz

| Nivel | Cobertura | Resultado registrado |
|---|---|---|
| Build Release | Core y referencias satélite | aprobado |
| Unitarias/focales | normalización, contexto, autorización, capacidades y regresión CONSULTA | 59 aprobadas, 0 fallidas, 1 omitida preexistente |
| Contrato documental | símbolos, firmas, DTOs y diagramas | aprobado |
| DI | controller/servicio/repositories resolubles desde extensión modular | aprobado |
| E2E live lectura | login/JWT, API compilada, Services, Repository/Dapper y MySQL | aprobado |
| E2E DELETE | fixture desechable, auditoría y compensación | no ejecutado; no certificado |

## Comandos reproducibles

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj -c Release --filter "FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~ContextoDocumental"
node --test Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js
git diff --check
```

## Escenarios E2E observados

La última corrida aprobó RADICACION (1 fila), WORKFLOW (11 filas), CONSULTA fail-closed, gabinete manipulado (409), mismatch Workflow, scope no soportado (422) y ausencia de JWT (401). La evidencia sanitizada se guarda en `Tools/e2e-agent/reports/scrum-405-lista-documentos-radicado-operacional-live/summary.json`.

## Criterio de certificación

Mocks, repositories en memoria o llamadas directas al servicio no sustituyen la E2E live. El DELETE continúa pendiente hasta disponer de un documento creado por la misma corrida, autorización explícita y verificación de auditoría/compensación; no se usarán datos preexistentes como fixture destructivo.
