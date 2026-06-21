# Integracion transversal de AgentContext para respuestas IA

Estado: lineamiento arquitectonico transversal, previo a implementacion.

## Proposito

Definir las reglas de integracion entre los componentes de contexto y el agente redactor:

```text
SolicitudDocumentalContext
  -> evidencia factual del caso actual

RespuestaHistoricalContext
  -> memoria institucional y patrones de respuesta

SolicitanteRelatedContext
  -> antecedentes asociados al mismo solicitante

AgenteRedactorRespuesta
  -> orquestador que genera borradores trazables con revision humana
```

La frontera arquitectonica principal se mantiene: los componentes de contexto entregan evidencia estructurada; el agente consume esa evidencia y genera un borrador revisable. Ningun proveedor de contexto debe redactar respuestas, modificar estados, radicar, enviar comunicaciones ni tomar decisiones juridicas.

## Orden de implementacion recomendado

```text
1. Normalizar contratos transversales de AgentContext.
2. Implementar SolicitudDocumentalContext como fuente factual primaria.
3. Implementar RespuestaHistoricalContext como memoria institucional.
4. Implementar SolicitanteRelatedContext con gobierno de identidad.
5. Implementar auditoria y validacion de fuentes.
6. Implementar AgenteRedactorRespuesta.
```

El agente redactor debe ser el ultimo componente en habilitarse. Si los proveedores de contexto no son estables, el agente tendera a compensar con conocimiento general, lo que aumenta el riesgo de alucinacion.

## Contrato transversal obligatorio

Todo proveedor de contexto para tool-calling debe retornar un envelope comun:

```json
{
  "schemaVersion": "solicitud-context-v1",
  "requestId": "ctx-...",
  "contextStatus": "ready|partial|empty|stale|failed",
  "warnings": [],
  "missingData": [],
  "limits": {
    "truncated": false
  },
  "sources": []
}
```

Campos obligatorios:

- `schemaVersion`: version del contrato de salida.
- `requestId`: identificador de la llamada de contexto.
- `contextStatus`: estado normalizado del proveedor.
- `warnings`: advertencias operativas, juridicas, de privacidad o de calidad.
- `missingData`: datos faltantes que limitan el uso del contexto.
- `limits`: limites aplicados y estado de truncamiento.
- `sources`: referencias trazables cuando el proveedor entregue evidencia fragmentada.

Regla:

Las colecciones deben retornar arrays vacios, no `null`.

## Estados normalizados

Los proveedores de contexto deben usar exclusivamente:

```text
ready
partial
empty
stale
failed
```

Significado:

- `ready`: contexto suficiente y vigente.
- `partial`: contexto util, pero incompleto, truncado o con advertencias.
- `empty`: no se encontraron resultados.
- `stale`: existe contexto, pero puede estar desactualizado frente a la fuente.
- `failed`: error tecnico o funcional impide entregar contexto confiable.

El agente redactor traduce esos estados a sus estados operativos:

```text
draft
partial
insufficient_context
failed
```

## SourceRef comun

Todas las fuentes citables deben poder expresarse con un `SourceRef` comun:

```json
{
  "sourceType": "solicitud|historico|solicitante|plantilla|politica|general",
  "stableSourceId": "solicitud:IMP01:501",
  "fragmentId": "solicitud:IMP01:501:001",
  "contextRequestId": "ctx-solic-001",
  "confidence": "alta|media|baja",
  "usage": "Hecho central usado para redactar el borrador."
}
```

Reglas:

- `stableSourceId` debe ser deterministico.
- `fragmentId` debe ser deterministico cuando exista fragmentacion.
- `contextRequestId` permite reconstruir que respuesta de contexto consulto el agente.
- `confidence` es obligatorio para fuentes historicas y de solicitante.
- `usage` debe explicar como se uso la fuente.

## Resolucion de fuentes para validacion

La validacion `validate_response_against_context` no debe depender solo de texto en memoria. Debe poder resolver una fuente por:

```text
contextRequestId + sourceType + stableSourceId + fragmentId
```

Si el fragmento ya no puede resolverse, la validacion debe devolver un hallazgo:

```text
source_not_found
```

Si el contexto fue truncado, debe devolver:

```text
truncated_context
```

## Tenant y defaultDbAlias

Todos los componentes observan `defaultDbAlias`, pero la persistencia debe hacerlo parte de la identidad logica cuando aplique.

Recomendacion obligatoria para implementacion:

- agregar `default_db_alias` o `tenant_key` en tablas indice y de auditoria;
- incluirlo en claves unicas de contexto y fuente;
- incluirlo en busquedas por `context_key`, `stable_source_id`, `solicitante_key`, `case_key`, `execution_id` y `draft_key` cuando el dato pueda repetirse entre tenants;
- no confiar en `radicado`, `idDocumento` o `gabinete` como identidad global.

Ejemplos:

```sql
UNIQUE KEY ux_context_tenant_key (default_db_alias, context_key)
UNIQUE KEY ux_source_tenant_stable (default_db_alias, stable_source_id)
```

## Endpoints canonicos

Endpoints oficiales para tool-calling:

```text
POST api/GestionCorrespondencia/solicitudes/contexto-documental
POST api/GestionCorrespondencia/respuestas/contexto-historico
POST api/GestionCorrespondencia/solicitantes/contexto-relacionado
POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador
```

El endpoint historico canonico es:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

La ruta `contexto-agente` queda descartada para evitar ambiguedad, porque el componente historico no es el agente.

## Prioridad de fuentes del agente

El agente redactor debe respetar esta prioridad:

```text
1. Evidencia de la solicitud actual
2. Metadata actual del tramite
3. Antecedentes directos del mismo solicitante
4. Contexto historico institucional por similitud/tramite
5. Normas, plantillas o politicas internas
6. Conocimiento general de IA
```

Reglas:

- La solicitud actual es la unica fuente factual primaria del caso.
- El historico aporta estructura, tono y patrones institucionales; no prueba hechos actuales.
- El contexto del solicitante aporta continuidad; no prueba identidad de hechos.
- El conocimiento general nunca debe completar datos faltantes del expediente.

## Reglas anti-alucinacion

El agente no debe:

- concluir juridicamente que hubo vulneracion, incumplimiento o responsabilidad;
- afirmar acciones que el sistema no ejecuto;
- inventar fechas, medicamentos, diagnosticos, anexos, funcionarios o decisiones;
- convertir antecedentes historicos en hechos del caso actual;
- convertir `misma persona` en `mismos hechos`;
- redactar respuesta final oficial sin revision humana.

## Gobierno de privacidad

Campos sensibles:

- `draft_text`.
- `summary_text`.
- `fragment_text`.
- `metadata_json`.
- `sources_json`.
- identificadores del solicitante.
- datos de salud, tutelas, historia clinica o medicamentos.

Reglas:

- No guardar bytes, paths fisicos ni URLs temporales.
- No guardar secretos, tokens, passwords ni connection strings.
- No guardar documento/correo/direccion completos cuando un hash sea suficiente.
- Definir sal/pepper de hashing fuera de base de datos.
- Definir politica de retencion para borradores y fragmentos.
- Evitar guardar prompts completos cuando contengan datos personales.

## Prefijos de persistencia

Prefijos definidos:

```text
ra_contex_solic_*
  -> contexto documental de la solicitud actual

ra_context_history_*
  -> contexto historico de respuestas

ra_context_solicitante_*
  -> contexto relacionado del solicitante

ra_agent_*
  -> configuracion, ejecucion, auditoria y borradores del agente
```

Nota:

`ra_contex_solic_*` parece un prefijo abreviado o con typo frente a `ra_context_*`. Si no hay implementacion productiva, se recomienda migrar antes de crear tablas a `ra_context_solic_*`. Si ya existe dependencia, mantenerlo como prefijo heredado documentado y no mezclar ambos nombres.

## Criterios de listo para implementacion

Antes de escribir codigo del agente redactor debe existir:

- contrato transversal con `schemaVersion`, `requestId`, `contextStatus`, `warnings`, `missingData`, `limits` y `sources`;
- `SourceRef` comun;
- endpoints canonicos cerrados;
- estados normalizados;
- tenant/defaultDbAlias definido en persistencia;
- politica de privacidad y retencion;
- pruebas E2E de cada proveedor de contexto;
- validacion de borrador contra fuentes resolubles.

## Riesgos si no se normaliza

- colisiones entre tenants o gabinetes;
- fuentes imposibles de revalidar;
- historico usado como prueba del caso actual;
- antecedentes del solicitante usados como duplicidad automatica;
- borradores con afirmaciones sin soporte;
- auditoria incompleta del uso de IA;
- dificultad para evolucionar contratos sin romper al agente.
