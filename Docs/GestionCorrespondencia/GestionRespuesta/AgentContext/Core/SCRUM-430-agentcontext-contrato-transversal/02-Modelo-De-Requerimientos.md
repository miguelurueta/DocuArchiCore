# Requisitos y trazabilidad

| Requisito / decisión | Resultado exigido | Evidencia futura principal |
|---|---|---|
| RQ-01 / D-01 | JSON/HTTP anterior estable y extensión aditiva | HTTP Production y snapshots baseline |
| RQ-02 / D-02 | Envelope y SourceRef común, arrays y versión | Contratos serializados |
| RQ-03 / D-03 | Estado/cobertura conservadores | Matriz empty/partial/stale/failed/ready |
| RQ-04 / D-04 | Identidad compartida y procedencia no inventada | Vectores cross-provider/base y casos legacy |
| RQ-05 / D-05 | Referencias persistidas y versión exacta | DB real y reindexación/borrado/expiración |
| RQ-06 / D-06 | Ámbito y autorización vigente | Acceso denegado, revocación y conteos |
| RQ-07 / D-07 | ERR-01 a ERR-08 compatibles | HTTP Production y logs sanitizados |
| RQ-08 / D-08 | Entrega incremental y rollback | E2E real/DI/configuración y revisión por commit |

Los escenarios normativos están en specs/jira-scrum-430/spec.md del cambio activo. Matriz código/prueba/resultado: pendiente de implementación; no completar con rutas imaginadas ni con el PASS del refinamiento.

## Trazabilidad ejecutada RQ a código y prueba

Las rutas de código son relativas al coordinador; los hashes y comandos ejecutados constan en [runtime-validation.json](Evidencias/runtime-validation.json). Los commits están en [Traspaso-Repos.md](Traspaso-Repos.md).

| RQ | Implementación | Verificación ejecutada |
|---|---|---|
| RQ-01 | DTO histórico opcional y controller existente | AgentContextHistoricalCompatibilityTests; Node SCRUM-294 con login real y flag apagado |
| RQ-02 | DTOs/.../AgentContext/Comun/AgentContextEnvelope.cs | AgentContextContractTests; Production_RealHttp_ImmutableCalls_ExactSource_StableAliases_AndNodeConsumer |
| RQ-03 | Services/.../Comun/AgentContextHistoricalAdapter.cs | RealPreparedStates_ReadyPartialStale_AndMalformedFragments_RemainConservative; LegacyMissingProvenance_OmittedFragments_AndEmpty_AreConservative |
| RQ-04 | Models/.../Comun/AgentContextEvidence.cs; Repository histórico y adapter | Identidad canónica de SCRUM-450; ID/versiones originales y ausencia de procedencia verificadas por HTTP/DB |
| RQ-05 | AgentContextEvidenceRepository y resolver interno | UUID inmutable; RealDatabase_Revocation_Reindex_Delete_Expiry_AndTampering_DenyOldReferences |
| RQ-06 | CanReadAsync y autorización de alias/IdUsuarioDa | Ámbitos distintos, alias equivalente, grupos, revocación, borrado y permisos duplicados contra DB real |
| RQ-07 | Repository diagnóstico; ErrorResponseFactory; controller/service logging | AgentContextHistoricalErrorHttpTests (causa conocida, resultado fallido, causa desconocida y secundaria, sanitización/correlación Production) |
| RQ-08 | DI modular, opciones y SQL aditivo | RealMigration_PreservesOtherData_AndRollbackBlocksPopulatedEvidence; reversión del flag y regresiones de composición |
