# Pruebas

## Comando ejecutado
```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ServiceFirmaTemporalUsuarioWorkflowTests|FullyQualifiedName~FirmaTemporalUsuarioWorkflowControllerTests|FullyQualifiedName~StorageUploadCleanupServiceTests"
```

## Resultado
- Total: 11
- Exitosas: 11
- Fallidas: 0
- Omitidas: 0

## Advertencias observadas
- `NU1900`: no se pudo consultar vulnerabilidades en `api.nuget.org` por restricción de red.
- Warnings existentes de nulabilidad y CA1416 en proyectos dependientes.

## Build ejecutado
```powershell
dotnet build DocuArchiCore.sln
```

Resultado:
- Compilación correcta.
- 0 errores.
- 9 advertencias existentes en `DocuArchiCore`/dependencias.

## Casos cubiertos
- Generación de firma temporal.
- Resolución de token.
- Eviction elimina archivo físico.
- Eviction no elimina archivo externo.
- Usuario distinto no resuelve token.
- Descarga válida retorna bytes y no elimina temporal.
- Token inválido retorna `404`.
- Claim inválido retorna `400`.
- Cleanup elimina firma vencida.
- Cleanup conserva firma reciente, archivo no relacionado y `replacement-versions`.

## E2E
Se creó y ejecutó una prueba E2E del agente en:

```text
Tools/e2e-agent/test/scrum286FirmaTemporalWorkflow.e2e.test.js
```

Fixture trazable:

```text
Tools/e2e-agent/fixtures/scrum-286-firma-temporal-workflow.inputs.json
```

Comando focal:

```powershell
npm.cmd --prefix Tools/e2e-agent run test -- test/scrum286FirmaTemporalWorkflow.e2e.test.js
```

Resultado:
- Total: 1
- Exitosas: 1
- Fallidas: 0

Comando suite completa:

```powershell
npm.cmd --prefix Tools/e2e-agent test
```

Resultado:
- Total: 80
- Exitosas: 80
- Fallidas: 0

Escenario validado:
- Levanta servidor HTTP local con los endpoints `firma-temporal` y `firma-temporal/download/{token}`.
- Genera archivo físico bajo `signatures/firma_workflow_*.png`.
- Ejecuta flow del agente: metadata -> primera descarga -> segunda descarga.
- Verifica que la URL temporal es reutilizable durante TTL.
- Verifica que la descarga no elimina el archivo.
- Simula eviction segura y valida eliminación física.
- Simula cleanup vencido y valida que borra solo `firma_workflow_*.png` antiguo, conservando firma reciente y archivo no relacionado.
