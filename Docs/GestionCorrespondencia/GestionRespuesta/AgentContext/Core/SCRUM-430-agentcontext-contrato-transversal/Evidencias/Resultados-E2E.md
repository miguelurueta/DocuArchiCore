# Resultados ejecutados SCRUM-430

Suite: **20/20 PASS**, fallos: **0**, sin ejecutar: **0**.

Fuente: `.tmp/scrum430-results/scrum430-final.trx`; log `.tmp/scrum430-final.log`. Duración global reportada por dotnet: 33 segundos.

## E2E real

**PASS** — `Production_RealHttp_ImmutableCalls_ExactSource_StableAliases_AndNodeConsumer`. La prueba inicia Kestrel Production con controlador/serializador/composición modular reales, valida JWT y consulta servicios, DapperCrudEngine y MySQL **5.1.37-community** reales. Lanza Node como proceso separado con el httpClient existente. Verifica salida de Node con un escenario aprobado y código de salida cero.

| Comprobación del consumidor Node | Resultado |
|---|---|
| HTTP 200 y success=true | PASS |
| message=OK y propiedades previas Fuentes/DatosFaltantes | PASS |
| schemaVersion=agent-context-v1 y requestId correlacionado | PASS |
| FragmentId y sourceVersion persistidos por fixture | PASS |
| contextRequestId diferente aun con igual requestId | PASS |
| HTTP 401 sin token | PASS |
| HTTP 400 sin permiso documental y sources vacío | PASS |

Los datos y JWT son sintéticos; solo se crean/eliminan bases propiedad del fixture. No se acredita el endpoint de login, un productor OCR real, otros proveedores ni un despliegue completo de Program.cs. Las pruebas de contrato con inyección de fallos y las regresiones con mocks se distinguen del E2E.

## Suite completa

| Prueba | Resultado | Duración |
|---|---|---|
| AgentContextContractTests.Envelope_HasSameExplicitNames_ForLegacyAndWebSerializers(naming: CamelCase) | Passed | 00:00:00.0018318 |
| AgentContextContractTests.Envelope_HasSameExplicitNames_ForLegacyAndWebSerializers(naming: null) | Passed | 00:00:00.0354651 |
| AgentContextContractTests.Identity_UsesScopeCabinetDocument_AndIsIndependentOfProviderOrActor | Passed | 00:00:00.0090750 |
| AgentContextHistoricalCompatibilityTests.Baseline_RealJwtHttpServiceRepositoryDatabase_PreservesLegacyContract | Passed | 00:00:01.2016906 |
| AgentContextHistoricalErrorHttpTests.FaultInjection_UnknownAndSecondaryCauses_AreSanitizedBeforeAnyLengthLimit | Passed | 00:00:01.1430636 |
| AgentContextHistoricalErrorHttpTests.RealDatabaseFailedResult_AndEvidenceWriteFailure_ExposeControlledCauseInProduction | Passed | 00:00:00.4992431 |
| AgentContextHistoricalHttpTests.LegacyMissingProvenance_OmittedFragments_AndEmpty_AreConservative | Passed | 00:00:00.4469037 |
| AgentContextHistoricalHttpTests.Production_RealHttp_ImmutableCalls_ExactSource_StableAliases_AndNodeConsumer | Passed | 00:00:01.9597248 |
| AgentContextHistoricalHttpTests.RealDatabase_Revocation_Reindex_Delete_Expiry_AndTampering_DenyOldReferences | Passed | 00:00:00.8382520 |
| AgentContextHistoricalHttpTests.RealMigration_PreservesOtherData_AndRollbackBlocksPopulatedEvidence | Passed | 00:00:29.3827820 |
| AgentContextHistoricalHttpTests.RealPreparedStates_ReadyPartialStale_AndMalformedFragments_RemainConservative | Passed | 00:00:00.5838550 |
| RespuestaHistoricalContextDependencyInjectionTests.AddRespuestaHistoricalContext_RegistraServiceYRepository | Passed | 00:00:00.0153882 |
| RespuestaHistoricalContextReadRepositoryTests.SearchDocumentsAsync_UsaMultiValueFiltersParaIdsRespuesta | Passed | 00:00:00.0892040 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoIncluyeFlagsFalse_OmiteResumenYFragmentos | Passed | 00:00:00.0957847 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoNoTieneFiltros_RetornaErrorValidacion | Passed | 00:00:00.0033334 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoReadModelNoTieneResultados_RetornaEmptySuccess | Passed | 00:00:00.0015522 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoReadModelVieneFailed_PublicaPartial | Passed | 00:00:00.0013542 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoRequestEsNulo_RetornaErrorValidacion | Passed | 00:00:00.0007200 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoSoloTramiteDocumento_AplicaLimitesYAdvertencia | Passed | 00:00:00.0043149 |
| RespuestaHistoricalContextServiceTests.GetContextAsync_CuandoUsuarioEsInvalido_RetornaErrorValidacion | Passed | 00:00:00.0020526 |

## Comando ejecutado

```powershell
powershell -NoProfile -File .tmp/scrum430-run-tests.ps1 -Filter 'FullyQualifiedName~AgentContextHistorical|FullyQualifiedName~AgentContextContractTests|FullyQualifiedName~RespuestaHistoricalContextServiceTests|FullyQualifiedName~RespuestaHistoricalContextReadRepositoryTests|FullyQualifiedName~RespuestaHistoricalContextDependencyInjectionTests' -Label scrum430-final
```

El helper suministra la conexión local por entorno sin imprimirla. Runner reproducible versionable: `Tools/e2e-agent/run-scrum430-real.ps1`; requiere SCRUM430_TEST_ADMIN_CONNECTION configurada y dependencias restauradas.

## Prueba E2E existente reutilizada: login real y API completa

**PASS: 1 prueba, 0 fallos, 0 omitidas, 2,6 segundos.**

Se ejecutó `scrum294ContextHistoryToolCalling.live.e2e.test.js` sin modificar sus aserciones. Arranque real de DocuArchi.Api/Program.cs en Production, login real mediante auth.js con configuración privada del proyecto y consulta del endpoint contra la base configurada. Verifica HTTP 200, success, colecciones, cobertura de fuentes, requestId y ausencia de datos sensibles en el payload. Sin JWT fabricado ni reemplazos del servicio/repositorio.

Flag de SCRUM-430 apagado: esta corrida demuestra compatibilidad del histórico. La extensión habilitada está cubierta por el fixture HTTP/MySQL aislado descrito arriba. No se ejecutaron indexación, extracción ni DDL sobre la base del proyecto. Se conservaron las evidencias originales de SCRUM-294 y se registró una copia de resultados sin contenido documental aquí: [existing-scrum294-live.json](existing-scrum294-live.json).
