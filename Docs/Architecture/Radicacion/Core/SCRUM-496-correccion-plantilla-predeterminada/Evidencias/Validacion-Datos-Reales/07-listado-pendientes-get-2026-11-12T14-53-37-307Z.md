# REAL-07 — Listado GET con datos existentes

Resultado: **passed**.

GET /api/tramite/tramites/apListaRadicadosPendientes. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso local propio.

Usuario Gestión: 141; radicador relacionado: 27; plantilla67; estado1.

Total esperado: **131**; filas API: **131**.

| Solicitud | HTTP | Duración |
|---|---|---|
| unauthenticated | 401 | 11ms |
| complete_get | 200 | 114ms |
| counter_consistency | 200 | 28ms |
| repeat_get | 200 | 18ms |

## Metadatos de tabla

```json
{
  "Pagination": {
    "Page": 1,
    "PageSize": 131,
    "Total": 131
  },
  "Sorting": {
    "SortField": "id_estado_radicado",
    "SortDir": "desc"
  },
  "Columns": [
    {
      "Key": "id_estado_radicado",
      "ColumnName": "id_estado_radicado",
      "DataIndex": "id_estado_radicado",
      "Field": "id_estado_radicado",
      "Visible": false,
      "RenderType": "hidden",
      "IsActionColumn": false
    },
    {
      "Key": "id_tarea_workflow",
      "ColumnName": "id_tarea_workflow",
      "DataIndex": "id_tarea_workflow",
      "Field": "id_tarea_workflow",
      "Visible": false,
      "RenderType": "hidden",
      "IsActionColumn": false
    },
    {
      "Key": "consecutivo_radicado",
      "ColumnName": "consecutivo_radicado",
      "DataIndex": "consecutivo_radicado",
      "Field": "consecutivo_radicado",
      "Visible": true,
      "RenderType": "grid_text",
      "IsActionColumn": false
    },
    {
      "Key": "remitente",
      "ColumnName": "remitente",
      "DataIndex": "remitente",
      "Field": "remitente",
      "Visible": true,
      "RenderType": "grid_text",
      "IsActionColumn": false
    },
    {
      "Key": "tramite",
      "ColumnName": "tramite",
      "DataIndex": "tramite",
      "Field": "tramite",
      "Visible": true,
      "RenderType": "grid_text",
      "IsActionColumn": false
    },
    {
      "Key": "fecha_registro",
      "ColumnName": "fecha_registro",
      "DataIndex": "fecha_registro",
      "Field": "fecha_registro",
      "Visible": true,
      "RenderType": "grid_date",
      "IsActionColumn": false
    },
    {
      "Key": "actions",
      "ColumnName": "actions",
      "DataIndex": "actions",
      "Field": "actions",
      "Visible": true,
      "RenderType": "custom",
      "IsActionColumn": true
    }
  ]
}
```

## Filas verificadas (sin textos personales)

| Estado | Radicado | Fecha | Tarea Workflow |
|---|---|---|---|
| 321 | 2600496700150 | 2026-11-08 | 1134 |
| 319 | 2600466700148 | 2026-11-08 | 1132 |
| 318 | 2600466700147 | 2026-11-08 | 1131 |
| 317 | 2600466700146 | 2026-11-08 | 1130 |
| 315 | 2600496700144 | 2026-11-07 | 1128 |
| 314 | 2600466700143 | 2026-11-07 | 1127 |
| 313 | 2600456700141 | 2026-11-07 | 0 |
| 312 | 2600456700140 | 2026-11-07 | 1125 |
| 310 | 2600456700138 | 2026-11-05 | 1123 |
| 309 | 2600456700137 | 2026-11-05 | 1122 |
| 308 | 2600456700136 | 2026-11-05 | 1121 |
| 307 | 2600456700135 | 2026-11-05 | 1120 |
| 302 | 2600466700130 | 2026-11-05 | 1116 |
| 290 | 2600496700117 | 2026-11-03 | 1104 |
| 289 | 2600576700116 | 2026-11-03 | 1103 |
| 287 | 2600456700113 | 2026-11-03 | 0 |
| 285 | 2600456700111 | 2026-11-03 | 0 |
| 284 | 2600456700110 | 2026-11-03 | 0 |
| 282 | 2600466700108 | 2026-11-03 | 1099 |
| 280 | 2600466700106 | 2026-11-02 | 1097 |
| 279 | 2600496700105 | 2026-11-02 | 1096 |
| 278 | 2600496700104 | 2026-11-02 | 1095 |
| 277 | 2600456700103 | 2026-11-02 | 1094 |
| 276 | 2600456700102 | 2026-11-02 | 1093 |
| 275 | 2600456700101 | 2026-11-02 | 1092 |
| 274 | 2600456700100 | 2026-11-01 | 1091 |
| 273 | 2600456700099 | 2026-11-01 | 1090 |
| 272 | 2600456700098 | 2026-11-01 | 1088 |
| 271 | 2600496700096 | 2026-10-29 | 0 |
| 270 | 2600496700095 | 2026-10-29 | 0 |
| 269 | 2600496700094 | 2026-10-29 | 0 |
| 268 | 2600496700093 | 2026-10-29 | 0 |
| 267 | 2600576700092 | 2026-10-29 | 0 |
| 266 | 2600576700091 | 2026-10-29 | 0 |
| 265 | 2600576700090 | 2026-10-29 | 0 |
| 264 | 2600576700089 | 2026-10-29 | 0 |
| 263 | 2600576700088 | 2026-10-29 | 0 |
| 262 | 2600576700087 | 2026-10-29 | 0 |
| 261 | 2600576700086 | 2026-10-29 | 0 |
| 260 | 2600576700085 | 2026-10-29 | 0 |
| 259 | 2600576700084 | 2026-10-29 | 0 |
| 258 | 2600576700083 | 2026-10-29 | 0 |
| 257 | 2600576700082 | 2026-10-29 | 0 |
| 256 | 2600576700081 | 2026-10-29 | 1089 |
| 255 | 2600466700080 | 2026-10-29 | 1071 |
| 254 | 2600466700079 | 2026-10-21 | 1070 |
| 225 | 2600506700066 | 2026-09-30 | 978 |
| 224 | 2600466700065 | 2026-09-15 | 969 |
| 223 | 2600466700064 | 2026-08-11 | 968 |
| 221 | 2600466700062 | 2026-07-16 | 966 |
| 220 | 2600466700061 | 2026-07-16 | 965 |
| 219 | 2600466700060 | 2026-07-16 | 964 |
| 218 | 2600466700059 | 2026-07-16 | 963 |
| 217 | 2600466700058 | 2026-07-16 | 962 |
| 216 | 2600466700057 | 2026-07-16 | 961 |
| 215 | 2600466700056 | 2026-07-16 | 960 |
| 214 | 2600576700055 | 2026-07-16 | 959 |
| 213 | 2600576700054 | 2026-07-15 | 958 |
| 212 | 2600466700053 | 2026-07-15 | 957 |
| 211 | 2600456700052 | 2026-07-14 | 956 |
| 210 | 2600456700051 | 2026-07-11 | 955 |
| 209 | 2600456700050 | 2026-07-11 | 954 |
| 208 | 2600456700049 | 2026-07-11 | 953 |
| 207 | 2600456700048 | 2026-07-11 | 0 |
| 206 | 2600456700047 | 2026-07-11 | 0 |
| 205 | 2600456700046 | 2026-07-11 | 0 |
| 199 | 2600466700015 | 2026-03-30 | 941 |
| 198 | 2600466700014 | 2026-03-10 | 0 |
| 197 | 2600466700013 | 2026-03-08 | 945 |
| 196 | 2600466700012 | 2026-03-08 | 949 |
| 195 | 2600466700011 | 2026-03-08 | 950 |
| 194 | 2600466700010 | 2026-03-08 | 0 |
| 193 | 2600466700009 | 2026-03-08 | 946 |
| 192 | 2600466700008 | 2026-03-08 | 0 |
| 191 | 2600466700007 | 2026-03-08 | 947 |
| 190 | 2600466700006 | 2026-03-08 | 948 |
| 189 | 2600466700005 | 2026-03-07 | 0 |
| 188 | [omitido] | 2026-03-07 | 0 |
| 187 | [omitido] | 2026-03-07 | 0 |
| 186 | [omitido] | 2026-03-07 | 0 |
| 185 | [omitido] | 2026-03-07 | 0 |
| 184 | [omitido] | 2026-03-07 | 0 |
| 183 | [omitido] | 2026-03-07 | 0 |
| 182 | [omitido] | 2026-03-07 | 0 |
| 181 | [omitido] | 2026-03-07 | 0 |
| 180 | [omitido] | 2026-03-06 | 0 |
| 176 | 2500576700039 | 2025-05-19 | 937 |
| 165 | 2500466700025 | 2025-02-25 | 925 |
| 160 | 2500576700018 | 2025-02-16 | 919 |
| 159 | 2500576700017 | 2025-02-16 | 918 |
| 157 | 2500576700015 | 2025-02-15 | 916 |
| 156 | 2500576700014 | 2025-02-14 | 915 |
| 152 | 2500576700010 | 2025-01-27 | 911 |
| 148 | 2500576700006 | 2025-01-24 | 906 |
| 147 | 2500466700005 | 2025-01-23 | 905 |
| 146 | 2500466700004 | 2025-01-23 | 904 |
| 144 | 2500576700002 | 2025-01-12 | 902 |
| 143 | 2500576700001 | 2025-01-10 | 901 |
| 118 | 2400466700006 | 2024-02-22 | 876 |
| 115 | 2300466700053 | 2023-11-15 | 871 |
| 109 | 2300466700045 | 2023-10-03 | 864 |
| 95 | 2200496700123 | 2022-12-25 | 831 |
| 80 | 2200466700099 | 2022-10-24 | 812 |
| 69 | 2200446700069 | 2022-09-12 | 811 |
| 68 | 2200446700068 | 2022-09-12 | 0 |
| 67 | 2200446700067 | 2022-09-12 | 0 |
| 66 | 2200496700066 | 2022-09-12 | 0 |
| 65 | 2200496700065 | 2022-09-12 | 0 |
| 64 | 2200496700064 | 2022-09-12 | 0 |
| 63 | 2200446700063 | 2022-09-12 | 0 |
| 62 | 2200486700062 | 2022-09-12 | 0 |
| 61 | 2200486700061 | 2022-09-12 | 0 |
| 60 | 2200446700060 | 2022-09-12 | 0 |
| 59 | 2200446700059 | 2022-09-12 | 909 |
| 58 | 2200496700058 | 2022-09-08 | 0 |
| 53 | 2200466700050 | 2022-08-13 | 771 |
| 47 | 2100466700050 | 2021-08-05 | 737 |
| 46 | 2100466700049 | 2021-08-05 | 736 |
| 45 | 2100456700048 | 2021-08-05 | 735 |
| 44 | 2100466700047 | 2021-08-05 | 734 |
| 27 | 2000496703335 | 2020-10-30 | 690 |
| 26 | 2000496703334 | 2020-10-30 | 688 |
| 25 | 2000496703333 | 2020-10-30 | 687 |
| 24 | 2000496703332 | 2020-10-30 | 689 |
| 23 | 2000496703331 | 2020-10-30 | 686 |
| 17 | 2000466703323 | 2020-09-24 | 679 |
| 5 | 2000466703311 | 2020-08-24 | 668 |
| 4 | 2000466703310 | 2020-08-24 | 669 |
| 3 | 2000466703309 | 2020-08-24 | 0 |
| 2 | 2000466703308 | 2020-08-24 | 671 |
| 1 | 2000466703307 | 2020-08-24 | 670 |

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
- PASS: REAL_PENDING_ROWS_AVAILABLE
- PASS: INDEPENDENT_ROWS_METADATA_AND_COUNT_AGREE
- PASS: AUTHORIZATION_REQUIRED_HTTP401
- PASS: complete_get_REQUEST_CORRELATED
- PASS: LIST_HTTP200_SUCCESS
- PASS: EXISTING_DYNAMIC_TABLE_CONTRACT
- PASS: GET_RETURNS_COMPLETE_COLLECTION
- PASS: ALL_ROW_VALUE_FIELDS_PRESENT
- PASS: ROW_IDENTITY_NUMERIC_CONTRACT
- PASS: ORDERED_STATE_IDS_MATCH_INDEPENDENT_DATABASE
- PASS: STATE_IDS_UNIQUE
- PASS: NO_OTHER_OWNER_TEMPLATE_OR_STATE_ROWS
- PASS: ALL_ROW_FIELDS_MATCH_DATABASE_WITHOUT_RECORDING_PERSONAL_TEXT
- PASS: COMPATIBLE_ROW_ALIASES_MATCH
- PASS: GET_METADATA_TOTAL_MATCHES_DATABASE
- PASS: LEGACY_GET_METADATA_SINGLE_COMPLETE_PAGE
- PASS: LEGACY_GET_DESCENDING_SORT_METADATA
- PASS: FIXED_COLUMNS_AND_ACTION_COLUMN_PRESENT
- PASS: COLUMN_ALIASES_NORMALIZED
- PASS: IDENTITY_COLUMNS_HIDDEN_BUT_PRESERVED
- PASS: ACTION_COLUMN_RENDERING_CONTRACT
- PASS: ASSIGNMENT_ACTION_IS_CLIENT_EVENT
- PASS: ASSIGNMENT_PAYLOAD_USES_STATE_TASK_AND_CONSECUTIVE
- PASS: REFERENCE_NONPENDING_RADICADO_NOT_LISTED
- PASS: counter_consistency_REQUEST_CORRELATED
- PASS: CURRENT_COUNTER_EQUALS_LIST_TOTAL
- PASS: repeat_get_REQUEST_CORRELATED
- PASS: REPEATED_GET_HTTP200_SUCCESS
- PASS: REPEATED_GET_COMPLETE_TABLE_UNCHANGED
- PASS: TEMPLATE_AND_ACTOR_CONFIGURATION_UNCHANGED
- PASS: ALL_STATE_METADATA_UNCHANGED
- PASS: SOURCE_ROWS_AND_PENDING_COUNT_UNCHANGED
- PASS: SEQUENCES_DOCUMENT_COUNT_REFERENCE_STATE_UNCHANGED

Fallo: No.

GET completo: la paginación y búsqueda server-side pertenecen al POST (REAL-08). Se comparan nombres en memoria sin registrarlos, además de identidad, orden, fechas, tareas y metadata. No hay SQL de escritura ni ejecución de acciones del arnés.

[Detalle JSON](07-listado-pendientes-get-2026-11-12T14-53-37-307Z.json).
