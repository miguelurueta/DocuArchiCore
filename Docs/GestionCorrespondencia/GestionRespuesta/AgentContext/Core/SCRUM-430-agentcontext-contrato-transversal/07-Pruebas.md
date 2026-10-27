# Pruebas y evidencia ejecutada

El runner reproducible es [run-scrum430-real.ps1](../../../../../../Tools/e2e-agent/run-scrum430-real.ps1). Requiere SCRUM430_TEST_ADMIN_CONNECTION por entorno, acceso local MySQL y dependencias restauradas; nunca imprime credenciales. El fixture rechaza servidores remotos, crea dos bases `scrum430_test_<guid>` y elimina únicamente sus bases propias al terminar.

## Fronteras reales

Kestrel en Production, controlador y serializador de la API real, JwtBearer validando firma/emisor/audiencia/vigencia, servicios reales, DapperCrudEngine real y MySQL 5.1.37-community. Se configura la composición modular productiva. Los JWT se firman para identidades sintéticas del fixture: no se prueba el endpoint de login ni el despliegue completo de Program.cs.

El escenario Node `Tools/e2e-agent/test/scrum430AgentContext.live.e2e.test.js` se ejecuta como proceso separado contra Kestrel usando el httpClient existente. Comprueba 200, contrato anterior, AgentContext, cita original, UUID distinto aun con igual requestId, 401 sin token y 400 al denegar lectura documental. No usa un servidor simulado ni transportes interceptados. La denegación documental conserva el 400 histórico; este controlador no introduce políticas de rol que produzcan 403.

| Cobertura | Prueba ejecutada |
|---|---|
| Contrato previo, casing y códigos | AgentContextHistoricalCompatibilityTests |
| Citas, mismo requestId, ámbitos/alias, Node y reversión del flag | AgentContextHistoricalHttpTests.Production_RealHttp_ImmutableCalls_ExactSource_StableAliases_AndNodeConsumer |
| Permiso revocado, grupo, permisos ambiguos, reindexado, borrado, expiración, digest/truncado | AgentContextHistoricalHttpTests.RealDatabase_Revocation_Reindex_Delete_Expiry_AndTampering_DenyOldReferences |
| Formato legacy, omisiones, vacío y estados | AgentContextHistoricalHttpTests.LegacyMissingProvenance_OmittedFragments_AndEmpty_AreConservative; RealPreparedStates_ReadyPartialStale_AndMalformedFragments_RemainConservative |
| DDL colisiona; down protege filas y referencias externas; tablas ajenas permanecen | AgentContextHistoricalHttpTests.RealMigration_PreservesOtherData_AndRollbackBlocksPopulatedEvidence |
| MySQL 1054 como resultado fallido del engine y 1146 al persistir | AgentContextHistoricalErrorHttpTests.RealDatabaseFailedResult_AndEvidenceWriteFailure_ExposeControlledCauseInProduction |
| Causa desconocida, datos sensibles largos y causa secundaria | AgentContextHistoricalErrorHttpTests.FaultInjection_UnknownAndSecondaryCauses_AreSanitizedBeforeAnyLengthLimit |
| Serialización común e identidad | AgentContextContractTests |
| Regresión histórica y DI | RespuestaHistoricalContextServiceTests, RespuestaHistoricalContextReadRepositoryTests, RespuestaHistoricalContextDependencyInjectionTests |

La prueba marcada FaultInjection reemplaza solo el repositorio de lectura para reproducir una causa desconocida y un fallo secundario de rollback de manera determinista; conserva HTTP real. Se reporta como prueba de contrato con inyección de fallos, separada del E2E real. Las regresiones previas usan mocks; tampoco se presentan como E2E.

Resultados sanitizados, comandos, hashes y clasificación de fronteras: Evidencias/runtime-validation.json. La reconstrucción inicial validateOnly y el inventario del refinamiento no se usan como evidencia E2E.

Reconstrucción final de los siete commits inmutables: manifiesto, restore y build PASS, cero errores. [Reporte](Evidencias/reconstruction-final.json); [snapshot](Evidencias/build-manifest.json). La validación HTTP no se atribuye al build. Las dos pruebas estáticas Node originales de SCRUM-294 también pasaron; permanecen separadas del E2E live.
