# Pruebas

| Prueba | Resultado |
|---|---|
| Servicios y controllers focales | 35 aprobadas, 0 fallidas, 0 omitidas |
| E2E real `resolve initial -> full-save create -> resolve existing -> update` | 1 aprobada |
| QA E2E | 8 aprobados, incluida igualdad round-trip |
| API aislada para E2E | build 0 errores |
| Limpieza fixture | comprobada por el runner |

Comandos:

```powershell
dotnet build DocuArchiCore.sln --no-restore --nologo -clp:ErrorsOnly
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ServiceResolveEditorDocumentContractTests|FullyQualifiedName~ServiceInitialContentEditorTests|FullyQualifiedName~ServiceFullSaveEditorDocumentTests|FullyQualifiedName~ResolveEditorDocumentControllerTests|FullyQualifiedName~FullSaveEditorDocumentControllerTests"
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-413-editor-document-lifecycle
powershell -File Tools/e2e-agent/run-scrum413-real.ps1
```

El E2E reutiliza deliberadamente el escenario de SCRUM-413 porque SCRUM-415 corrige ese mismo ciclo, y ahora verifica igualdad de la pareja entre initial, create y existing.

Resultado real del 9 de octubre de 2026: documento temporal `4`, entidad `672`, `templateId=1`, `templateVersion=1`, actor `141`; transacción de create/update confirmada, rollback alterno comprobado y fixture eliminada. La salida QA fue 8/8.

## Evidencia

- Build solución: 0 errores, 5 advertencias.
- Suite focal final incluyendo contrato documental: 41 aprobadas, 0 fallidas, 0 omitidas.
- E2E: `Tools/e2e-agent/reports/scrum-413-editor-document-lifecycle-live/summary.json`.

La prueba documental valida existencia, sintaxis soportada y correspondencia estructural de tipos/firmas; por sí sola no demuestra fidelidad total del comportamiento ni cobertura completa de todos los casos de uso.
