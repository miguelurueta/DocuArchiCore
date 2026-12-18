# Documento técnico frontend — contexto documental de solicitud

## 1. Objetivo y alcance entregado

Guía de integración del único endpoint de SCRUM-431: construir la referencia del caso actual, consultar documentos autorizados y representar su cobertura y disponibilidad. El backend entrega metadata. Esta fase no ejecuta OCR, no lee originales, no obtiene texto preparado y no registra ni ejecuta la tool prevista `get_solicitud_document_context`.

SCRUM-431 implementó backend y sus pruebas. No implementó una pantalla, ruta de navegación, componente, hook ni cliente frontend. Las decisiones de presentación, concurrencia y pruebas de navegador siguientes son requisitos de la integración futura; no acreditan una UI existente ni aceptación visual ejecutada.

Referencias: [contrato API](05-Contratos-Api.md), [funciones y rutas](04-Funciones-Resumen.md), [flujo técnico textual](Diagramas/Flujo-Tecnico-Operacion.txt) y [pruebas](07-Pruebas.md). Los JSON reproducidos se copian de la [ejecución E2E real del 18 de diciembre](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/resultado.json). Sus identificadores son fixtures históricos, no defaults de una pantalla ni garantía de autoridad vigente en otro entorno.

## 2. Operación HTTP y sesión

| Aspecto | Contrato implementado / consumo |
|---|---|
| Método y ruta | `POST /api/GestionCorrespondencia/solicitudes/contexto-documental` |
| Base URL | Reutilizar configuración y cliente HTTP autenticado del consumidor; no fijar localhost ni una URL de despliegue en componentes. |
| Cuerpo | JSON con las propiedades de la sección 3. Sin parámetros de query. |
| Request headers | `Authorization: Bearer <token de sesión>` y `Content-Type: application/json`; puede solicitarse `Accept: application/json`. No registrar tokens en evidencias. |
| Respuesta propia | `application/json`, estado HTTP efectivo fijado por el servidor y `Cache-Control: no-store`. |
| Correlación | `X-Request-Id`, `meta.RequestId` y `data.agentContext.requestId` del servidor. No se admite requestId en el body. |
| Sin autenticación | 401 contractual y `WWW-Authenticate: Bearer`. Reutilizar el flujo de sesión existente. |
| Cache | No persistir respuestas en almacenamiento del navegador o cachés compartidas. Descartar el estado transitorio al cambiar de caso, sesión o usuario. |
| Despliegue | Accesibilidad de la URL, CORS y exposición de X-Request-Id a JavaScript dependen del host. No se acredita CORS nuevo. Si el header no está expuesto, usar meta.RequestId disponible. |

Este cambio no incluye una API de polling, descarga, preparación o lectura OCR. No hay paginación pública, cursor, ordenamiento ni filtros de columnas.

## 3. Entrada y selección del origen

### 3.1 Propiedades y validaciones reales

| Propiedad JSON | Tipo | Regla |
|---|---|---|
| `radicado` | string o null | No vacío en RADICACION y WORKFLOW. En GESTION_RESPUESTA puede omitirse solo con ID positivo de respuesta. Máximo 100 caracteres sobre la cadena recibida, sin controles; se aplica Trim al consultar. Con ID debe coincidir con la fila persistida. |
| `resolutionSource` | string o null | RADICACION, WORKFLOW o GESTION_RESPUESTA. Se normaliza con Trim y mayúsculas. Omitido/vacío con ID positivo infiere GESTION_RESPUESTA. En los demás casos debe indicarse un origen válido. |
| `tipo` | string o null | Solo RADICACION admite `entrante` o `saliente`, literalmente. null permite acreditar el contexto sin fijar tipo; no elimina ambigüedades ni concede acceso. En los otros orígenes debe omitirse o ser null. |
| `idRutaWorkflow` | integer o null | 1..2147483647 si se informa. Obligatorio en WORKFLOW, prohibido en RADICACION y opcional a contrastar con persistencia en GESTION_RESPUESTA. |
| `idTareaWorkflow` | integer o null | 1..2147483647 si se informa, aunque el DTO C# sea long. Obligatorio en WORKFLOW, prohibido en RADICACION y opcional a contrastar en GESTION_RESPUESTA. No truncar valores mayores. |
| `workflowAccessMode` | string o null | Solo WORKFLOW: GESTION_RESPUESTA por defecto al omitir/null, o WORKFLOW_INBOX. Se comparan literalmente, distinguiendo mayúsculas. En los otros orígenes debe omitirse o ser null. |
| `idRespuestaRadicado` | integer o null | Opcional en los tres orígenes. Si se informa: 1..4294967295. Omitido/null no activa la lectura de respuesta adicional. No es ID de aprobación, tarea ni documento. |
| `limits` | objeto | Omitido aplica defaults; `limits: null` es inválido. Cada propiedad puede omitirse individualmente. |
| `limits.maxDocuments` | integer | 1..100; default 20. Limita salida, no inventario interno ni autorización. |
| `limits.maxFragmentsPerDocument` | integer | 1..20; default 5. Se valida y devuelve, pero aún no hay fragmentos preparados. |
| `limits.maxCharacters` | integer | 1..100000; default 20000. Se valida y devuelve; no inicia extracción. |

Estos rangos enteros son representables exactamente con number de JavaScript. Validar enteros; no enviar strings numéricos, cero, negativos ni valores redondeados. Mantener radicado como string, sin conversión a número.

Se rechazan cuerpo ausente/null, JSON mal formado, propiedades desconocidas en request/limits y cualquier query string. No enviar el formulario completo ni añadir `idSolicitud`, actor, empresa, alias, gabinete, permisos, page/pageSize o flags de administrador.

### 3.2 Matriz de construcción del request

| Contexto de pantalla | Entrada | Decisión del servidor |
|---|---|---|
| Radicación | radicado + RADICACION; tipo opcional; sin referencias/mode Workflow. | Reutiliza Radicación y acredita actor/contexto. |
| Tarea Workflow | radicado + WORKFLOW + IDs reales de ruta/tarea; modo acorde con la operación real. | Comprueba identidad, permiso, asignación y estado operativo de la tarea. |
| Respuesta con fila conocida | ID real; puede omitirse resolutionSource para inferir GESTION_RESPUESTA. | Lee la fila exacta y acredita responsable, área y empresa. |
| Respuesta sin ID | GESTION_RESPUESTA + radicado. | Busca candidatas y exige autoridad y unicidad; puede devolver 403/409. No elegir la primera fila en el cliente. |
| RA/WF con ID de respuesta adicional | Conservar origen y referencias válidas; añadir el ID real del flujo de respuesta. | Valida también responsabilidad y coherencia del gabinete/contexto. El ID no reemplaza la autorización RA/WF. |

Conservar la procedencia real del caso. No cambiar WORKFLOW por RADICACION ni eliminar el ID para eludir un rechazo. No hay bypass por rol administrador. El frontend no reconstruye el gabinete ni decide el fallback de referencias persistidas.

### 3.3 Entradas copiadas del E2E real

Radicación sin ID (`radicacion-sin-id-respuesta`, HTTP 200):

```json
{
  "radicado": "2500466700035",
  "resolutionSource": "RADICACION",
  "tipo": "entrante",
  "limits": {
    "maxDocuments": 2
  }
}
```

Workflow desde bandeja (`workflow-sin-id-respuesta`, HTTP 200 empty en esa ejecución):

```json
{
  "resolutionSource": "WORKFLOW",
  "radicado": "2600496700168",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 1150,
  "workflowAccessMode": "WORKFLOW_INBOX"
}
```

Respuesta por ID (`gestion-respuesta-con-id`, HTTP 200 partial):

```json
{
  "idRespuestaRadicado": 671
}
```

Respuesta sin ID (`gestion-respuesta-sin-id`, HTTP 200 partial):

```json
{
  "resolutionSource": "GESTION_RESPUESTA",
  "radicado": "2600466700015"
}
```

[Entradas completas](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/entradas-http.json). Los mismos IDs pueden producir otro resultado si cambian permisos o estados; no fijarlos en producción.

## 4. Salida y significado de cada bloque

### 4.1 Estructura y capitalización

Conservar nombres exactos: `success/message/data/meta/errors` en minúsculas; miembros de meta y errors en PascalCase; data.agentContext y sus campos en camelCase. Esta API usa serialización local. No transformar globalmente las claves para consumirla.

| Ruta | Tipo / significado |
|---|---|
| `success` | boolean; éxito de consulta, no disponibilidad de texto ni estado ready. |
| `message` | SOL_CTX_OK en éxito; código del catálogo en error. No es texto de presentación. |
| `data.agentContext.schemaVersion` | agent-context-v1; distinto de meta.ResponseVersion. |
| `data.agentContext.requestId` | Correlación HTTP del servidor. |
| `data.agentContext.contextRequestId` | UUID del envelope de esta invocación. No es la identidad del caso ni una clave idempotente. |
| `data.agentContext.contextStatus` | partial/empty en éxito y failed en error. Esta implementación no emite ready/stale. |
| `data.agentContext.warnings` | Array de códigos de advertencia; ver sección 5. |
| `data.agentContext.missingData` | PREPARED_CONTEXT_NOT_INTEGRATED cuando falta preparación. No solicita OCR al usuario por esta API. |
| `data.agentContext.limits.truncated` | true si inventario incompleto o salida menor que los documentos autorizados evaluados. |
| `data.agentContext.sources[]` | Referencias de los documentos devueltos con sourceType solicitud y contextRequestId común; no son URLs. |
| `data.documents[]` | Metadata autorizada y disponibilidad, sin título/nombre/MIME/URL/texto inferidos. |
| `data.sourceCoverage` | Cobertura de la evaluación; ver tabla siguiente. |
| `data.requestedLimits` | Valores efectivos, incluidos defaults. Sin cursor ni total de páginas. |
| `meta.Status` | partial/empty en éxito; rejected en 4xx y error en 500. |
| `meta.ResponseVersion` | 1.0 en éxito; null en errores actuales. |
| `meta.Total/Page/PageSize` | 0 en este endpoint. No sirven para contar documentos o paginar. |
| `meta.RetryAfterMs` | null en esta base; no define retry automático. |
| `meta.RequestId` | Correlación para usuario/soporte, aun cuando el header no sea accesible. |
| `meta.Metadata` | null en éxito; diagnóstico controlado en error. Miembros técnicos pueden ser null o faltar si no hay información. |
| `errors` | Vacío en éxito; objetos de error en fallo. En fallo data no es null: contiene un envelope failed. |

Cada documento tiene stableSourceId opaco; sourceVersion, extractionRef y summary null; availability pending; availabilityReason PREPARED_CONTEXT_NOT_INTEGRATED; fragments vacío. No convertir null en un resumen que parezca preparado. El DTO reserva `{ fragmentId: string, page: number | null, text: string }` para cada fragmento futuro; esta fase no produce elementos.

Cada source contiene sourceType, stableSourceId, sourceVersion, extractionRef, fragmentId, contextRequestId, confidence y usage. En esta base sourceType es solicitud, las tres referencias opcionales son null, confidence es baja y usage declara metadata sin texto preparado verificable. confidence no califica la calidad del documento ni la salida de un modelo.

### 4.2 Cobertura y límites

| Campo de sourceCoverage | Interpretación |
|---|---|
| `inventoryComplete` | true si las filas candidatas caben en el inventario y concuerdan con el total del listado. No acredita texto preparado ni acceso a documentos ajenos. |
| `authorizedDocumentsEvaluated` | Cantidad autorizada tras ACL sobre candidatos examinados; no total global del radicado. |
| `documentsReturned` | Cantidad incluida en documents; puede ser menor que authorizedDocumentsEvaluated por maxDocuments. |
| `documentsWithFragments` | 0 en esta base. |
| `unpreparedDocuments` | Cantidad autorizada evaluada sin preparación; puede superar documentsReturned. |

El servidor consulta hasta 201 candidatos, evalúa como máximo 200 y detecta inventario incompleto. Aumentar maxDocuments hasta 100 amplía solo la salida autorizada; no supera el inventario interno ni recupera una página siguiente. No calcular porcentajes de cobertura global con estos valores.

### 4.3 Body completo real de éxito

HTTP 200 del caso gestion-respuesta-con-id. Copiado de [salidas-http.json](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/salidas-http.json), conservando nulls y campos:

```json
{
  "success": true,
  "message": "SOL_CTX_OK",
  "data": {
    "agentContext": {
      "schemaVersion": "agent-context-v1",
      "requestId": "0HNQSOTDDEE3R:0000000C",
      "contextRequestId": "9de7551f-5c30-439c-b1ec-047201048c4e",
      "contextStatus": "partial",
      "warnings": [],
      "missingData": [
        "PREPARED_CONTEXT_NOT_INTEGRATED"
      ],
      "limits": {
        "truncated": false
      },
      "sources": [
        {
          "sourceType": "solicitud",
          "stableSourceId": "5ac23d0ead1806865d711708cedb029cd15f3c38da768ca1dec938226ba2d197",
          "sourceVersion": null,
          "extractionRef": null,
          "fragmentId": null,
          "contextRequestId": "9de7551f-5c30-439c-b1ec-047201048c4e",
          "confidence": "baja",
          "usage": "Metadata de la solicitud actual; sin texto preparado verificable."
        }
      ]
    },
    "documents": [
      {
        "stableSourceId": "5ac23d0ead1806865d711708cedb029cd15f3c38da768ca1dec938226ba2d197",
        "sourceVersion": null,
        "extractionRef": null,
        "availability": "pending",
        "availabilityReason": "PREPARED_CONTEXT_NOT_INTEGRATED",
        "summary": null,
        "fragments": []
      }
    ],
    "sourceCoverage": {
      "inventoryComplete": true,
      "authorizedDocumentsEvaluated": 1,
      "documentsReturned": 1,
      "documentsWithFragments": 0,
      "unpreparedDocuments": 1
    },
    "requestedLimits": {
      "maxDocuments": 20,
      "maxFragmentsPerDocument": 5,
      "maxCharacters": 20000
    }
  },
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "partial",
    "RequestId": "0HNQSOTDDEE3R:0000000C",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

En el caso RA anterior se observó inventoryComplete=true, authorizedDocumentsEvaluated=19, documentsReturned=2, unpreparedDocuments=19, truncated=true y DOCUMENT_OUTPUT_LIMIT_REACHED. Son dos referencias de 19 autorizadas evaluadas; no dos documentos totales ni texto extraído de esos 19.

## 5. Estados y presentación de la futura UI

Los estados visuales siguientes son requisitos de integración, no valores adicionales del contrato HTTP.

| Condición | Comportamiento requerido |
|---|---|
| Sin referencia suficiente | No enviar todavía; solicitar selección del caso/tarea según el flujo real. |
| Consulta en curso | Mostrar carga; bloquear duplicados de la misma intención. No presentar datos del caso anterior como resultado del nuevo. |
| 200/success=true/partial | Mostrar contexto parcial y referencias disponibles. Explicar preparación pendiente; no afirmar lectura documental ni fundamentar una redacción automática con fragmentos inexistentes. |
| partial, documents vacío, inventario incompleto | Mostrar evaluación incompleta; no “no hay documentos”. |
| 200/success=true/empty | Informar ausencia de documentos autorizados en el inventario completo evaluado; no ausencia de documentos en la base. |
| DOCUMENT_OUTPUT_LIMIT_REACHED | Advertir que se alcanzó el límite de salida. Puede ofrecerse una nueva consulta explícita con maxDocuments mayor, hasta 100. |
| DOCUMENT_INVENTORY_LIMIT_REACHED | Advertir inventario incompleto. No ofrecer páginas inexistentes ni prometer resolverlo ampliando maxDocuments. |
| PREPARED_CONTEXT_NOT_INTEGRATED | Informar que la fase no entrega texto preparado. No lanzar OCR ni polling automático. |
| Respuesta fallida | Descartar resultados anteriores para la consulta vigente; mostrar mensaje funcional y correlación. |
| Cancelación/respuesta de selección anterior | Ignorar su resultado; no reemplazar el caso actual ni fabricar HTTP 499. |

Carga, resultados y errores deben ser accesibles conforme a los componentes existentes del consumidor: estado anunciable y foco conservado al actualizar. Esto requiere validación en navegador; las pruebas backend no acreditan accesibilidad o aceptación visual.

## 6. Errores y recuperación

### 6.1 Catálogo de códigos públicos

Fuente real: SolicitudDocumentalErrorCatalog.ResolverErrorSolicitud, declarado dentro de SolicitudDocumentalContextErrorResponseFactory.cs. No existe un archivo independiente de catálogo. Los GD conservan el código del resolutor/listado reutilizado.

| HTTP | errors[].Code / message | Causa y actuación frontend |
|---|---|---|
| 400 | SOL_CTX_INVALID_REQUEST; GD_DOCUMENT_CONTEXT_INVALID_REQUEST; GD_DOCUMENT_CONTEXT_SOURCE_INVALID | Binding/JSON, query, referencias, origen o límites inválidos. Corregir entrada; no reenviar el mismo body automáticamente. |
| 401 | SOL_CTX_UNAUTHORIZED | Autenticación no acreditada. Aplicar sesión existente sin bucles de renovación/repetición. |
| 403 | SOL_CTX_FORBIDDEN; GD_DOCUMENT_CONTEXT_FORBIDDEN | Claims, permiso, responsabilidad/asignación, empresa/área, gabinete/ACL o revocación no acreditados. No cambiar actor/origen para eludirlo. |
| 404 | SOL_CTX_NOT_FOUND; GD_DOCUMENT_CONTEXT_NOT_FOUND | No hay contexto resoluble con esas referencias. Revisar selección; no convertir a empty. |
| 409 | SOL_CTX_AMBIGUOUS; SOL_CTX_REFERENCE_CONFLICT; GD_DOCUMENT_CONTEXT_AMBIGUOUS; GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH | Ambigüedad/discordancia, incluidas revalidaciones. Conciliar selección; no elegir primera fila ni inventar IDs. |
| 500 | GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID | Configuración documental no acreditada. Mensaje seguro y correlación a soporte. |
| 500 | GD_LISTA_DOCUMENTOS_QUERY_ERROR | Falló lectura del listado. No tratar como inventario vacío. |
| 500 | SOL_CTX_READ_FAILED | Fallo no descrito por los casos anteriores; normaliza también códigos desconocidos. Usar diagnóstico seguro disponible y correlación. |

Decidir por HTTP, success y Code, no por palabras del mensaje de un proveedor. En esta API message es un código; mostrar errors[].UserMessage. Cada AppError contiene Type, Code, Message, UserMessage y Field. Type es Validation en 4xx y Technical en 500; Field permanece null en los errores actuales, por lo que no hay un mapa de validaciones por campo que el cliente deba suponer.

La autenticación se resuelve antes de MVC; query/binding se rechazan en la frontera y el servicio comprueba claims comunes antes de sus reglas de referencias. La UI no debe exigir un 400 por su propia validación cuando el servidor ha respondido antes con 401/403. El [flujo técnico](Diagramas/Flujo-Tecnico-Operacion.txt) conserva el orden completo y los cortocircuitos reales.

### 6.2 Body completo de error real

HTTP 409 de respuesta-radicado-discordante: ID 671 y radicado diferente. El error incluye data.agentContext.contextStatus=failed y documentos vacíos, no data=null:

```json
{
  "success": false,
  "message": "SOL_CTX_REFERENCE_CONFLICT",
  "data": {
    "agentContext": {
      "schemaVersion": "agent-context-v1",
      "requestId": "0HNQSOTDDEE3R:0000000E",
      "contextRequestId": "4f22e2dc-bbce-4cc5-8efb-18568c576be0",
      "contextStatus": "failed",
      "warnings": [],
      "missingData": [],
      "limits": {
        "truncated": false
      },
      "sources": []
    },
    "documents": [],
    "sourceCoverage": {
      "inventoryComplete": false,
      "authorizedDocumentsEvaluated": 0,
      "documentsReturned": 0,
      "documentsWithFragments": 0,
      "unpreparedDocuments": 0
    },
    "requestedLimits": {
      "maxDocuments": 20,
      "maxFragmentsPerDocument": 5,
      "maxCharacters": 20000
    }
  },
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "rejected",
    "RequestId": "0HNQSOTDDEE3R:0000000E",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "context",
      "Operation": "ResolverContextoDocumental",
      "TechnicalCode": null,
      "TechnicalDetail": null
    }
  },
  "errors": [
    {
      "Type": "Validation",
      "Code": "SOL_CTX_REFERENCE_CONFLICT",
      "Message": "Las referencias no identifican un contexto único y coherente.",
      "UserMessage": "Las referencias no identifican un contexto único y coherente.",
      "Field": null
    }
  ]
}
```

### 6.3 Diagnóstico seguro, correlación y reintentos

meta.Metadata puede incluir Stage, Operation, TechnicalCode, TechnicalDetail y SecondaryFailureCount cuando existe fallo secundario registrado. Los datos desconocidos permanecen null; no rellenarlos con el código genérico como supuesta causa.

Mostrar UserMessage y permitir copiar requestId. El diagnóstico público seguro permanece en Network también en Production; un panel de soporte puede exponer esos campos si se implementa. No hay logging frontend automático en Console. No registrar tokens, claims completos, respuestas documentales o datos de sesión en telemetría. No renderizar mensajes/diagnóstico como HTML.

No hay contrato de retry automático. No realizar reintentos ciegos de 403/409/500. Una consulta posterior a una corrección debe usar referencias y autoridad vigentes. Es lectura y no requiere idempotency-key; contextRequestId es nuevo por respuesta y no deduplica envíos.

Errores de red, timeout de navegador, bloqueo CORS o body no JSON de un proxy son fallos de transporte, distintos del sobre contractual. Conservar HTTP si está disponible y usar un mensaje local controlado. No mostrar el body crudo/HTML ni inventar Code, TechnicalCode, requestId o un estado HTTP ausente.

## 7. Seguridad y autoridad

| Origen | Comprobación en servidor | Obligación del cliente |
|---|---|---|
| Todos | Bearer; claims únicos usuarioid/defaulalias/IdUsuarioDa; gabinete visible, ACL documental y revalidación antes de entregar datos/conteos. | Usar sesión vigente; aceptar 403 incluso con control visual habilitado. No enviar claims en body. |
| RADICACION | Contexto y radicador acreditados por el resolutor reutilizado. | Referencia/tipo del flujo real; no decidir gabinete. |
| WORKFLOW | login/defaulaliaswf; identidad, permiso, asignación y estado operativo de tarea según modo. | IDs de ruta/tarea reales; mode no es una bandera de privilegio. |
| GESTION_RESPUESTA o ID adicional | ra.gestion.respuesta, emp, identidad Gestión habilitada, empresa/área y responsable ID_REMIT_DEST_INT; coherencia de referencias persistidas. | ID real opcional o radicado. No confundir con aprobación/tarea ni sustituir autoridad por permiso de administración. |

stableSourceId es opaco para relacionar referencias; no es credencial, URL de descarga o autorización para otro endpoint. El cliente no reconstruye accesos a partir de hashes ni accede a tablas. La fuente adicional del backend es ra_respuesta_radicado; RA/WF, listado y ACL existentes se reutilizan. No se exige nueva tabla ni se persiste texto extraído en esta consulta.

## 8. Responsabilidades de integración y concurrencia

Reutilizar el cliente HTTP y los mecanismos de sesión/errores existentes del frontend que adopte la API. Separar construcción del request, transporte y proyección del estado visual. Son responsabilidades de diseño: no se inventan archivos, hooks o componentes ya implementados.

```text
Seleccionar caso/tarea vigente
  -> Construir solo propiedades públicas
  -> Validar combinación de origen, enteros y límites
  -> Cancelar o invalidar consulta de la selección anterior
  -> POST autenticado sin query
  -> Recibir HTTP + JSON y conservar RequestId disponible
     -> transporte abortado/obsoleto: ignorar para la nueva selección
     -> HTTP fallido o success=false: error, nunca empty
     -> contrato desconocido/incoherente: error local de integración
     -> 200/success=true: contextStatus + cobertura + warnings
        -> partial: referencias autorizadas, preparación pendiente
        -> empty: inventario completo sin documentos autorizados
  -> Aplicar solo si selección y sesión siguen siendo las mismas
```

Una consulta transitoria debe distinguir sesión/usuario, origen, radicado, tipo, IDs de ruta/tarea/respuesta, mode y límites. No usar contextRequestId como clave previa al envío. Si el cliente permite aborto, propagarlo; si no puede garantizarse, descartar respuestas fuera de orden con una identidad local de la consulta vigente. No mezclar esa identidad con requestId del servidor.

Invalidar resultados al cambiar caso, origen, tarea, ID, sesión o límites. Una consulta vieja no puede volver a mostrar documentos de otro caso. “Consultar nuevamente” produce una nueva evaluación autorizada, sin prometer preparación textual. No crear un ready frontend para este backend; una fase posterior debe revisar contrato/consumidores/pruebas antes de habilitar texto preparado.

## 9. Criterios de aceptación de la futura UI

Esta matriz define pruebas pendientes del consumidor. No son pruebas de navegador ejecutadas en SCRUM-431.

| ID | Entrada/condición | Resultado verificable |
|---|---|---|
| FE-01 | RA con ID omitido y luego null | Conserva origen/referencias; no exige crear un ID. |
| FE-02 | Workflow con ruta/tarea/mode | Body correcto sin campos RA indebidos; no trunca tarea >2147483647. |
| FE-03 | Respuesta por ID / por radicado sin ID | Admite inferencia con ID y envía GESTION_RESPUESTA sin ID; no confunde IDs ni elige fila ambigua. |
| FE-04 | Rangos inválidos, limits null, propiedad extra | Validación local cuando sea posible y tratamiento del 400 backend sin cambiar el contrato. |
| FE-05 | partial con documentos | Referencias disponibles y preparación pendiente; no habilita redacción fundamentada en fragmentos inexistentes. |
| FE-06 | partial sin documentos, inventario incompleto | Evaluación incompleta, no ausencia documental global. |
| FE-07 | empty e inventario completo | Mensaje limitado a documentos autorizados del inventario evaluado. |
| FE-08 | 19 autorizados/2 devueltos/truncated | Conteos y warning correctos; no usa meta.Total=0 ni inventa paginación. |
| FE-09 | 400/401/403/404/409/500 | UserMessage y correlación disponibles; ningún fallo se convierte en empty ni se reintenta ciegamente. |
| FE-10 | Diagnóstico técnico null / disponible | No inventa causa; permite inspección segura sin volcar credenciales/cuerpos a Console. |
| FE-11 | Cambio de selección, respuestas invertidas | Solo aplica respuesta de selección/consulta/sesión vigente. |
| FE-12 | Cancelación, red caída, proxy no JSON | Estado de transporte controlado, sin HTTP/código backend inventados. |
| FE-13 | Sesión expirada, usuario cambiado, permiso revocado | Retira datos transitorios previos y respeta 401/403 del servidor. |
| FE-14 | Teclado/lector de pantalla | Carga, partial, empty y error anunciados; foco conservado. Requiere navegador. |

Las pruebas unitarias de cliente pueden usar fixtures para estados/concurrencia, identificándolos como dobles. La aceptación E2E de UI requiere navegador, API real, login válido, datos existentes autorizados y captura sanitizada de entradas/salidas. Un fixture no acredita E2E ni garantiza reproducir un 403/500 con datos reales.

## 10. Evidencia y trazabilidad

### 10.1 Qué se verificó realmente

| Evidencia | Alcance |
|---|---|
| [11 intercambios E2E reales](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/resultado.json) | API completa Production, login real, sin mocks/base clonada. Observó 200 partial/empty, 400, 401, 404 y 409. No acredita UI ni todos los errores del catálogo con datos reales. |
| [Entradas](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/entradas-http.json) / [salidas](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/salidas-http.json) | Requests/responses históricos completos, incluidos los reproducidos aquí y Workflow empty. |
| [Tablas antes](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/tablas-antes.json) / [después](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/tablas-despues.json) | Snapshots seleccionados de negocio sin cambios; no auditoría global ni ausencia de efectos normales del login. |
| [132 pruebas locales](Evidencias/Continuacion-Final/resultado.json) | Contrato/HTTP Production con persistencia doblada, composición y regresión. Incluye 403/500, sanitización, causa, correlación, límites y revocación. No son E2E de navegador. |
| [CI remoto](10-Integracion-Continua.md) | Compilación/reconstrucción y perfiles del manifiesto; no atribuye el login E2E local a GitHub Actions. |

No se ejecutó una nueva ronda E2E por ampliar este documento. Se contrastaron código y payloads conservados; la ampliación documental se valida localmente según DOC-01..08. La integración y aceptación visual de UI continúan pendientes.

### 10.2 Clases, métodos y rutas reales

Las rutas son relativas al repositorio indicado. [Inventario de firmas](04-Funciones.md) y [resumen](04-Funciones-Resumen.md) contienen el detalle completo.

| Repo | Ruta real | Miembro / responsabilidad |
|---|---|---|
| DocuArchi.Api | Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs | ConsultarContextoDocumentalSolicitudAsync: POST, servicio y resultado. |
| DocuArchi.Api | Infrastructure/GestionCorrespondencia/GestionSolicitud/AgentContext/FronteraHttpSolicitudDocumental.cs | Callbacks de recurso/acción/excepción; CrearResultadoSolicitud fija HTTP y casing local. |
| DocuArchi.Api | Infrastructure/GestionCorrespondencia/GestionSolicitud/AgentContext/ResultadoAutorizacionSolicitudDocumental.cs | HandleAsync: 401/403 propios de esta API. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRequestDto.cs | Request y rechazo de miembros desconocidos. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextLimitsDto.cs | Límites/defaults y propiedades desconocidas. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextResponseDto.cs | data, requestedLimits y SolicitudSourceCoverageDto. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextDto.cs | Metadata documental, disponibilidad y nulls. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentFragmentDto.cs | Forma reservada del fragmento futuro. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/AgentContextEnvelope.cs | Envelope, limits y sources compartidos. |
| MiApp.DTOs | DTOs/Utilidades/AppResponses.cs; DTOs/Errors/AppError.cs | Sobre y capitalización de meta/errors. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs | ConsultarContextoSolicitudAsync, EsSolicitudValida, ResolverRespuestaAutorizadaAsync, ResolverGabineteRespuestaAsync: reglas/estados/cobertura. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextErrorResponseFactory.cs | ResolverErrorSolicitud, CrearErrorSolicitud, ObtenerEstadoHttpSolicitud. |
| MiApp.Services | Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs | WorkflowDocumentAccessModeCatalog.IsSupported: valores exactos. |
| MiApp.Repository | Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRepository.cs | ConsultarContextosRespuestaAsync: fuente ra_respuesta_radicado y candidatas ambiguas. |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/SolicitudDocumentalContextHttpTests.cs | HTTP, límites, estados, autoridad, sanitización, causas y revocación. |
| DocuArchiCore | Tools/e2e-agent/run-scrum431-existing-data.cjs | Runner real que reutiliza autenticación/HTTP/SQL existentes; no automatiza una UI. |

Commits contrastados: API `3c3ab157dbfb39736f8a01b08bd9dc1f5a34f813`, DTOs `77d66d1559bac087c4544ee1e71bb3c6146c0219`, Services `d46f8481e89e9206aae79fe17348304539d7068c`, Repository `07acd0c6d8b3bf03be514858ae0527d5525f41aa`. [Evidencia de integración](Evidencias/CI/resultado.json). Esta ampliación no cambia contrato ni código productivo.
