# REAL-09 — Verificación del registro existente y mapeo histórico

Resultado: **passed**.

Radicado **2600466700158**, documento1050, estado328 y tarea1140. Solo lectura: no se repite el alta.

## Correspondencia física y funcional

| Columna física | Papel real |
|---|---|
| Destinatario_Externo_id_Dest_Ext | Destinatario interno |
| Remit_Dest_Interno_id_Remit_Dest_Int | Remitente externo |

Mapeo explícito e intacto respecto al commit base; se contrastó con RegistroPlantillaBuilder y una prueba existente. El arnés inicial interpretó mal esas columnas. La referencia2600466700157 tiene remitente7 y destinatario136 existentes; se retira el supuesto dato faltante.

## Activo consultado por API real

```json
{
  "httpStatus": 200,
  "durationMs": 104,
  "requestId": "scrum496-real-09-verify-active-9f61ea0e8bb2",
  "responseSha256": "a6ea29850a1249341c91b841700851b7e9fe6927ca7595bd8a5dd0ad7f20de10",
  "data": {
    "TieneActivoEstado0": true,
    "IdEstadoRadicado": 328,
    "IdRadicado": 1050,
    "ConsecutivoRadicado": "2600466700158",
    "IdTareaWorkflow": 1140,
    "IdRutaWorkflow": 9,
    "EstadoActual": 0,
    "PlantillaId": 67,
    "TipoPlantillaId": 1,
    "RequiereGestionDocumental": true,
    "TieneTramiteDocumentalActivoEstado0": true,
    "DestinoPostRegistro": "documentos",
    "ContextoDocumental": {
      "IdGabinete": 0,
      "IdTipoTramite": 1,
      "TipoPlantillaTramite": "RADICACION ENTRANTE",
      "IdRutaWorkflow": 9,
      "IdRutaWorkflowConfigurada": 9
    }
  }
}
```

## Comprobaciones

- PASS: REAL_CREDENTIALS_CONFIGURED
- PASS: EXPECTED_AUTH_COMPANY_AND_MODULE
- PASS: EXISTING_DA_CONNECTION_CONFIGURED
- PASS: LOCAL_DATABASE_REQUIRED
- PASS: REAL_JWT_CONFIGURATION_AVAILABLE
- PASS: TESTED_IMPLEMENTATION_DocuArchi.Api
- PASS: RUNTIME_ASSEMBLY_MATCH_DocuArchi.Api
- PASS: TESTED_IMPLEMENTATION_MiApp.Models
- PASS: RUNTIME_ASSEMBLY_MATCH_MiApp.Models
- PASS: TESTED_IMPLEMENTATION_MiApp.Repository
- PASS: RUNTIME_ASSEMBLY_MATCH_MiApp.Repository
- PASS: TESTED_IMPLEMENTATION_MiApp.Services
- PASS: RUNTIME_ASSEMBLY_MATCH_MiApp.Services
- PASS: LOGIN_RESOLVED_REAL_ALIAS
- PASS: LOCAL_DATABASE_REQUIRED
- PASS: REAL_AUTHENTICATED_USER_ID_AVAILABLE
- PASS: AUTHENTICATED_USER_RELATION_EXISTS_ONCE
- PASS: REAL_RADICADOR_ID_POSITIVE
- PASS: ONE_INITIAL_REGISTRATION_HTTP200_WITH_CREATED_IDENTITIES
- PASS: INITIAL_HARNESS_SOURCE_PRESERVED
- PASS: JOURNAL_PREVENTS_ANOTHER_POST
- PASS: REAL_WORKFLOW_ALIAS_AVAILABLE
- PASS: LOCAL_DATABASE_REQUIRED
- PASS: NEW_DOCUMENT_SENDER_AND_RECIPIENT_VALID_UNDER_LEGACY_MAPPING
- PASS: NEW_DOCUMENT_IDENTITY_AND_NAME_MATCH_REAL_SENDER
- PASS: HISTORICAL_REFERENCE_HAS_VALID_SENDER_AND_RECIPIENT
- PASS: NEW_DOCUMENT_OWNER_TEMPLATE_AND_DATE_MATCH_REQUEST
- PASS: NEW_DYNAMIC_VALUES_MATCH_SELECTED_REAL_INPUT
- PASS: NEW_STATE_MATCHES_DOCUMENT_OWNER_AND_ACTIVE_ZERO
- PASS: GENERAL_RECORD_MATCHES_SAME_DOCUMENT_TEMPLATE_AND_NUMBER
- PASS: RESPONSE_LINK_MATCHES_SENDER_RECIPIENT_TASK_AND_ROUTE
- PASS: COUNTERS_AND_COUNTS_CONFIRM_ONE_ORIGINAL_REGISTRATION
- PASS: WORKFLOW_TASK_ROUTE_EXISTS_ONCE
- PASS: WORKFLOW_ACTOR_AND_ACTIVITY_MATCH_CANONICAL_RELATION
- PASS: PHYSICAL_MAPPING_PREEXISTS_SCRUM496
- PASS: SOURCE_EXPLICITLY_PRESERVES_LEGACY_MAPPING
- PASS: ACTIVE_HTTP200_AND_REQUEST_CORRELATED
- PASS: ACTIVE_IDENTITY_IS_CREATED_DOCUMENT
- PASS: ACTIVE_DOCUMENTAL_CONTEXT_AND_EFFECTIVE_ROUTE
- PASS: ALL_VERIFIED_RECORDS_UNCHANGED_DURING_READ_ONLY_CONTINUATION

Fallo: No.

Se conservan el primer reporte y arnés con su fallo para trazabilidad. No se cambió producción ni se repararon datos históricos. Documento/tarea de prueba quedan para REAL-10/11.

[Detalle JSON](09-verificacion-registro-2026-11-12T16-00-24-393Z.json).
