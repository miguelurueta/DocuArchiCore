# Pruebas

## Ejecutadas

### Build

```powershell
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado:

- Compilacion correcta.
- Errores: 0.
- Advertencias: 8 preexistentes del repo coordinador.

### Unitarias/focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RespuestaHistoricalDocumentProcessingAdapterTests|FullyQualifiedName~RespuestaHistoricalDocumentFragmentQualityGuardTests|FullyQualifiedName~RespuestaHistoricalDocumentProcessingPersistenceServiceTests|FullyQualifiedName~RespuestaHistoricalContextDependencyInjectionTests"
```

Resultado:

- Correctas.
- Total: 19.
- Fallidas: 0.
- Omitidas: 0.

### E2E real

```powershell
$env:RUN_SCRUM324_LIVE_E2E='1'; npm.cmd --prefix Tools/e2e-agent test -- --test-name-pattern "SCRUM-324"
```

Resultado:

- Correctas.
- Total suite ejecutada: 44.
- Fallidas: 0.
- SCRUM-324 live: 2/2 OK.
- Fixture: `id_respuesta_radicado=615`.
- Evidencia validada por SQL desde E2E:
  - existe `ra_docproc_job` por `operation_id`.
  - `ra_context_history_document_index.metadata_json` contiene `docproc_job_id`.
  - no existen fragmentos para documentos con `extraction_status <> 'ready'`.
  - fragmentos tienen `stable_source_hash` y `fragment_hash`.
  - no hay `fragment_hash` duplicado para la respuesta probada.

## Cobertura

- Mapper de estados `warning/low_quality`.
- Quality guard.
- Persistencia ready con fragmento y hashes.
- No persistencia de fragmentos para `low_quality`.
- DI modular de Contexto Historico.

## Pendiente

- Repository integration test con Testcontainers no se agrego porque el patron existente del repository se valida con unit/focal y E2E real contra DB.
