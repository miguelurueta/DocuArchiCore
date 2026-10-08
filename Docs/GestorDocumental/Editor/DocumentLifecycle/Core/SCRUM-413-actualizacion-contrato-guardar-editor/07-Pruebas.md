# Pruebas

## Automatizadas

| Nivel | Escenario | Resultado |
|---|---|---|
| Controller | Alias/actor inválidos, propagación del actor y códigos HTTP | Aprobado |
| Servicio full-save | Plantilla parcial, rollback, auditoría confiable y preservación en update | Aprobado |
| Servicio resolve | Contratos `initial`/`existing` y rechazo de pareja parcial | Aprobado |
| Contrato JSON | `documentId`, `templateDefinitionId` y `templateVersion` en camelCase | Aprobado |
| Documentación | Inventario requerido, Mermaid y referencias estructurales al código | Aprobado |
| E2E declarado | Cinco pasos y sustitución tipada de valores numéricos | Dry-run aprobado; ejecución live bloqueada por ambiente |

Comando focal ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Scrum413DocumentationContractTests|FullyQualifiedName~EditorDocumentErrorResponseFactoryTests|FullyQualifiedName~FullSaveEditorDocumentControllerTests|FullyQualifiedName~ServiceFullSaveEditorDocumentTests|FullyQualifiedName~ResolveEditorDocumentControllerTests|FullyQualifiedName~ServiceResolveEditorDocumentContractTests" --logger "console;verbosity=minimal"
```

Resultado obtenido: 25 pruebas aprobadas, 0 fallidas.

Build ejecutado:

```powershell
dotnet build DocuArchiCore.sln --no-restore --nologo -clp:ErrorsOnly
```

Resultado obtenido: 0 errores y 180 advertencias del conjunto multi-repo. Entre las visibles están `NU1510` para `Microsoft.AspNetCore.Authorization` y `NU1903` por la versión existente de `Microsoft.OpenApi`; no fueron introducidas ni corregidas en este ticket.

Pruebas Node focales:

```powershell
node --test test/scenarioRunner.test.js test/scenarioSchema.test.js
```

Resultado obtenido: 11 pruebas aprobadas, 0 fallidas. La suite Node completa no puede considerarse aprobada: siete escenarios live de otros tickets requieren variables y credenciales que no existen en este workspace.

## E2E real

- Runner: `Tools/e2e-agent/`.
- Escenario: `Tools/e2e-agent/scenarios/scrum-413-editor-document-lifecycle.scenario.json`.
- Recorrido: resolve inicial, creación, resolve existente, actualización sin plantilla y recarga.
- Datos requeridos: URL del backend, token con `defaulalias` y `usuarioid`, `idTareaWf`, `contextCode` y `entityId` exclusivos de prueba.
- Resultado esperado: la identidad de plantilla resuelta se conserva durante creación y actualización, y el actor proviene del JWT.
- Resultado obtenido: definición y dry-run válidos; no se ejecutaron peticiones HTTP ni escrituras reales.
- Bloqueo verificable: no existe `Tools/e2e-agent/config.local.json`, el perfil `editorDocumentLifecycle` ni sus defaults en el workspace aislado.
- Cobertura alternativa: pruebas de controller, servicio, contrato JSON, transacción simulada y esquema del escenario.

Comando pendiente para un ambiente autorizado:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:run -- --scenario scrum-413-editor-document-lifecycle --config config.local.json --allow-mutations
```

Esta limitación impide afirmar que la E2E contra API y MySQL pasó; no invalida los resultados unitarios, contractuales ni de build indicados arriba.
