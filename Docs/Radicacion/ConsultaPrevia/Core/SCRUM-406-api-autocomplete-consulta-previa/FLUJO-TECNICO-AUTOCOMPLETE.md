# SCRUM-406 — Flujo técnico de autocomplete para Consulta Previa

## Propósito y estado

Este documento registra el recorrido implementado de la operación de autocomplete desde el cliente hasta la respuesta HTTP. Los nombres de clases, métodos, parámetros, decisiones y códigos corresponden al código de SCRUM-406 revisado el 15 de septiembre de 2026.

El flujo AS-BUILT compartido y su inventario estructural se consolidan al cierre en `Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md`.

## Flujo principal

```text
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Cliente                                                                  │
  │                                                                          │
  │ POST /api/radicacion/consulta-previa/                                    │
  │      plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete       │
  │                                                                          │
  │ Ruta: idPlantilla: long; nombreCanonico: string                          │
  │ Body: ConsultaPreviaRadicadoAutocompleteRequestDto                       │
  │                                                                          │
  │ { "tipo": "entrante|saliente", "texto": "...",                      │
  │   "limite": 20, "contexto": {} }                                      │
  │                                                                          │
  │ El cliente NO envía alias, usuario, tabla, columna, provider ni SQL.     │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
                       ┌──────────────────────────┐
                       │ Middleware [Authorize]   │
                       │ ¿JWT válido?             │
                       └─────────────┬────────────┘
                               SÍ   │   NO
                    ┌───────────────┴───────────────┐
                    ▼                               ▼
        ┌───────────────────────┐       ┌─────────────────────────┐
        │ Controller            │       │ 401 Unauthorized        │
        └───────────┬───────────┘       │ No ejecuta el endpoint. │
                    │                   └─────────────────────────┘
                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ API / Controller                                                         │
  │                                                                          │
  │ ConsultaPreviaRadicadoController.GetAutocompleteAsync(                  │
  │   long idPlantilla, string nombreCanonico,                              │
  │   ConsultaPreviaRadicadoAutocompleteRequestDto request,                 │
  │   CancellationToken cancellationToken)                                  │
  │                                                                          │
  │ • requestId = HttpContext.TraceIdentifier                               │
  │ • request null → 400 AUTOCOMPLETE_REQUEST_INVALIDO                      │
  │ • ValidateClaim<string>("defaulalias")                                 │
  │ • ValidateClaim<string>("usuarioid") y conversión a long              │
  │ • claim inválido → 400 AUTOCOMPLETE_CLAIM_REQUIRED                      │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Fachada                                                                  │
  │                                                                          │
  │ IConsultaPreviaRadicadoService.GetAutocompleteAsync(...)                │
  │ ConsultaPreviaRadicadoService.GetAutocompleteAsync(...)                 │
  │                                                                          │
  │ Delega en IConsultaPreviaRadicadoAutocompleteService.                   │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Servicio de aplicación                                                   │
  │                                                                          │
  │ ConsultaPreviaRadicadoAutocompleteService.GetAutocompleteAsync(         │
  │   long idPlantilla, string nombreCanonico, request,                     │
  │   string defaultDbAlias, long usuarioId, string requestId,              │
  │   CancellationToken cancellationToken)                                  │
  │                                                                          │
  │ Valida:                                                                  │
  │ • idPlantilla > 0 y nombreCanonico no vacío                             │
  │ • tipo normalizado = entrante o saliente                                │
  │ • contexto != null y contexto.Count = 0                                 │
  │ • limite nulo o 1..50; valor predeterminado = 20                        │
  │ • defaultDbAlias no vacío y usuarioId > 0                               │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
                       ┌──────────────────────────┐
                       │ ¿Validación correcta?   │
                       └─────────────┬────────────┘
                               SÍ   │   NO
                    ┌───────────────┴───────────────┐
                    ▼                               ▼
        ┌───────────────────────┐       ┌─────────────────────────┐
        │ Resolver estructura   │       │ 400 Bad Request         │
        └───────────┬───────────┘       │ REQUEST_INVALIDO o     │
                    │                   │ CLAIM_REQUIRED          │
                    │                   └─────────────────────────┘
                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Metadata real de plantilla                                               │
  │                                                                          │
  │ ConsultaPreviaRadicadoEstructuraService.GetEstructuraAsync(...)          │
  │   ↓                                                                      │
  │ ConsultaPreviaRadicadoEstructuraRepository.GetCamposEstructuraAsync(...) │
  │                                                                          │
  │ Tabla: detalle_plantilla_radicado                                        │
  │ Filtro: System_Plantilla_Radicado_id_Plantilla = idPlantilla            │
  │                                                                          │
  │ Lee Campo_Plantilla, Alias_Campo, Tipo_Campo,                           │
  │ Comportamiento_Campo, Orden_Campo, Estado_Campo, Campo_Obligatorio y    │
  │ tam_campo. CampoSistema se deriva: CITARADICADO/FECHALIMITERESPUESTA=1; │
  │ los demás registros de la tabla=0, según la clasificación legacy.      │
  │ Campo_Obligatorio y tam_campo mediante IDapperCrudEngine.               │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Catálogo híbrido y allowlist                                             │
  │                                                                          │
  │ ConsultaPreviaRadicadoAutocompleteCatalog.Resolve(nombreCanonico, campos)│
  │ ConsultaPreviaRadicadoFieldResolver.ResolveAllowedFields(campos)         │
  │                                                                          │
  │ Combina metadata real + política interna v1 + allowlist.                │
  │                                                                          │
  │ Dinámico autorizado: visible, no fijo, CampoSistema=0, DIGITACION y     │
  │ NombreCampo conforme a ^[A-Za-z0-9_]+$. CampoSistema=null no autoriza.  │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
                     ┌──────────────────────────────┐
                     │ ¿Campo y provider           │
                     │ están autorizados?          │
                     └──────────────┬───────────────┘
                              SÍ   │   NO
                   ┌───────────────┴───────────────┐
                   ▼                               ▼
       ┌───────────────────────┐       ┌─────────────────────────┐
       │ ¿texto.Trim().Length │       │ 400 Bad Request         │
       │ >= 2?                 │       │ AUTOCOMPLETE_NO_        │
       └───────────┬───────────┘       │ HABILITADO              │
              SÍ   │   NO              └─────────────────────────┘
       ┌───────────┴────────────┐
       ▼                        ▼
  ┌─────────────────┐   ┌─────────────────────────┐
  │ Elegir provider │   │ 400 Bad Request         │
  └────────┬────────┘   │ REQUEST_INVALIDO        │
           │            │ field=texto             │
           │            └─────────────────────────┘
           ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Providers                                                                │
  │                                                                          │
  │ distinct_values: ConsultaPreviaRadicadoDistinctValuesProvider           │
  │ radicado: ConsultaPreviaRadicadoNumberProvider                          │
  │           exige radicado → r.Consecutivo_Rad                            │
  │                                                                          │
  │ remitente: ConsultaPreviaRadicadoRemitenteProvider → r.Remitente_Cor    │
  │ destinatario: ConsultaPreviaRadicadoDestinatarioProvider                │
  │               → r.Destinatario_Cor                                      │
  │ Ambos validan nombre/columna y retornan texto filtrable, no IDs legacy. │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Repository de valores                                                   │
  │                                                                          │
  │ ConsultaPreviaRadicadoAutocompleteRepository.GetDistinctValuesAsync(    │
  │   ConsultaPreviaRadicadoAutocompleteQuery query,                        │
  │   string defaultDbAlias, string requestId, CancellationToken)           │
  │                                                                          │
  │ Defensa: idPlantilla>0, tipo válido, limite 1..50, alias no vacío,      │
  │ campo visible/consultable y columna conforme a ^r\.[A-Za-z0-9_]+$.     │
  │ Una columna inválida impide ejecutar IDapperCrudEngine.                 │
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ QueryOptions / IDapperCrudEngine                                         │
  │                                                                          │
  │ TableName: rad_gestion AS r                                              │
  │ RawSelect: DISTINCT CAST(columna AS CHAR) AS Value                      │
  │ OrderBy: Value ASC                                                       │
  │ Limit: limite + 1                                                        │
  │ DefaultAlias: claim defaulalias                                          │
  │                                                                          │
  │ Filtros:                                                                 │
  │ • r.System_Plantilla_Radicado_id_Plantilla = @idPlantilla              │
  │ • r.Tipo_radicado_plantilla = @tipoCodigo (1 entrante, 2 saliente)      │
  │ • columna IS NOT NULL                                                    │
  │ • LTRIM(RTRIM(CAST(columna AS CHAR))) <> ''                             │
  │ • CAST(columna AS CHAR) LIKE @texto, cuando hay texto                   │
  │                                                                          │
  │ RawParameters: idPlantilla, tipoCodigo y texto=%texto%. No ejecuta COUNT.│
  └─────────────────────────────────┬────────────────────────────────────────┘
                                    │
                                    ▼
  ┌──────────────────────────────────────────────────────────────────────────┐
  │ Normalización y respuesta                                                │
  │                                                                          │
  │ Convierte a string, Trim, elimina vacíos y duplicados case-insensitive, │
  │ toma `limite`; hasMore = cantidad obtenida > limite.                    │
  │                                                                          │
  │ Con datos → 200, meta.status=ok, items=[{value,label}], hasMore.         │
  │ Sin datos → 200, meta.status=empty, items=[], hasMore=false.             │
  │ Fallo de datos → 500 AUTOCOMPLETE_REPOSITORY_ERROR.                     │
  │ Inesperado → 500 AUTOCOMPLETE_UNEXPECTED.                               │
  │ Los errores se sanitizan: no exponen SQL, rutas, conexión, JWT o stack. │
  └──────────────────────────────────────────────────────────────────────────┘
```

## Matriz de campos y estrategias

| Campo o condición | Estrategia efectiva | Resultado |
|---|---|---|
| Dinámico visible, `campo_sistema=0`, `DIGITACION`, nombre seguro | `distinct_values` | Habilitado |
| Dinámico con `campo_sistema=null`, de sistema, no `DIGITACION` o inseguro | Ninguna | HTTP 400 |
| `radicado` | Provider especializado sobre `r.Consecutivo_Rad` | Habilitado |
| `codigoBarras` | `distinct_values` | Habilitado |
| `cargoDestinatario` | `distinct_values` | Habilitado |
| `areaDestinatario` | `distinct_values` | Habilitado |
| `asunto` | `distinct_values` | Habilitado |
| `expedienteRelacionado` | `distinct_values` | Habilitado |
| `descripcionTramite` | `distinct_values` | Habilitado |
| `fechaRadicacion` | Sin autocomplete | Conserva control `date` |
| `remitente` | Provider especializado sobre `r.Remitente_Cor` | Habilitado |
| `destinatario` | Provider especializado sobre `r.Destinatario_Cor` | Habilitado |

## Regla central de seguridad

```text
                 ┌─────────────────────────────────────┐
                 │ nombreCanonico enviado por cliente │
                 └──────────────────┬──────────────────┘
                                    │
                                    ▼
                 ┌─────────────────────────────────────┐
                 │ Es una petición lógica de campo.   │
                 │ No representa una columna física.  │
                 └──────────────────┬──────────────────┘
                                    │
                                    ▼
                 ┌─────────────────────────────────────┐
                 │ Backend consulta metadata real,    │
                 │ catálogo v1 y allowlist compartida │
                 └──────────────────┬──────────────────┘
                                    │
                         ┌──────────┴───────────┐
                         ▼                      ▼
                 Campo autorizado       Campo no autorizado
                         │                      │
                         ▼                      ▼
                 Resolver columna        400 Bad Request
                 y provider interno      sin acceso a valores
                         │
                         ▼
                 Consulta parametrizada
```

## Contrato HTTP implementado

```text
Solicitud inválida
    └── 400 CONSULTA_PREVIA_AUTOCOMPLETE_REQUEST_INVALIDO

Sin autenticación
    └── 401 Unauthorized por middleware [Authorize]

JWT válido sin defaulalias o usuarioid válido
    └── 400 CONSULTA_PREVIA_AUTOCOMPLETE_CLAIM_REQUIRED

Campo inexistente o estructura no resoluble
    └── 400 CONSULTA_PREVIA_AUTOCOMPLETE_CAMPO_NO_PERMITIDO

Campo sin política o provider compatible
    └── 400 CONSULTA_PREVIA_AUTOCOMPLETE_NO_HABILITADO

Consulta válida sin coincidencias
    └── 200 OK + items=[] + hasMore=false + meta.status=empty

Consulta válida con coincidencias
    └── 200 OK + items=[{value,label}] + hasMore + meta.status=ok

Fallo del Repository
    └── 500 CONSULTA_PREVIA_AUTOCOMPLETE_REPOSITORY_ERROR

Error inesperado
    └── 500 CONSULTA_PREVIA_AUTOCOMPLETE_UNEXPECTED
```

No existen bifurcaciones por rol ni respuestas `403 Forbidden` o `404 Not Found` en esta operación. Agregarlas al flujo técnico describiría un comportamiento no implementado.
