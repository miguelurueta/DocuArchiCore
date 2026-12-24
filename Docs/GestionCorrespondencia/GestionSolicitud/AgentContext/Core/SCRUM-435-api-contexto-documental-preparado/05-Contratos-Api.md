# Contrato HTTP preparado

POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Content-Type application/json; Authorization Bearer del login normal. Sin query parameters. Respuesta AppResponses<SolicitudDocumentalContextResponseDto>, Cache-Control:no-store y X-Request-Id. Se conserva la capitalización existente de meta/errors y los JsonPropertyName de data.

| Parámetro JSON | Regla funcional |
|---|---|
| resolutionSource | RADICACION,WORKFLOW,GESTION_RESPUESTA tras trim/upper. Ausente más idRespuestaRadicado positivo infiere GESTION_RESPUESTA. |
| radicado | Hasta100 sin controles. Requerido salvo resolución de respuesta por ID. Se contrasta con persistencia y pertenencia. |
| tipo | RADICACION: null,entrante,saliente; en los demás null. |
| idRutaWorkflow/idTareaWorkflow | WORKFLOW exige ambos positivos, tarea hasta int.MaxValue. RADICACION no los admite. Respuesta admite WF explícito coherente; par incompleto se rechaza409. |
| workflowAccessMode | WORKFLOW admite null o catálogo existente; null usa GESTION_RESPUESTA. RADICACION/Respuesta exige null. No es un permiso concedido desde JSON. |
| idRespuestaRadicado | Opcional; positivo hasta uint.MaxValue. Si aparece se verifica la respuesta, incluso en otros orígenes. |
| incluirFragmentos | bool, defecto true; false omite lector de texto y devuelve fragments=[], manteniendo metadata/procedencia. |
| incluirResumen | bool, defecto true; reservado. summary permanece null en ambos valores por ausencia de productor de resumen. |
| incluirUrlsTemporales | bool, defecto false; true se rechaza400. |
| limits.maxDocuments | 1..100, defecto20. |
| limits.maxFragmentsPerDocument | 1..20, defecto5. |
| limits.maxCharacters | 1..100000 unidades UTF-16, defecto20000; presupuesto global. |

El DTO rechaza miembros desconocidos. limits:null y combinaciones inválidas producen400. Claims faltantes/ambiguos se rechazan antes de la validación funcional del body; query/binding son cortocircuitos MVC previos. Alias, scope, usuario, gabinete y permisos se resuelven en servidor.

## Entrada real ejecutada

```json
{
  "resolutionSource": "WORKFLOW",
  "radicado": "2300466700003",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 832,
  "limits": {
    "maxDocuments": 20,
    "maxFragmentsPerDocument": 20,
    "maxCharacters": 100000
  }
}
```

[Entrada y salida reales completas, copia publicable](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/ocr-multipagina/http-prepared-default.json). El texto documental se oculta explícitamente en la copia versionable; los originales privados y su oráculo SHA256 están enlazados en [pruebas](07-Pruebas.md). No se presenta un ejemplo supuesto como E2E.

## Salida

data.schemaVersion=solicitud-document-context-v2. data.agentContext.schemaVersion=agent-context-v1 y meta.ResponseVersion=1.0 conservados. AgentContext mantiene requestId,contextRequestId único por consulta,contextStatus,warnings,missingData,limits.truncated,sources. documents[] contiene stableSourceId,sourceVersion,extractionRef,availability,availabilityReason,summary:null,fragments[]. Cada fragmento tiene fragmentId,sourceFileRef (ID del archivo del manifiesto en cadena),page (positivo o null) y text limitado. Sources enlaza fragmentId/stableSourceId/versión/extracción/contextRequestId; no se devuelve nombre/ruta física ni bytes.

sourceCoverage.documentsFound=authorizedDocumentsEvaluated. Los nueve documentsReady/Pending/Processing/Paused/Excluded/Partial/Failed/Unsupported/Stale son exclusivos y suman documentsFound. Se calculan sobre todos los IDs autorizados del inventario observado, aunque excedan maxDocuments. documentsReturned y documentsWithFragments describen la salida. inventoryComplete exige total/listado coherentes y límite de inventario200. unpreparedDocuments conserva su semántica conservadora de lectura: total autorizado menos documentos seleccionados con preparación acreditada; no es un censo global de jobs pendientes.

Un límite de salida puede convertir la disponibilidad retornada a partial/output_limit, sin cambiar el contador ready de la fuente. La lectura textual vacía puede ajustar su disponibilidad a failed/common_text_empty. Se omiten controles no imprimibles salvo CR/LF/tab; Rune evita dividir Unicode. Presupuesto adicional4000 tokens estimados (ceil(runas/4) por fragmento), sin garantizar tokenización de un modelo.

## HTTP y errores

| HTTP | Código público / origen |
|---|---|
| 200 | success=true,SOL_CTX_OK; contextStatus ready,partial,empty,failed,stale según agregación. |
| 400 | SOL_CTX_INVALID_REQUEST y códigos GD de request/source inválidos; frontera MVC o validación de metadata. |
| 401 | SOL_CTX_UNAUTHORIZED; challenge del handler o identidad no autenticada. |
| 403 | SOL_CTX_FORBIDDEN,GD_DOCUMENT_CONTEXT_FORBIDDEN; claims, pertenencia o ACL no acreditados. |
| 404 | SOL_CTX_NOT_FOUND,GD_DOCUMENT_CONTEXT_NOT_FOUND; referencia no resoluble. |
| 409 | SOL_CTX_AMBIGUOUS,SOL_CTX_REFERENCE_CONFLICT y GD de ambigüedad/discordancia; cambios de revisión/inventario/Sello se traducen a SOL_CTX_REFERENCE_CONFLICT. |
| 500 | SOL_CTX_READ_FAILED,GD_LISTA_DOCUMENTOS_QUERY_ERROR,GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID; fallo operativo, referencia común rota o configuración. |

El catálogo real es SolicitudDocumentalErrorCatalog.ResolverErrorSolicitud en SolicitudDocumentalContextErrorResponseFactory.cs. CrearErrorSolicitud conserva causa privada y publica Code/UserMessage/message,meta.RequestId y meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail controlados. En prepared-read la operación es ConsultarContextoPreparadoSolicitud; causas anteriores conservan su etapa. Causa desconocida no inventa TechnicalCode. SecondaryFailureCount distingue fallos secundarios cuando existen. Nunca se publica el texto libre del proveedor.

Rechazo real por solicitar URL temporal:

```json
{
  "http": 400,
  "message": "SOL_CTX_INVALID_REQUEST",
  "errors": [
    {
      "Type": "Validation",
      "Code": "SOL_CTX_INVALID_REQUEST",
      "Message": "Revise las referencias y los límites del contexto solicitado.",
      "UserMessage": "Revise las referencias y los límites del contexto solicitado.",
      "Field": null
    }
  ],
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "rejected",
    "RequestId": "0HNR17S0699CT:00000001",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "validate",
      "Operation": "ValidarConsultaDocumental",
      "TechnicalCode": null,
      "TechnicalDetail": null
    }
  }
}
```

La cancelación del cliente se propaga; no se promete un sobre serializado tras desconexión. OnExceptionAsync solo sustituye excepciones MVC cuando la respuesta está disponible y no convierte cancelación requerida. JsonResult se serializa después del retorno del Controller. [OpenAPI real](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/ocr-multipagina/openapi-operation.json).
