# Pruebas

## Automatizadas

| Nivel | Escenario | Resultado |
|---|---|---|
| Controller | Alias/actor inválidos, propagación del actor y códigos HTTP | Aprobado |
| Servicio full-save | Plantilla parcial, rollback, auditoría confiable y preservación en update | Aprobado |
| Servicio resolve | Contratos `initial`/`existing` y rechazo de pareja parcial | Aprobado |
| Contrato JSON | `documentId`, `templateDefinitionId` y `templateVersion` en camelCase | Aprobado |
| Documentación | Inventario requerido, Mermaid y referencias estructurales al código | Aprobado |
| E2E real API/MySQL | Resolve, create, reload, update, reload; commit/rollback y limpieza | Aprobado: 1/1 |
| QA funcional real | Errores, pertenencia, plantilla, auditoría, autenticación, recarga e igualdad round-trip (SCRUM-415) | Aprobado: 8/8 en la corrida SCRUM-415 |

Comando focal ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Scrum413DocumentationContractTests|FullyQualifiedName~EditorDocumentErrorResponseFactoryTests|FullyQualifiedName~FullSaveEditorDocumentControllerTests|FullyQualifiedName~ServiceFullSaveEditorDocumentTests|FullyQualifiedName~ResolveEditorDocumentControllerTests|FullyQualifiedName~ServiceResolveEditorDocumentContractTests" --logger "console;verbosity=minimal"
```

Resultado obtenido: 26 pruebas aprobadas, 0 fallidas.

Build ejecutado:

```powershell
dotnet build DocuArchiCore.sln --no-restore --nologo -clp:ErrorsOnly
```

Resultado obtenido: 0 errores y 180 advertencias del conjunto multi-repo. Entre las visibles están `NU1510` para `Microsoft.AspNetCore.Authorization` y `NU1903` por la versión existente de `Microsoft.OpenApi`; no fueron introducidas ni corregidas en este ticket.

Pruebas Node focales:

```powershell
node --test test/scenarioRunner.test.js test/scenarioSchema.test.js
```

Resultado obtenido: 12 pruebas aprobadas, 0 fallidas. La suite Node completa no puede considerarse aprobada: siete escenarios live de otros tickets requieren variables y credenciales que no existen en este workspace.

## E2E real ejecutada

- Runner: `Tools/e2e-agent/`.
- Escenario: `Tools/e2e-agent/scenarios/scrum-413-editor-document-lifecycle.scenario.json`.
- Recorrido: resolve inicial, creación, resolve existente, actualización sin plantilla y recarga.
- Datos usados: API aislada local, autenticación real, claims `defaulalias`/`usuarioid`, una respuesta de radicado libre descubierta en MySQL y plantilla publicada resuelta por la API. Los secretos no se guardan en la evidencia.
- Recorrido aprobado: los cinco pasos respondieron HTTP 200 y conservaron `documentId=2`, `templateId=1`, `templateVersion=1` durante la corrida.
- Persistencia: create y update confirmados, un contexto activo, cero enlaces de imagen y actor de creación/actualización tomado del claim (`141`).
- Rollback: verificado ante un `imageUid` inexistente; el estado físico antes y después fue idéntico.
- Limpieza: completada con cero filas residuales de la fixture.

Comando reproducible en un ambiente autorizado:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum413-real.ps1 -Port 5013 -ConfigPath Tools/e2e-agent/config.local.json -EnvFile Tools/e2e-agent/.env
```

Salida de transacción:

```json
{"status":"committed","createCommitted":true,"updateCommitted":true,"rollbackVerified":true,"documentId":2,"contextCode":"RAD_GESTION_RESPUESTA","entityId":672,"templateId":1,"templateVersion":1,"createdBy":"141","updatedBy":"141","statusCode":"saved","activeContextRows":1,"activeImageLinks":0}
```

Matriz QA: `template-pair-round-trip` 200, `partial-template-pair` 400, `document-context-mismatch` 409, `template-change-forbidden` 409, `image-sync-rollback` 500, `untrusted-audit-fields-ignored` 200, `final-resolve-reload` 200 y `authentication-required` 401; 8/8 aprobados en la corrida SCRUM-415. Los artefactos locales se generan en `Tools/e2e-agent/reports/scrum-413-editor-document-lifecycle-live/`.
