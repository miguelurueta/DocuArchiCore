# Exploracion: agente redactor de respuestas asistido por contexto

Estado: exploracion arquitectonica, no implementacion.

## Objetivo

Explorar el diseno de un agente redactor de respuestas para Gestion de Correspondencia que genere borradores editables a partir de:

- contexto documental de la solicitud actual;
- contexto historico de respuestas institucionales;
- reglas internas, plantillas o politicas cuando existan;
- conocimiento general de IA solo como complemento.

La solucion no debe comportarse como un chatbot que lee PDFs en vivo ni como un automatismo que emite la respuesta final. Debe funcionar como un redactor asistido que produce un borrador trazable, revisable y sujeto a aprobacion humana.

## Decision arquitectonica inicial

Crear un tercer componente separado de los proveedores de contexto:

```text
SolicitudDocumentalContext
  -> evidencia de la solicitud actual

RespuestaHistoricalContext
  -> memoria historica institucional

SolicitanteRelatedContext
  -> antecedentes asociados al mismo solicitante

AgenteRedactorRespuesta
  -> consumidor/orquestador que redacta borradores
```

No se recomienda mezclar la generacion de respuesta dentro de `ContextoSolicitud` ni dentro de `ContextoHistorico`, porque esos componentes deben conservar una responsabilidad acotada: preparar y entregar evidencia.

Correccion de secuencia:

El agente no debe ser la primera pieza implementada. Debe construirse despues de tener proveedores de contexto estables, con contratos versionados y pruebas de seguridad.

Orden recomendado:

```text
1. SolicitudDocumentalContext metadata-only
2. Persistencia/read model de contexto de solicitud
3. Extraccion documental offline o bajo demanda controlada
4. RespuestaHistoricalContext con backfill/checkpoint
5. SolicitanteRelatedContext gobernado
6. RespuestaDraftAgent
```

La primera entrega debe validar la frontera arquitectonica: obtener evidencia estructurada sin leer PDFs masivamente, sin URLs temporales, sin paths fisicos y sin generar respuesta.

## Clasificacion de la solucion

La solucion se clasifica como:

```text
Agentic RAG empresarial con human-in-the-loop
```

Mas especificamente:

```text
Agente redactor documental con recuperacion de contexto estructurado,
memoria historica institucional, evidencia trazable y aprobacion humana.
```

No es RAG clasico puro, porque el agente no solo busca fragmentos. Tambien debe:

- evaluar suficiencia del contexto;
- comparar la solicitud actual con respuestas previas;
- detectar datos faltantes;
- redactar un borrador;
- citar fuentes internas usadas;
- marcar incertidumbres;
- entregar una salida estructurada para revision humana.

## Arquitectura propuesta

El diagrama de alto nivel representa a `DocuArchi Core` como contenedor funcional de tres componentes separados: dos proveedores de contexto y un agente consumidor/orquestador.

```text
[DocuArchi Core]
   |
   +-- SolicitudDocumentalContext
   |      - indexa documentos de solicitud
   |      - extrae texto PDF
   |      - resume
   |      - fragmenta
   |      - calcula hash
   |
   +-- RespuestaHistoricalContext
   |      - indexa respuestas anteriores
   |      - extrae documentos historicos
   |      - resume respuestas previas
   |      - entrega contexto por filtros
   |
   +-- SolicitanteRelatedContext
   |      - ubica radicados del mismo solicitante
   |      - prioriza coincidencia por identificacion
   |      - resume antecedentes directos
   |      - advierte coincidencias debiles
   |
   +-- RespuestaDraftAgent
          - consume ambos contextos
          - razona sobre la solicitud
          - redacta borrador
          - devuelve evidencias
          - requiere aprobacion humana
```

Lectura arquitectonica del diagrama:

- `SolicitudDocumentalContext` prepara evidencia de la solicitud actual.
- `RespuestaHistoricalContext` prepara memoria institucional reutilizable.
- `SolicitanteRelatedContext` prepara antecedentes asociados al mismo ciudadano/solicitante, sin asumir que sean los mismos hechos.
- `RespuestaDraftAgent` no indexa ni extrae documentos directamente en el flujo online; consume contexto preparado, razona sobre el caso y genera un borrador trazable.
- La aprobacion humana queda fuera del agente y es obligatoria antes de documento final, radicacion o envio.

## Componentes relacionados

### 1. Contexto documental de solicitud

Documento de diseno relacionado:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md
```

Tool propuesta:

```text
get_solicitud_document_context
```

Responsabilidad:

- entregar documentos, metadata, resumenes y fragmentos de la solicitud actual;
- exponer `contextStatus`, `warnings`, `missingData`, `limits` y `requestId`;
- no generar respuestas;
- no modificar tramite;
- no devolver bytes ni paths fisicos.

### 2. Contexto historico de respuestas

Documento de diseno relacionado:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Diseno-Componente-Contexto-Historico-Respuestas-IA.md
```

Tool propuesta:

```text
get_historical_response_context
```

Responsabilidad:

- entregar respuestas previas similares o relacionadas;
- incluir patrones, documentos historicos indexados, anexos, estados y fechas;
- advertir posibles malas clasificaciones;
- no redactar respuestas nuevas;
- no ejecutar acciones transaccionales.

### 3. Agente redactor de respuesta

### 3. Contexto relacionado del solicitante

Documento de diseno relacionado:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Diseno-Contexto-Solicitante-Respuestas-IA.md
```

Tool propuesta:

```text
get_solicitante_related_context
```

Responsabilidad:

- ubicar radicados, solicitudes, respuestas o antecedentes asociados al mismo solicitante;
- priorizar coincidencias exactas por documento de identidad o identificador interno;
- usar correo, nombre normalizado y direccion solo como senales secundarias;
- entregar razones de relacion y nivel de confianza;
- advertir que `misma persona` no significa `mismos hechos`;
- no modificar estado del tramite;
- no exponer datos sensibles fuera del contrato autorizado.

### 4. Agente redactor de respuesta

Nombre tecnico sugerido:

```text
RespuestaDraftAgent
```

Nombre funcional sugerido:

```text
AgenteRedactorRespuesta
```

Responsabilidad:

- consumir contexto actual e historico;
- evaluar suficiencia;
- identificar intencion, hechos, entidades, fechas, obligaciones y peticiones;
- generar un borrador editable;
- citar fuentes internas usadas;
- marcar incertidumbres;
- devolver salida estructurada;
- dejar trazabilidad del contexto usado;
- requerir revision y aprobacion humana.

## Orientacion tecnica del agente

`RespuestaDraftAgent` debe disenarse como un agente configurable que consuma APIs mediante tool calling. No debe quedar acoplado exclusivamente a una implementacion puntual de proveedor IA ni a endpoints fijos.

Orientacion recomendada:

```text
RespuestaDraftAgent
  |
  +-- Microsoft.Extensions.AI / abstraccion compatible
  |
  +-- Agent configuration
  |     - modelo
  |     - temperatura
  |     - max tokens
  |     - top_p / parametros equivalentes
  |     - version de prompt
  |     - tools habilitadas
  |
  +-- Tool calling configurable
  |     - APIs internas
  |     - endpoints por ambiente
  |     - contratos request/response
  |     - autenticacion
  |     - limites y timeouts
  |
  +-- Persistencia
        - configuracion de agentes
        - registro de tools
        - auditoria de ejecucion
        - borradores y fuentes usadas
```

El objetivo es que el agente pueda operar con la mayoria de agentes o clientes compatibles con el ecosistema `Microsoft.Extensions.AI`, manteniendo un contrato propio de negocio para DocuArchi Core.

## Compatibilidad con Microsoft.Extensions.AI

Se recomienda que la capa de IA del agente use una abstraccion compatible con `Microsoft.Extensions.AI` para evitar acoplamiento directo a un proveedor especifico.

Beneficios esperados:

- permitir cambiar proveedor/modelo con menor impacto;
- estandarizar opciones de generacion;
- habilitar tool calling de forma uniforme cuando el proveedor lo soporte;
- facilitar inyeccion por DI y pruebas unitarias;
- mantener configuracion por ambiente o por tipo de agente.

Conceptualmente:

```text
Controller / UseCase
  |
  v
RespuestaDraftAgentService
  |
  +--> IChatClient / abstraccion compatible
  |
  +--> IAgentToolRegistry
  |
  +--> IAgentConfigurationProvider
  |
  +--> IAgentExecutionRepository
```

La implementacion concreta puede variar, pero el contrato del dominio no debe depender de clases especificas del proveedor IA. El dominio debe hablar en terminos de:

- mensajes;
- instrucciones del sistema;
- tools disponibles;
- parametros de generacion;
- resultado estructurado;
- auditoria de ejecucion.

## Configuracion del agente

Los agentes deben ser configurables, idealmente desde base de datos y con valores por defecto en configuracion de aplicacion.

Parametros configurables:

- `agentName`: nombre logico del agente.
- `agentVersion`: version funcional.
- `modelProvider`: proveedor IA.
- `modelName`: modelo a usar.
- `temperature`: nivel de variabilidad.
- `maxOutputTokens`: limite de tokens de salida.
- `topP`: parametro de muestreo si aplica.
- `frequencyPenalty`: penalizacion de frecuencia si aplica.
- `presencePenalty`: penalizacion de presencia si aplica.
- `systemPromptVersion`: version de instrucciones del agente.
- `responseSchemaVersion`: version del contrato de salida.
- `enabledTools`: tools habilitadas para el agente.
- `timeoutMs`: timeout maximo de generacion.
- `maxToolCalls`: numero maximo de llamadas a tools por ejecucion.
- `requireHumanApproval`: regla para impedir ejecucion automatica.
- `isActive`: permite activar/desactivar configuraciones.

Ejemplo conceptual:

```json
{
  "agentName": "RespuestaDraftAgent",
  "agentVersion": "1.0",
  "modelProvider": "azure-openai",
  "modelName": "gpt-4.1",
  "temperature": 0.2,
  "maxOutputTokens": 3000,
  "topP": 1.0,
  "systemPromptVersion": "respuesta-draft-v1",
  "responseSchemaVersion": "draft-response-v1",
  "enabledTools": [
    "get_solicitud_document_context",
    "get_historical_response_context",
    "validate_response_against_context"
  ],
  "timeoutMs": 60000,
  "maxToolCalls": 5,
  "requireHumanApproval": true,
  "isActive": true
}
```

## Tool calling configurable

Las tools no deben estar cableadas como llamadas directas a servicios concretos dentro del agente. Deben registrarse en un catalogo configurable.

Cada tool deberia declarar:

- nombre estable para IA;
- descripcion funcional;
- endpoint o handler interno;
- metodo HTTP si consume API;
- contrato JSON de entrada;
- contrato JSON de salida;
- esquema de autenticacion;
- permisos requeridos;
- timeout;
- politica de reintentos;
- limites de payload;
- si puede devolver contenido sensible;
- si requiere auditoria;
- si esta habilitada por agente, ambiente o rol.

Ejemplo conceptual de registro:

```json
{
  "toolName": "get_solicitud_document_context",
  "description": "Obtiene contexto documental preparado de una solicitud actual.",
  "kind": "http",
  "method": "POST",
  "endpoint": "api/GestionCorrespondencia/solicitudes/contexto-documental",
  "requestSchemaVersion": "solicitud-context-v1",
  "responseSchemaVersion": "solicitud-context-v1",
  "timeoutMs": 15000,
  "requiresUserContext": true,
  "auditEnabled": true,
  "isActive": true
}
```

Este catalogo permite que el mismo `RespuestaDraftAgent` consuma distintas APIs segun configuracion, por ejemplo:

- contexto documental actual;
- contexto historico;
- plantillas institucionales;
- catalogo de normas internas;
- detalle puntual de documento;
- exportacion de documento despues de aprobacion;
- auditoria de uso de contexto.

Regla:

La configuracion puede permitir agregar o deshabilitar tools, pero no debe permitir que una tool evada las reglas de gobierno del agente. Por ejemplo, una tool de envio o radicacion no debe estar disponible en fases iniciales, y en fases futuras solo podria ejecutarse despues de aprobacion humana explicita.

## Flujo conceptual

```text
Usuario abre solicitud
  |
  v
Sistema identifica radicado / idTareaWf / idSolicitud
  |
  v
AgenteRedactorRespuesta
  |
  +--> get_solicitud_document_context
  |
  +--> get_historical_response_context
  |
  +--> get_solicitante_related_context
  |
  v
Evalua suficiencia y coherencia del contexto
  |
  +--> contexto suficiente
  |      -> genera borrador trazable
  |
  +--> contexto parcial
  |      -> genera borrador con advertencias
  |
  +--> contexto insuficiente
         -> solicita datos faltantes o escala a usuario
```

Precondiciones para habilitar `RespuestaDraftAgent`:

- `get_solicitud_document_context` debe entregar `requestId`, `contextStatus`, fuentes estables y limites.
- `get_historical_response_context` debe entregar historicos acotados, no consultas amplias sobre tablas crudas.
- `get_solicitante_related_context` debe entregar antecedentes con `relationshipReason`, `confidence` y advertencias cuando la coincidencia sea debil.
- Ambos proveedores deben garantizar que no exponen paths fisicos, bytes, secretos ni SQL sensible.
- Debe existir una politica de persistencia/auditoria para ejecuciones del agente.
- Debe existir validacion contra fuentes antes de presentar el borrador.

Si alguna precondicion falla, el agente debe retornar `insufficient_context`, `partial` o `failed`; no debe compensar con conocimiento general de IA.

## Flujo de salida operativa

```text
PDF/documentos de solicitud actual
   |
   v
Contexto documental de solicitud
   |
   v
Agente redactor de respuesta
   |
   +--> Contexto historico de respuestas
   |
   +--> Reglas internas / plantillas / politicas
   |
   +--> Conocimiento general IA como complemento
   |
   v
Borrador estructurado y trazable
   |
   v
Revision humana
   |
   v
Documento final / radicacion / envio
```

## Prioridad de fuentes

El agente debe respetar esta prioridad:

```text
1. Evidencia de la solicitud actual
2. Metadata actual del tramite
3. Antecedentes directos del mismo solicitante
4. Contexto historico institucional por similitud/tramite
5. Normas, plantillas o politicas internas
6. Conocimiento general de IA
```

Regla clave:

Si falta evidencia documental critica, el agente no debe inventar una respuesta desde conocimiento general. Debe devolver `insufficient_context` o `partial` con datos faltantes y advertencias.

Ejemplo de salida esperada ante contexto insuficiente:

```text
No hay suficiente contexto documental para elaborar una respuesta confiable.
Faltan: documento principal / anexos / identificacion del tramite / historico similar.
```

## Estados del agente

```text
draft
```

El contexto es suficiente para generar un borrador revisable.

```text
partial
```

El contexto permite redactar una version preliminar, pero existen advertencias, truncamientos, documentos sin extraer o faltantes no criticos.

```text
insufficient_context
```

No existe evidencia suficiente para producir un borrador confiable.

```text
failed
```

Un error tecnico impide completar la evaluacion o generacion.

## Contrato conceptual de salida

No se recomienda devolver solo texto plano. El agente debe retornar una respuesta estructurada:

```json
{
  "estado": "draft",
  "tituloSugerido": "Respuesta a solicitud...",
  "borrador": "Texto editable de la respuesta...",
  "resumenSolicitud": "Resumen breve de lo solicitado...",
  "fundamento": [
    {
      "tipo": "solicitud",
      "sourceId": "solicitud:IMP01:123",
      "fragmentId": "solicitud:IMP01:123:001"
    },
    {
      "tipo": "historico",
      "idRespuestaRadicado": 456,
      "sourceId": "historico:respuesta:456"
    }
  ],
  "advertencias": [],
  "datosFaltantes": [],
  "nivelConfianza": "alta",
  "contextRequestIds": [
    "uuid-contexto-solicitud",
    "uuid-contexto-historico"
  ],
  "validacion": {
    "estado": "valid",
    "hallazgos": []
  }
}
```

### SourceRef comun para validacion

El campo `fundamento` debe normalizarse internamente como referencias de fuente resolubles. La forma minima recomendada es:

```json
{
  "sourceType": "solicitud|historico|solicitante|plantilla|politica|general",
  "stableSourceId": "solicitud:IMP01:501",
  "fragmentId": "solicitud:IMP01:501:001",
  "contextRequestId": "ctx-solic-tutela-001",
  "confidence": "alta|media|baja",
  "usage": "Hecho central usado para redactar el borrador."
}
```

La validacion del borrador debe poder resolver cada fuente por:

```text
contextRequestId + sourceType + stableSourceId + fragmentId
```

Si una fuente citada no puede recuperarse, la validacion debe reportar `source_not_found`. Si la fuente proviene de un contexto truncado, debe reportar `truncated_context`.

Campos recomendados:

- `estado`: resultado operativo del agente.
- `tituloSugerido`: titulo editable para el documento o respuesta.
- `borrador`: texto generado, editable por usuario.
- `resumenSolicitud`: interpretacion breve de lo solicitado.
- `fundamento`: fuentes internas usadas para sustentar la redaccion.
- `advertencias`: riesgos, limitaciones o inconsistencias detectadas.
- `datosFaltantes`: informacion necesaria para mejorar o habilitar el borrador.
- `nivelConfianza`: confianza operativa, no certeza legal.
- `contextRequestIds`: identificadores de las llamadas de contexto usadas.
- `validacion`: resultado de una validacion del borrador contra las fuentes.

El response debe incluir `responseSchemaVersion` o `schemaVersion` para versionar el contrato del borrador y permitir evolucionar el agente sin romper consumidores.

## Tools del agente

Tools minimas recomendadas como configuracion inicial:

```text
get_solicitud_document_context
get_historical_response_context
get_solicitante_related_context
validate_response_against_context
register_agent_context_usage
```

Tools futuras posibles, habilitables por configuracion:

```text
get_document_detail
classify_request_type
suggest_response_template
export_response_document
```

Nota de diseno:

`generate_response_draft` puede ser el caso de uso principal del componente, pero no necesariamente una tool externa. Si `RespuestaDraftAgent` es el orquestador, la generacion del borrador es su responsabilidad interna y las tools deberian reservarse para consulta, validacion, auditoria y exportacion.

Estas tools deben provenir del catalogo configurable y de los bindings activos del agente. El codigo del agente no deberia asumir que una tool existe si no esta habilitada en su configuracion efectiva.

## Reglas de gobierno

El agente debe cumplir reglas estrictas:

- No inventar hechos no presentes en la solicitud, historico o reglas internas.
- No afirmar que se hizo una accion si solo genero un borrador.
- No enviar, radicar ni publicar automaticamente.
- No modificar estado del tramite.
- No exponer paths fisicos ni bytes.
- No exponer secretos, tokens, SQL sensible ni connection strings.
- Citar fuentes internas usadas.
- Marcar incertidumbre.
- Distinguir evidencia documental, historico y conocimiento general.
- Dejar trazabilidad del contexto usado.
- Respetar permisos del usuario autenticado.
- Tratar respuestas historicas como precedente institucional, no como verdad del caso actual.

## Validacion del borrador

Se recomienda una etapa explicita:

```text
validate_response_against_context
```

Responsabilidad:

- revisar que el borrador no afirme hechos sin soporte;
- detectar fechas, entidades o obligaciones no respaldadas;
- verificar que las fuentes citadas existan en los contextos usados;
- resolver fuentes por `contextRequestId`, `sourceType`, `stableSourceId` y `fragmentId`;
- marcar afirmaciones debiles;
- devolver hallazgos estructurados.

La validacion no reemplaza la revision humana. Solo reduce riesgo antes de presentar el borrador.

## Persistencia sugerida para auditoria del agente

Los componentes de contexto ya tienen su propia persistencia. El agente deberia tener persistencia separada para:

- configuracion versionada de agentes;
- catalogo de tools disponibles;
- relacion agente/tools habilitadas;
- ejecucion y auditoria de tool calling;
- borradores generados;
- fuentes usadas;
- validaciones y eventos humanos.

Tablas conceptuales:

```text
ra_agent_config
ra_agent_tool_catalog
ra_agent_tool_binding
ra_agent_execution
ra_agent_tool_execution
ra_agent_response_draft
ra_agent_response_draft_source
ra_agent_response_draft_validation
ra_agent_response_draft_event
```

### ra_agent_config

Guarda configuracion versionada del agente.

Columnas conceptuales:

- `id`.
- `agent_name`.
- `agent_version`.
- `model_provider`.
- `model_name`.
- `temperature`.
- `max_output_tokens`.
- `top_p`.
- `frequency_penalty`.
- `presence_penalty`.
- `system_prompt_version`.
- `response_schema_version`.
- `timeout_ms`.
- `max_tool_calls`.
- `require_human_approval`.
- `is_active`.
- `metadata_json`.
- `created_by`.
- `created_at`.
- `updated_at`.

Reglas:

- Debe existir una unica configuracion activa por `agent_name` y `agent_version`, o una regla explicita de seleccion.
- Cambios de temperatura, modelo, tokens o prompt deben generar nueva version o dejar auditoria.
- La configuracion no debe guardar secretos. Referencias a credenciales deben resolverse por configuracion segura del ambiente.

### ra_agent_tool_catalog

Guarda el catalogo de tools que pueden ser consumidas por agentes.

Columnas conceptuales:

- `id`.
- `tool_name`.
- `description`.
- `kind`: `http`, `internal-handler`, `database`, `queue`.
- `http_method`.
- `endpoint`.
- `request_schema_version`.
- `response_schema_version`.
- `timeout_ms`.
- `retry_policy_json`.
- `requires_user_context`.
- `required_permission`.
- `audit_enabled`.
- `is_active`.
- `metadata_json`.
- `created_at`.
- `updated_at`.

Reglas:

- El endpoint debe ser configurable por ambiente.
- La tool debe declarar limites y timeout.
- La tool no debe exponer paths fisicos, bytes ni secretos.
- Las tools transaccionales deben estar deshabilitadas por defecto para este agente.

### ra_agent_tool_binding

Relaciona agentes con tools habilitadas.

Columnas conceptuales:

- `id`.
- `agent_config_id`.
- `tool_catalog_id`.
- `tool_order`.
- `is_required`.
- `is_active`.
- `limits_json`.
- `created_at`.
- `updated_at`.

Uso:

- Permite que `RespuestaDraftAgent` use un conjunto de tools distinto por version.
- Permite habilitar nuevas APIs sin cambiar el codigo del agente, siempre que cumplan contrato y gobierno.
- Permite deshabilitar una tool problematica sin apagar el agente completo.

### ra_agent_execution

Guarda cada ejecucion del agente.

Columnas conceptuales:

- `id`.
- `agent_config_id`.
- `execution_id`.
- `radicado`.
- `id_tarea_wf`.
- `id_solicitud`.
- `requested_by`.
- `status`.
- `input_metadata_json`.
- `generation_options_json`.
- `started_at`.
- `finished_at`.
- `duration_ms`.
- `error_code`.
- `error_message`.

Reglas:

- No guardar documentos completos ni texto sensible innecesario.
- Registrar parametros efectivos de generacion para auditoria.
- Asociar cada borrador generado con una ejecucion concreta.

### ra_agent_tool_execution

Guarda llamadas a tools realizadas dentro de una ejecucion.

Columnas conceptuales:

- `id`.
- `agent_execution_id`.
- `tool_catalog_id`.
- `tool_name`.
- `request_id`.
- `status`.
- `started_at`.
- `finished_at`.
- `duration_ms`.
- `http_status`.
- `error_code`.
- `input_summary_json`.
- `output_summary_json`.
- `metadata_json`.

Reglas:

- Guardar resumen de entrada/salida, no payload completo si contiene informacion sensible.
- Conservar `requestId` retornado por APIs de contexto.
- Permitir reconstruir que evidencia fue consultada antes de generar el borrador.

### ra_agent_response_draft

Guarda metadata del borrador generado.

Columnas conceptuales:

- `id`.
- `agent_execution_id`.
- `agent_config_id`.
- `radicado`.
- `id_tarea_wf`.
- `id_solicitud`.
- `estado`.
- `titulo_sugerido`.
- `resumen_solicitud`.
- `draft_text`.
- `nivel_confianza`.
- `model_provider`.
- `model_name`.
- `temperature`.
- `max_output_tokens`.
- `prompt_version`.
- `response_schema_version`.
- `created_by`.
- `created_at`.
- `updated_at`.

### ra_agent_response_draft_source

Guarda fuentes usadas por el borrador.

Columnas conceptuales:

- `id`.
- `draft_id`.
- `source_type`: `solicitud`, `historico`, `plantilla`, `politica`, `general`.
- `source_id`.
- `fragment_id`.
- `id_respuesta_radicado`.
- `context_request_id`.
- `metadata_json`.
- `created_at`.

### ra_agent_response_draft_validation

Guarda resultado de validacion.

Columnas conceptuales:

- `id`.
- `draft_id`.
- `validation_status`.
- `findings_json`.
- `validated_at`.
- `validator_version`.

### ra_agent_response_draft_event

Guarda eventos operativos.

Columnas conceptuales:

- `id`.
- `draft_id`.
- `event_type`: `created`, `validated`, `edited`, `approved`, `discarded`, `exported`.
- `actor_user_id`.
- `metadata_json`.
- `created_at`.

Regla:

Esta persistencia no debe reemplazar la respuesta final ni el documento oficial. Sirve para trazabilidad del uso de IA y auditoria del borrador.

## Por que no leer PDFs en vivo desde el agente

No se recomienda que el agente abra y procese PDFs en cada solicitud porque aumenta:

- latencia;
- consumo de CPU y disco;
- errores por documentos corruptos;
- complejidad por TIF/TIFF, OCR y anexos multiples;
- riesgo de permisos;
- costo operativo;
- variabilidad en respuestas.

La API online del agente debe consultar contexto preparado. La extraccion pesada debe ocurrir mediante indexacion previa, worker, proceso incremental o bajo demanda controlada.

Estados esperados para contexto preparado:

```text
ready
partial
empty
failed
stale
```

## Integracion con UI y flujo humano

El agente debe entregar un borrador editable al usuario.

Flujo esperado:

```text
Generar borrador
  |
  v
Usuario revisa y ajusta
  |
  v
Usuario aprueba
  |
  v
Sistema genera documento final o continua flujo existente
```

No debe existir envio automatico en fases iniciales.

Decisiones que debe tomar el usuario:

- aprobar;
- editar;
- descartar;
- solicitar regeneracion;
- pedir mas contexto;
- adjuntar soporte faltante.

## Fases recomendadas

### Fase 1: borrador con contexto parcial controlado

- Consumir API de contexto documental de solicitud en modo metadata-only o contexto preparado.
- Consumir API de contexto historico.
- Generar salida estructurada.
- No OCR avanzado.
- No envio automatico.
- No documento final automatico.
- Incluir advertencias y datos faltantes.

Restriccion adicional:

Esta fase solo debe habilitarse cuando los proveedores de contexto ya tengan contratos estables y pruebas que demuestren que no filtran paths fisicos, bytes, URLs temporales ni contenido fuera de limites.

### Fase 2: extraccion documental robusta

- PDF, DOCX y TXT.
- Fragmentos trazables.
- Resumenes.
- Hash de contenido.
- Reindexacion.
- Estados `ready`, `partial`, `failed`, `stale`.

### Fase 3: calidad, validacion y auditoria

- Validacion del borrador contra fuentes.
- Citacion interna.
- Deteccion de afirmaciones sin soporte.
- Comparacion con respuestas historicas similares.
- Bitacora de contexto usado.
- Auditoria de eventos del borrador.

### Fase 4: automatizacion controlada

- Generacion de Word/PDF.
- Plantillas institucionales.
- Flujo formal de aprobacion.
- Radicacion o envio solo despues de aprobacion humana.

## Riesgos principales

### Uso indebido del historico

Una respuesta anterior puede parecer similar pero no aplicar al caso actual. El agente debe tratar historicos como precedentes, no como verdad.

### Uso indebido de antecedentes del solicitante

Un antecedente del mismo solicitante puede corresponder a otro hecho, otro tramite, otra entidad o una situacion ya cerrada. El agente debe tratarlo como contexto de continuidad y no como prueba automatica del caso actual.

Regla:

```text
misma persona != mismos hechos
```

Solo se puede afirmar que existe relacion directa entre casos cuando el contexto estructurado lo soporte con radicado, expediente, tarea, respuesta o documento relacionado.

### Clasificacion incorrecta de tramite

`TRAMITE_DOCUMENTO` puede estar mal asignado. El agente debe advertir baja confianza cuando el historico recuperado no coincida con el contenido real de la solicitud.

### Alucinacion de acciones

El borrador no puede decir que la entidad hizo algo si el sistema solo esta redactando una propuesta.

### Contexto incompleto

Documentos no extraidos, anexos faltantes o fragmentos truncados deben bajar confianza y aparecer en `advertencias` o `datosFaltantes`.

### Responsabilidad legal

La respuesta final debe quedar bajo aprobacion humana. La IA asiste, no reemplaza la decision institucional.

## Preguntas abiertas

- Cual sera el punto de entrada principal del agente: `radicado`, `idTareaWf`, `idSolicitud` o combinacion?
- Donde vive la interfaz de revision del borrador?
- Existen plantillas institucionales versionadas para respuestas?
- Que campos del tramite son obligatorios para generar un borrador confiable?
- Que identificador maestro del solicitante debe usarse: documento, idTercero, idRemitente, correo u otro?
- Que nivel de confianza minimo permite incluir antecedentes del solicitante en el borrador?
- Se requiere persistir el texto completo del borrador o solo versiones aprobadas?
- Como se representara una edicion humana sobre un borrador generado por IA?
- Quien puede aprobar un borrador y bajo que permisos?
- La validacion contra fuentes se hara con el mismo modelo o con un paso/modelo separado?
- Se requiere firma o sello de uso de IA en auditoria interna?

## Ejemplo de salida de referencia

El siguiente ejemplo ilustra una salida esperada para una accion de tutela de salud. No es un contrato cerrado de implementacion; sirve como referencia funcional para validar trazabilidad, advertencias, fuentes y datos faltantes.

```json
{
  "contextoSolicitud": {
    "contextStatus": "ready",
    "requestId": "ctx-solic-tutela-001",
    "solicitud": {
      "radicado": "RAD-2026-EJEMPLO",
      "idTareaWf": 10245,
      "idSolicitud": 7781
    },
    "documents": [
      {
        "sourceType": "solicitud",
        "documentId": 501,
        "stableSourceId": "solicitud:IMP01:501",
        "cabinet": "IMP01",
        "fileName": "accion_tutela_salud.pdf",
        "documentType": "ACCION_TUTELA",
        "extension": ".pdf",
        "extractionStatus": "ready",
        "summary": "Accion de tutela presentada por Maria Fernanda Gomez Perez contra EPS Salud Vida por presunta vulneracion de los derechos fundamentales a la salud, vida digna y seguridad social, derivada de la negativa de autorizacion de un examen especializado y un medicamento formulados por medico tratante.",
        "fragments": [
          {
            "fragmentId": "solicitud:IMP01:501:001",
            "page": 1,
            "text": "La accionante Maria Fernanda Gomez Perez interpone accion de tutela contra EPS Salud Vida por vulneracion de sus derechos fundamentales a la salud y vida digna."
          },
          {
            "fragmentId": "solicitud:IMP01:501:002",
            "page": 1,
            "text": "El medico tratante ordeno un examen especializado y un medicamento indispensable para tratar su enfermedad."
          },
          {
            "fragmentId": "solicitud:IMP01:501:003",
            "page": 1,
            "text": "La EPS nego la autorizacion argumentando falta de disponibilidad presupuestal."
          }
        ]
      }
    ],
    "missingData": [
      "Diagnostico medico especifico.",
      "Nombre del examen especializado.",
      "Nombre del medicamento formulado.",
      "Fecha exacta de la respuesta negativa de la EPS."
    ],
    "warnings": [
      "El documento contiene datos personales sensibles y de salud; debe tratarse con reserva.",
      "No se debe afirmar informacion medica no incluida en el documento.",
      "La respuesta debe limitarse a gestionar, remitir o contestar el requerimiento; no debe sustituir criterio juridico."
    ]
  },
  "contextoHistorico": {
    "contextStatus": "ready",
    "requestId": "ctx-hist-tutela-001",
    "query": {
      "tramiteDocumento": "ACCION_TUTELA_SALUD",
      "radicado": "RAD-2026-EJEMPLO",
      "idTareaWf": 10245,
      "maxRespuestas": 1
    },
    "resumenOperativo": {
      "totalRespuestas": 1,
      "observaciones": [
        "Se encontro una respuesta institucional previa sobre tutela por negacion de servicios de salud."
      ],
      "clasificacion": {
        "tramiteDocumentoDeclarado": "ACCION_TUTELA_SALUD",
        "confianza": "alta",
        "posibleMalaClasificacion": false
      }
    },
    "respuestas": [
      {
        "idRespuestaRadicado": 88012,
        "radicado": "2025-004512",
        "radicadoRespuesta": "2025-RESP-001204",
        "tramiteDocumento": "ACCION_TUTELA_SALUD",
        "fechaRespuesta": "2025-09-16T14:30:00Z",
        "asunto": "Respuesta a accion de tutela por autorizacion de medicamento",
        "documentoPrincipal": {
          "stableSourceId": "historico:principal:88012:IMP03GESTIONTMP:71022",
          "estadoIndexacion": "ready",
          "resumen": "Respuesta institucional en la que se informa gestion prioritaria frente a tutela relacionada con autorizacion de medicamento y continuidad de tratamiento.",
          "fragmentos": [
            {
              "fragmentId": "historico:principal:88012:001",
              "page": 1,
              "text": "Se informa que la solicitud fue revisada con caracter prioritario por involucrar presuntos derechos fundamentales a la salud y vida digna."
            }
          ]
        }
      }
    ],
    "warnings": [
      "El historico sirve como referencia de estructura y tono, no como prueba del caso actual."
    ]
  },
  "borradorRespuesta": {
    "estado": "partial",
    "tituloSugerido": "Respuesta a accion de tutela por presunta vulneracion del derecho fundamental a la salud",
    "resumenSolicitud": "La senora Maria Fernanda Gomez Perez interpone accion de tutela contra EPS Salud Vida por la negativa de autorizacion de un examen especializado y un medicamento ordenados por su medico tratante.",
    "borrador": "Senor Juez Constitucional:\n\nEn atencion a la accion de tutela presentada por la senora Maria Fernanda Gomez Perez contra EPS Salud Vida, relacionada con la presunta vulneracion de sus derechos fundamentales a la salud, vida digna y seguridad social, se deja constancia de que la solicitud expone la negativa de autorizacion de un examen especializado y de un medicamento formulados por el medico tratante.\n\nDe acuerdo con el documento aportado, la accionante manifiesta que presento la orden medica ante la EPS el dia 5 de mayo de 2026 y que la autorizacion fue negada bajo el argumento de falta de disponibilidad presupuestal.\n\nCon base en la informacion disponible, esta entidad realizara la revision prioritaria de los soportes anexos, validara la orden medica, la respuesta negativa emitida por la EPS y la historia clinica aportada, con el fin de remitir o contestar oportunamente el requerimiento dentro de los terminos aplicables.\n\nLa presente respuesta se formula como borrador de apoyo y debe ser revisada por el funcionario competente antes de su radicacion o envio.\n\nCordialmente,\n\n[Nombre del funcionario]\n[Cargo]\n[Dependencia]",
    "fundamento": [
      {
        "tipo": "solicitud",
        "sourceId": "solicitud:IMP01:501",
        "fragmentId": "solicitud:IMP01:501:001",
        "uso": "Identificacion de accionante, accionado y derechos invocados."
      },
      {
        "tipo": "solicitud",
        "sourceId": "solicitud:IMP01:501",
        "fragmentId": "solicitud:IMP01:501:003",
        "uso": "Hecho central: negativa de autorizacion por parte de la EPS."
      },
      {
        "tipo": "historico",
        "sourceId": "historico:principal:88012:IMP03GESTIONTMP:71022",
        "fragmentId": "historico:principal:88012:001",
        "uso": "Referencia de tono y tratamiento prioritario en casos similares."
      }
    ],
    "advertencias": [
      "El borrador no debe enviarse sin revision humana.",
      "No se identifica en el documento el nombre del examen ni del medicamento.",
      "No se debe afirmar que la EPS vulnero derechos; solo que la accionante alega la vulneracion.",
      "El documento contiene informacion sensible de salud."
    ],
    "datosFaltantes": [
      "Nombre exacto del examen especializado.",
      "Nombre exacto del medicamento formulado.",
      "Diagnostico o condicion medica relevante.",
      "Fecha y numero de la respuesta negativa de la EPS.",
      "Funcionario o dependencia responsable de responder."
    ],
    "nivelConfianza": "media",
    "contextRequestIds": [
      "ctx-solic-tutela-001",
      "ctx-hist-tutela-001"
    ],
    "sourceCoverage": {
      "currentRequestUsed": true,
      "historicalContextUsed": true,
      "unsupportedClaims": false
    },
    "validacion": {
      "estado": "warning",
      "hallazgos": [
        {
          "tipo": "unsupported_detail",
          "mensaje": "No se puede redactar una orden o conclusion medica especifica porque faltan el nombre del examen, medicamento y diagnostico."
        },
        {
          "tipo": "legal_review_required",
          "mensaje": "Por tratarse de una accion de tutela, el borrador debe ser revisado por el area juridica o funcionario competente."
        }
      ]
    }
  }
}
```

Regla que valida el ejemplo:

```text
El agente puede redactar un borrador operativo, pero no debe concluir juridicamente que hubo vulneracion ni inventar detalles medicos que el documento no trae.
```

## Recomendacion actual

Crear el componente como carpeta y dominio separado:

```text
GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta
```

Responsabilidad:

```text
Generar borradores de respuesta usando contexto documental actual,
contexto historico de respuestas y reglas institucionales,
sin ejecutar la respuesta final automaticamente.
```

La decision mas importante se mantiene:

```text
El sistema debe generar borradores trazables, no respuestas finales automaticas.
```

Esto permite que la IA agregue valor operativo sin perder control legal, revision humana ni trazabilidad institucional.
