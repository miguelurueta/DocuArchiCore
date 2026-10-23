# Diseño de ContextoSolicitante para respuestas IA

Actualización 2026-10-22. Propuesta de implementación basada en código inspeccionado; no certifica esquema productivo ni despliegue.

## Responsabilidad

Entregar antecedentes autorizados de la persona vinculada a la solicitud actual. Misma persona no significa mismos hechos, petición duplicada ni respuesta ya emitida. El contexto del solicitante no reemplaza la evidencia factual de la solicitud actual ni el contexto histórico institucional.

Endpoint propuesto: POST api/GestionCorrespondencia/solicitantes/contexto-relacionado.
Tool: get_solicitante_related_context.
Conservar una sola ruta/controller: prompt 01 define base, prompt 04 la completa. Inspeccionar consumidores/serializadores antes de extender contratos.

Referencias: [fuentes reales](Fuentes-Reales-Contexto-Solicitante.md), [SQL propuesto](Sql/estructura-tablas-contexto-solicitante.sql), [integración transversal](../Integracion-AgentContext-Respuestas-IA.md), [extracción compartida](../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md).

## Fuentes y autorización

La base existe por partes: terceros en plantillas, radicados, ra_respuesta_radicado y anexos. No se identificó un proveedor completo SolicitanteRelatedContext en los repos revisados. El inventario detalla métodos y límites.

El mapeo de persona se establece por ámbito, plantilla/origen, tipo y rol real. En el escritor de entrada, los nombres físicos de columnas de destinatario externo/remitente interno están invertidos respecto a su semántica aparente. No extender esa conclusión a otros escritores/históricos sin evidencia.

El adapter obtiene identidad a partir de una solicitud autorizada. Si el request incluye persona, comprobar coherencia y rechazar conflicto. Buscar otra persona fuera de ese caso requiere permiso administrativo explícito; no habilitar búsqueda amplia por nombre en la tool estándar.

El worker usa identidad técnica de mínimo privilegio y ámbito configurado. El lector valida permisos actuales por caso y documento antes de ranking/conteos/paginación. No materializar el índice según permisos del primer usuario. El método UsuarioTieneAccesoRespuestaRadicadoAsync inspeccionado solo prueba existencia; no es suficiente como autorización. Si falta política verificable, no exponer el recurso afectado.

## Identidad y matching

- subject_key opaca estable asignada al sujeto; no depende de nombre ni versión de secreto.
- Identificadores en tabla separada, con identity_kind, identity_namespace, normalizer_version y key_version.
- HMAC-SHA-256 con secreto externo y entrada canónica que incluye ámbito, tipo y namespace/origen. Hash simple de cédula/correo no satisface este diseño. Un hash sigue siendo dato sensible, no anonimización.
- Documento exacto exige tipo y emisor/país cuando esté disponible; si falta una dimensión necesaria para distinguir identidades, no confirmar por coincidencia de dígitos.
- ID tercero exacto exige misma base, plantilla/tabla y rol normalizado. ID remitente/destinatario no es global.
- Confianza alta requiere identificador fuerte coherente y fuente comprobada. Conflictos fuertes excluyen asociación automática; no resolver el conflicto por nombre o correo coincidente.
- Correo/dirección compartidos o nombre similar son candidatos débiles. No fusionar sujetos por ellos. Por defecto no se entregan en la tool; si política autoriza, se distinguen como candidatos y nunca como identidad confirmada.
- Rotación de clave: lecturas por versiones admitidas y escritura de tokens activos bajo política; backfill desde fuentes autorizadas, sin persistir identidad cruda para facilitar rotación. No se puede convertir un HMAC viejo a otro sin fuente original. Conservar subject_key, auditar progreso, verificar cobertura antes de retirar clave anterior.
- Normalización versionada, preservando ceros significativos y caracteres según tipo; no reglas universales de eliminación de signos ni puntuación de correo. Las reglas se prueban contra metadata real.

No establecer porcentajes de confianza inventados. relationshipReason describe prueba exacta o señal; confidence usa alta/media/baja con reglas deterministas documentadas. Separar confianza de identidad de calidad del OCR y de similitud temática.

## Persistencia y consistencia

Prefijo ra_context_solicitante_. SQL de instalación nueva, no migración ejecutada. Motor objetivo compatible con capacidades MySQL 5.1, JSON serializado LONGTEXT y fechas UTC provistas por aplicación; validar en motor real.

| Tabla | Responsabilidad |
|---|---|
| index | Sujeto opaco por ámbito, estado/revisión y metadata mínima. Sin nombre/correo/cédula crudos. |
| identity | Tokens HMAC versionados por sujeto/origen/tipo. Búsqueda no única entre sujetos: duplicados son ambigüedad, no fusión automática. |
| case_link | Relación sujeto–caso canónico, rol, evidencia estructurada/versionada, confianza y vigencia. |
| event | Dedupe por ámbito + evento + relación/operación; reconciliación/auditoría sin PII cruda. |
| checkpoint | Cursor por ámbito/origen/partición, revisión optimista. |

case_key identifica caso canónico dentro del ámbito. Unicidad (solicitante_index_id, case_key), no caso único global: varias personas pueden participar. Consolidar registros de tarea/solicitud/respuesta del mismo caso y excluir el caso actual. No presentar su apertura en ra_respuesta_radicado como respuesta emitida sin verificar estado/fecha efectivos.

Fuentes estructuradas conservan referencia, campos permitidos, procedencia y revisión/snapshot controlado. Fuentes documentales guardan stableSourceId/sourceVersion/extractionRef/fragmentId comunes; sin copia autoritativa del OCR. sources_json tiene esquema validado y límites; no texto libre ni URLs/rutas. Resúmenes nullable, solo de productor explícito autorizado con versión/procedencia; no se inventan.

Usar revisión optimista, escritura transaccional de vínculo/fuentes/evento y checkpoints confirmados tras lote. Borrado, cambio de persona/rol, anulación y revocación invalidan vínculos. Una corrección de identidad no fusiona historiales sin trazabilidad. Definir retención y auditoría evitando cascadas que eliminen evidencia sin decisión explícita.

CREATE IF NOT EXISTS no cambia instalaciones existentes. Si existen tablas/IDs legacy, migración aditiva, backfill verificable, transición de lectores, rollback y protección de datos previos. No alterar tablas fuente por implementar este read model.

## API y relación con OCR

La tool consulta read model y permisos, no hace barridos de tablas ni abre originales. Mínimos del request: identificador de solicitud/radicado/tarea resoluble, maxCasos acotado y opciones de evidencia. Si se admiten identificadores de persona, son señales a validar; no autorización.
incluirFragmentos=false e incluirResumen=false por defecto. minConfidence no puede rebajar la política del servidor.

Sin petición de texto, metadata autorizada suficiente puede ser ready sin OCR. Si se solicita texto y no hay resultado, disponibilidad documental pending/processing/paused/excluded/failed/unsupported/stale según estado real; responder partial sin disparar ni esperar OCR. Un resultado vigente autorizado sigue disponible con disparo OCR deshabilitado. Preparación/backfill se solicita fuera de la tool, conforme al núcleo común.

Estados de contexto: ready, partial, empty, stale, failed.
- ready: cobertura suficiente para el alcance solicitado, fuentes vigentes y acceso verificado.
- partial: índice incompleto, candidato incierto autorizado, truncamiento o evidencia solicitada ausente; puede no tener casos todavía.
- empty: búsqueda autorizada completa confirma ausencia de antecedentes elegibles. No corresponde a fallo ni a índice no preparado.
- stale: proyección desactualizada; no entregar evidencia vieja como vigente.
- failed: error impide contexto confiable, con contrato de errores real.

Envelope común: schemaVersion, requestId, contextStatus, warnings, missingData, limits y sources; relatedCases conserva los casos. SourceRef utiliza sourceType, stableSourceId, fragmentId cuando exista, contextRequestId, confidence y usage. Para fuentes documentales, agregar/mapear sourceVersion/extractionRef conforme al contrato real y su versión. Para metadata, fragmentId puede ser null y la auditoría recupera la revisión consultada; no inventar un fragmento OCR.

Ejemplo conceptual de data (IDs ilustrativos; congelar schemaVersion con consumidores):
```json
{
  "schemaVersion": "solicitante-related-context-v2",
  "requestId": "req-ejemplo",
  "contextStatus": "ready",
  "solicitante": { "subjectRef": "persona-opaca", "matchConfidence": "alta" },
  "relatedCases": [{
    "caseRef": "caso-opaco-1",
    "radicado": "RAD-EJEMPLO",
    "relationshipReason": "verified_source_record",
    "confidence": "alta",
    "caseStatus": "estado-verificado",
    "summary": null,
    "documentAvailability": "not_requested",
    "sources": [{
      "sourceType": "solicitante",
      "stableSourceId": "metadata-opaca-1",
      "fragmentId": null,
      "contextRequestId": "ctx-ejemplo-1",
      "confidence": "alta",
      "usage": "Vinculo estructurado del solicitante con el antecedente."
    }]
  }],
  "sources": [{
    "sourceType": "solicitante",
    "stableSourceId": "metadata-opaca-1",
    "fragmentId": null,
    "contextRequestId": "ctx-ejemplo-1",
    "confidence": "alta",
    "usage": "Vinculo estructurado del solicitante con el antecedente."
  }],
  "missingData": [],
  "warnings": ["Los antecedentes no prueban los hechos del caso actual."],
  "limits": { "maxCasos": 10, "truncated": false },
  "sourceCoverage": { "inventoryComplete": true, "casesFound": 1, "casesReturned": 1, "documentEvidenceRequested": false }
}
```

Colecciones vacías, nunca null. No exponer tokens de matching ni claves de ámbito. sourceCoverage se calcula para el usuario, no desde totales globales del índice. SourceRef y schemaVersion se implementan de manera compatible con infraestructura existente, no por copiar ejemplos.

## Orden y aceptación

01: contratos, mapa inicial de fuentes/roles y autorización. 02: persistencia e identidad versionada. 03: proveedor real paginado, matching e indexación/reconciliación. 04: misma API y lectura autorizada. 05: pruebas integradas y evidencia. Seguridad y pruebas comienzan en 01; no posponer controles al último prompt.

No es requisito terminar OCR para metadata de antecedentes. La rama documental sí requiere lector común/versionado/permisos probado; no sustituirlo por extractor de solicitante.

Aplicar ERR-01..08 de [norma de errores](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), inspeccionar código/consumidores y registrar pruebas HTTP/Production y apiErrorReview por SCRUM. Un PASS textual no acredita implementación. No afirmar autorización real, SQL compatible ni matching correcto sin pruebas sobre sus fuentes.
