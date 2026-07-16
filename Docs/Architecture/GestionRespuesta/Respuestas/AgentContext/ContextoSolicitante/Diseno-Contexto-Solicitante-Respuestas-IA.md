# Diseno del componente: Contexto relacionado del solicitante para IA

Estado: diseno arquitectonico, no implementacion.

## Proposito

Disenar una capacidad de contexto que ubique antecedentes asociados al mismo solicitante para consumo por tool-calling.

Este componente complementa:

```text
SolicitudDocumentalContext
  -> evidencia de la solicitud actual

RespuestaHistoricalContext
  -> memoria historica institucional por tramite, respuesta o similitud

SolicitanteRelatedContext
  -> antecedentes directos del mismo solicitante
```

Su objetivo no es decidir el caso ni concluir duplicidad automaticamente. Su responsabilidad es entregar antecedentes trazables, acotados y calificados para que un agente redactor pueda mejorar continuidad, consistencia y trazabilidad.

## Problema

Un solicitante puede tener radicados previos, tutelas anteriores, peticiones repetidas, respuestas ya emitidas o soportes relacionados. Ese contexto puede ser valioso para:

- continuidad de atencion;
- deteccion de posibles duplicidades;
- identificacion de antecedentes institucionales;
- trazabilidad de respuestas previas;
- advertencias sobre casos relacionados.

Pero existe un riesgo funcional central:

```text
misma persona != mismos hechos
```

Por tanto, el componente debe entregar antecedentes con razon de relacion y confianza, no conclusiones automaticas.

## Nombre propuesto

Componente:

```text
SolicitanteRelatedContext
```

Tool-calling name:

```text
get_solicitante_related_context
```

Endpoint recomendado:

```http
POST api/GestionCorrespondencia/solicitantes/contexto-relacionado
```

## Integracion transversal AgentContext

Este componente debe cumplir la guia transversal:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md
```

Reglas obligatorias:

- Incluir `schemaVersion` en la respuesta.
- Usar estados normalizados: `ready`, `partial`, `empty`, `stale`, `failed`.
- Resolver y exponer fuentes mediante referencias estables, no con texto libre.
- Incluir `defaultDbAlias` o `tenantKey` en identidades persistidas cuando el despliegue opere sobre multiples aliases o bases.
- No permitir que el agente use antecedentes del mismo solicitante como prueba automatica de los hechos actuales.

## Fuentes de coincidencia

La busqueda debe priorizar identificadores fuertes.

Orden recomendado:

```text
1. Documento de identidad exacto
2. Id interno de tercero/remitente/destinatario si existe
3. Correo electronico exacto
4. Nombre normalizado + otro dato coincidente
5. Direccion normalizada + nombre
6. Similitud difusa de nombre, solo como candidato debil
```

No se recomienda usar nombre libre como unica llave fuerte, porque puede generar falsos positivos.

## Contrato request

```json
{
  "radicado": "string",
  "idTareaWf": 0,
  "idSolicitud": 0,
  "solicitante": {
    "nombre": "string",
    "documentoIdentidad": "string",
    "tipoDocumento": "CC",
    "correo": "string",
    "direccion": "string",
    "idTercero": 0,
    "idRemitente": 0
  },
  "maxCasos": 10,
  "incluirResumen": true,
  "incluirFragmentos": false,
  "minConfidence": "media"
}
```

Reglas:

- Debe existir al menos un identificador fuerte o una combinacion suficiente de senales.
- `documentoIdentidad` o `idTercero` deben tener prioridad sobre nombre/correo.
- `maxCasos` debe tener limite interno.
- `incluirFragmentos=false` por defecto.
- No devolver documentos completos, bytes, paths fisicos ni URLs temporales.

## Contrato response

```json
{
  "schemaVersion": "solicitante-related-context-v1",
  "contextStatus": "ready",
  "requestId": "uuid",
  "solicitante": {
    "nombre": "Maria Fernanda Gomez Perez",
    "documentoIdentidad": "1234567890",
    "matchConfidence": "alta"
  },
  "relatedCases": [
    {
      "radicado": "2025-009812",
      "idTareaWf": 456,
      "idRespuestaRadicado": 88012,
      "fecha": "2025-11-18T00:00:00Z",
      "tramiteDocumento": "ACCION_TUTELA_SALUD",
      "asunto": "Solicitud previa relacionada con autorizacion medica",
      "relationshipReason": "documento_identidad_exact_match",
      "confidence": "alta",
      "caseStatus": "cerrado",
      "summary": "Solicitud previa sobre autorizacion de servicio medico ante entidad de salud.",
      "sources": [
        {
          "sourceType": "solicitante",
          "stableSourceId": "solicitante:radicado:2025-009812",
          "fragmentId": "solicitante:radicado:2025-009812:001",
          "contextRequestId": "uuid",
          "confidence": "alta",
          "usage": "Antecedente asociado por documento de identidad exacto."
        }
      ],
      "warnings": []
    }
  ],
  "warnings": [
    "Los antecedentes relacionados no prueban los hechos del caso actual."
  ],
  "limits": {
    "maxCasos": 10,
    "truncated": false
  }
}
```

## Razones de relacion

Valores recomendados para `relationshipReason`:

```text
documento_identidad_exact_match
id_tercero_exact_match
id_remitente_exact_match
correo_exact_match
nombre_correo_match
nombre_direccion_match
nombre_similarity_candidate
radicado_linked_by_workflow
expediente_linked
manual_link
```

Regla:

- coincidencias exactas por identificador fuerte pueden tener `confidence=alta`;
- coincidencias por nombre + otro dato pueden tener `confidence=media`;
- similitud de nombre sin identificador fuerte debe tener `confidence=baja` y tratarse solo como candidato.

## Estados del contexto

```text
ready
```

Se encontraron antecedentes con confianza suficiente.

```text
partial
```

Se encontraron candidatos, pero falta identificador fuerte o hay datos incompletos.

```text
empty
```

No se encontraron antecedentes relacionados.

```text
failed
```

Error tecnico impide resolver el contexto.

```text
stale
```

Existen antecedentes previamente indexados, pero la fuente cambio o no se puede confirmar frescura.

## Reglas para tool-calling

- Devolver siempre `relationshipReason`.
- Devolver siempre `confidence`.
- Devolver fuentes en formato `SourceRef`: `sourceType`, `stableSourceId`, `fragmentId`, `contextRequestId`, `confidence`, `usage`.
- Incluir advertencia cuando la coincidencia sea debil.
- No afirmar duplicidad automaticamente.
- No mezclar antecedentes del solicitante con prueba del caso actual.
- No devolver contenido sensible fuera de limites.
- Retornar arrays vacios, no `null`.

## Seguridad y privacidad

El componente puede manejar datos personales y datos sensibles. Debe aplicar minimo:

- `[Authorize]`.
- validacion de `defaulalias` y `usuarioid`.
- control de permisos por usuario.
- minimizacion de datos expuestos.
- sanitizacion de fragmentos.
- no loguear documento completo, historia clinica, paths, bytes, tokens ni SQL sensible.

Datos como salud, tutelas, historia clinica o medicamentos deben marcarse como sensibles en `metadata_json` o en advertencias del contrato.

## Relacion con RAG hibrido gobernado

`SolicitanteRelatedContext` no reemplaza la busqueda semantica. Debe limitar el universo permitido para recuperacion.

Flujo recomendado:

```text
identificar solicitante
  -> buscar antecedentes por identificadores fuertes
  -> filtrar por permisos y contexto
  -> recuperar fragmentos autorizados
  -> entregar antecedentes con confianza
```

El retriever semantico puede operar despues, pero solo sobre casos autorizados y relacionados por reglas estructuradas.

## Consumo por el agente redactor

El agente debe consumir fuentes con esta prioridad:

```text
1. Evidencia de la solicitud actual
2. Metadata actual del tramite
3. Antecedentes directos del mismo solicitante
4. Contexto historico institucional por similitud/tramite
5. Normas, plantillas o politicas internas
6. Conocimiento general de IA
```

Regla de redaccion:

El agente puede decir:

```text
Se identifican antecedentes asociados al mismo solicitante...
```

No debe decir:

```text
Este caso ya fue resuelto...
```

salvo que exista relacion directa soportada por expediente, radicado, flujo o decision previa aplicable.

## Persistencia sugerida

Si se requiere read model propio, usar prefijo:

```text
ra_context_solicitante_*
```

Tablas conceptuales:

```text
ra_context_solicitante_index
ra_context_solicitante_case_link
ra_context_solicitante_event
```

### ra_context_solicitante_index

Guarda identidad normalizada del solicitante para recuperacion controlada.

Columnas conceptuales:

- `id`.
- `default_db_alias` o `tenant_key`.
- `solicitante_key`: clave estable no nullable.
- `documento_identidad_hash`.
- `tipo_documento`.
- `nombre_normalizado`.
- `correo_hash`.
- `direccion_hash`.
- `id_tercero`.
- `id_remitente`.
- `metadata_json`.
- `created_at`.
- `updated_at`.

Regla:

No guardar datos personales sensibles sin politica aprobada. Cuando aplique, preferir hashes para campos usados solo como llave de coincidencia.

Las claves unicas deben incluir `default_db_alias` o `tenant_key` si el sistema opera con multiples bases/aliases. No se debe asumir que `documento_identidad_hash`, `id_tercero` o `id_remitente` son globalmente unicos.

### ra_context_solicitante_case_link

Relaciona solicitante normalizado con casos/radicados.

Columnas conceptuales:

- `id`.
- `default_db_alias` o `tenant_key`.
- `solicitante_index_id`.
- `case_key`.
- `radicado`.
- `id_tarea_wf`.
- `id_solicitud`.
- `id_respuesta_radicado`.
- `tramite_documento`.
- `relationship_reason`.
- `confidence`.
- `case_status`.
- `summary_text`.
- `source_hash`.
- `indexed_at`.
- `metadata_json`.

### ra_context_solicitante_event

Auditoria operativa.

Columnas conceptuales:

- `id`.
- `default_db_alias` o `tenant_key`.
- `event_type`.
- `event_status`.
- `solicitante_key`.
- `case_key`.
- `payload_json`.
- `error_code`.
- `error_message`.
- `created_at`.
- `processed_at`.

## Pruebas obligatorias

Unit tests:

- request sin identificador suficiente.
- documento exacto retorna `confidence=alta`.
- id tercero exacto retorna `confidence=alta`.
- nombre sin identificador retorna candidato debil o validacion.
- correo exacto no expone correo en logs.
- datos sensibles no aparecen completos en logs.
- no devuelve paths, bytes ni URLs temporales.

E2E:

```text
Tools/e2e-agent/
```

Escenarios:

- solicitante con antecedentes exactos.
- solicitante sin antecedentes.
- solicitante con nombre similar pero documento distinto.
- antecedentes truncados por limite.
- validacion de contrato tool-calling.

## Criterios de aceptacion

- Existe API/tool de contexto relacionado del solicitante.
- La busqueda prioriza identificadores fuertes.
- Cada antecedente incluye `relationshipReason` y `confidence`.
- El contrato advierte que antecedentes no prueban los hechos actuales.
- No se exponen datos sensibles fuera de limites.
- No se exponen paths fisicos, bytes ni URLs temporales.
- El agente puede consumir esta fuente sin confundir antecedentes con decision del caso.

## Decision arquitectonica recomendada

Incluir `SolicitanteRelatedContext` como tercera fuente de contexto gobernada.

No mezclarla dentro de `RespuestaHistoricalContext`, porque su eje de recuperacion no es el tramite ni la similitud institucional, sino la identidad del solicitante.

Debe operar con coincidencia fuerte por identificacion cuando sea posible y con advertencias explicitas cuando solo existan senales debiles.
