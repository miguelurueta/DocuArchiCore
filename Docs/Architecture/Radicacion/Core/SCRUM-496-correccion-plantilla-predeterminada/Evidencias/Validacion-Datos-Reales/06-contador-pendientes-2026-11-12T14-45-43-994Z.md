# REAL-06 — Contador de pendientes con datos existentes

Resultado: **passed**.

GET /api/radicacion/pendientes/contador. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso local propio.

Usuario Gestión: 141; radicador relacionado: 27; plantilla67; estado contado1.

Total esperado por SQL: **131**.

| Solicitud | HTTP | Total | Duración |
|---|---|---|---|
| unauthenticated | 401 | No aplica | 10ms |
| real_authenticated_owner | 200 | 131 | 64ms |
| repeat_read_only | 200 | 131 | 11ms |

## Respuesta de negocio

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "TotalPendientes": 131
  },
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "ok",
    "RequestId": "scrum496-real-06-real_authenticated_owner-eb1b6ffb341a",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

## Filas existentes excluidas

```json
{
  "otherOwnerPending": 4,
  "ownPendingOtherTemplate": 3,
  "ownOtherStatuses": 150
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
- PASS: EXISTING_DATABASE_NOT_SYNTHETIC
- PASS: REAL_DEFAULT_STILL_UNIQUE_67
- PASS: INDEPENDENT_ROW_FILTER_MATCHES_SQL_COUNT
- PASS: DATABASE_COUNT_IS_NONNEGATIVE_INTEGER
- PASS: AUTHORIZATION_REQUIRED_HTTP401
- PASS: real_authenticated_owner_REQUEST_CORRELATED
- PASS: real_authenticated_owner_HTTP200_SUCCESS
- PASS: real_authenticated_owner_EXISTING_COUNTER_DTO_CONTRACT
- PASS: real_authenticated_owner_TOTAL_MATCHES_INDEPENDENT_DATABASE_COUNT
- PASS: real_authenticated_owner_NONNEGATIVE_COUNT
- PASS: real_authenticated_owner_MESSAGE_MATCHES_OBSERVED_COUNT
- PASS: real_authenticated_owner_META_AND_EMPTY_ERRORS
- PASS: repeat_read_only_REQUEST_CORRELATED
- PASS: repeat_read_only_HTTP200_SUCCESS
- PASS: repeat_read_only_EXISTING_COUNTER_DTO_CONTRACT
- PASS: repeat_read_only_TOTAL_MATCHES_INDEPENDENT_DATABASE_COUNT
- PASS: repeat_read_only_NONNEGATIVE_COUNT
- PASS: repeat_read_only_MESSAGE_MATCHES_OBSERVED_COUNT
- PASS: repeat_read_only_META_AND_EMPTY_ERRORS
- PASS: REPEATED_READ_SAME_COMPLETE_DTO
- PASS: TEMPLATE_AND_ACTOR_CONFIGURATION_UNCHANGED
- PASS: ALL_STATE_METADATA_UNCHANGED
- PASS: PENDING_COUNT_AND_REFERENCE_STATE_UNCHANGED
- PASS: SEQUENCES_UNCHANGED
- PASS: DOCUMENT_COUNT_UNCHANGED

Fallo de ejecución: No.

Se contrastan todos los metadatos de estado, configuración, actor, consecutivos, conteos y estado del radicado2600466700157 antes/después. No hay SQL de escritura ni fixtures del arnés. La correlación de rechazos401 globales y la interacción React no se certifican.

[Detalle JSON](06-contador-pendientes-2026-11-12T14-45-43-994Z.json).
