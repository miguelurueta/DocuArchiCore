# Integración frontend de SCRUM-453

Maqueta posterior para revisar esta administración: [HTML navegable](Maqueta/administrador-ocr-almacenamiento.html), [fuente React y decisiones](Maqueta/README.md). Reutiliza cinco componentes del frontend existente con datos sintéticos y backend simulado; no es una pantalla instalada ni consumo real de estas APIs.

## 1. Objetivo frontend

Integrar administración de procesamiento y consulta de texto extraído sin leer backend. La fase entrega APIs; no entrega pantallas React. Mantener URL/proxy/JWT de la aplicación existente. Los contratos completos por las once rutas, headers, flags, validaciones, errores y JSON están en [05-Contratos-Api](05-Contratos-Api.md); el diccionario de todos los campos está en [Contratos/Diccionario-De-Campos](Contratos/Diccionario-De-Campos.md).

## 2. Alcance funcional para UI

Vista administrativa: política base/gabinete, pausa, listado/detalle de intenciones, retry, backfill y progreso/reanudación. Vista documental: disponibilidad y fragmentos por documento, resultados de búsqueda por gabinete. Abrir original mediante visualización autorizada existente, nunca construyendo una ruta con logicalFileId. Formularios de retry/backfill solo para administradores. No añadir ACL propia desde el navegador.

## 3. Seguridad y permisos

Adjuntar Bearer usando el proveedor de sesión existente. Los nueve endpoints administrativos necesitan gd.manager.configuracion y UsuarioIdInt resueltos en servidor. Texto/search necesitan IdUsuarioDa y CONSULTA_IMAGEN vigente de gabinete/documento. Ocultar botones según permiso mejora UX; servidor decide. No enviar alias, scope, actor, tabla, ruta o SQL. No guardar JWT, texto documental ni payloads privados en localStorage/logs. Un404 de lectura no permite distinguir ausencia de denegación. Flags de procesamiento no son permisos y OCR apagado no impide leer texto vigente.

## 4. Tabla de flujo frontend

| Paso | Acción UI | Endpoint/función | Entrada | Salida | Alimenta a | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Cargar política | GET /policy | gabinete opcional | policy + revision | Guardar/pausar | loading inicial → formulario |
| 2 | Guardar política | PUT /policy | campos permitidos + revision | política confirmada | Sustituir revision; releer si409 | saving → success/conflicto |
| 3 | Pausar/despausar | PUT /pause | paused explícito + revision | pausa/revisión | Actualizar banner/revision | loading por acción |
| 4 | Buscar intención | GET /intents | gabinete/filtros/página | items + total | Selección | loading → lista/vacío |
| 5 | Abrir intención | GET /intents/{id} | intentId | estado/revision | Retry | detalle |
| 6 | Recuperar | POST /intents/{id}/retry | revisión + clave estable | operationId/statusUrl | Polling paso8 | aceptación202 |
| 7 | Recorrer históricos | POST /backfills | gabinete/lote/clave estable | operationId/statusUrl | Polling paso8 | confirmación de alcance →202 |
| 8 | Consultar progreso | GET /operations/{id} | operationId original | status/revision/contadores/checkpoint | Mostrar avance o reanudar | en progreso/pausado/final |
| 9 | Reanudar | POST /operations/{id}/resume | revisión actual + nueva clave | misma identidad pública | Paso8 | en progreso o sigue pausado |
| 10 | Mostrar texto | GET /documents/{id}/text | gabinete/documentId/página | availability/fragments/diagnostics | Visor textual | texto/vacío/aviso |
| 11 | Buscar texto | GET /search | gabinete/literal/filtros/página | total/items/diagnostics | Selección de documento →10 | resultados/aviso |

## 5. Contratos por endpoint

Cada ruta tiene un [documento técnico de integración individual](Integracion/README.md), con campos/validaciones, headers, ejemplos completos, errores, estados del consumidor y siguiente paso del flujo. Elegir por verbo y ruta: GET policy y PUT policy tienen documentos diferentes. Es el punto de entrada para integrar una sola API.

Prefijo común /api/document-processing/storage. Seguir las once secciones numeradas de [05-Contratos-Api](05-Contratos-Api.md#contratos-por-endpoint): incluyen acción backend, path/query/body, tipos/obligatoriedad, éxito, vacío, error, HTTP, flags y compatibilidad. En GET, serializar query con URLSearchParams; en POST/PUT body JSON exacto, sin reenviar DTO de respuesta entero.

## 6. Tabla general de campos

| Campo | Tipo/formato | Requerido | Fuente | Regla | Dónde se usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| gabinete | string1..80 A-Za-z0-9_ | Salvo nivel base | Selector de gabinetes acreditados | No inventar tabla/alias | Policy/pause/list/backfill/text/search | Limpiar resultados al cambiar |
| mode | enabled/disabled/inherit | PUT policy | Formulario | inherit solo gabinete | Configuración | Diferenciar efectivo/configurado |
| profileKey | string<=80/null | Opcional | Configuración de perfil existente | Esta fase no lista perfiles | Policy | No usar un ejemplo como valor real |
| maxBytes/maxPages | entero positivo/null | Opcional | Formulario | Límites del perfil | Policy | Error inline ante400 |
| paused | boolean | PUT pause | Acción explícita | false no se omite | Pause | Mostrar también effectivePaused |
| revision/expectedRevision | long>=0, >0 en comandos | Escrituras | Última lectura del mismo recurso | CAS; no incrementar localmente | Policy/pause/retry/resume |409 obliga a releer |
| intentId/documentId/fileId | long positivo | Según ruta | Respuesta administrativa o contexto documental | fileId no es logicalFileId | Detalle/retry/text | No cruzar gabinete/base |
| idempotencyKey | string1..120 | POST de comandos | crypto.randomUUID() por acción lógica | Reusar solo mismo payload | Retry/backfill/resume | Conservar durante red incierta |
| operationId/statusUrl | string opaco / ruta relativa | Para seguimiento |202 | Identidad pública original | Polling/resume | No usar ID de comando privado |
| batchSize | int1..100 | Opcional25 | Formulario | No equivale a pageSize | Backfill | Pedir alcance explícito |
| query | string3..200 | Search | Input | Trim>=3, literal | Search | Debounce opcional; sin SQL/comodines |
| page/pageSize | int>=1 /1..100 | Opcional1/25 | Estado de lista | Reset page1 con filtros nuevos | Listas/text/search | Usar data.total donde existe |
| availability | enum de8 valores | Respuesta text | Backend | Distinto de status | Visor | Ready/partial/failed tienen UX distinta |
| diagnostics | array seguro | Respuesta | Backend | Puede existir con200 y total0 | Texto/search | Aviso separado del listado |
| contentVersion/profileVersion/extractorVersion | string/null | Respuesta | Backend | No editar ni reenviar como prueba de acceso | Texto/resultados | Invalidar caché al cambiar |
| referenceKey/fragmentReference | string opaco | Respuesta | Backend | No es URL ni permiso | Referencia de evidencia | Preservar junto a versiones |
| logicalFileId/pageNumber/sequence | string /int-null /int | Respuesta | Backend | Identificador lógico; página puede faltar | Render de fragmento | No concatenar rutas |
| checkpoint/contadores/fechas | string-null/long/UTC | Respuesta de operación | Backend | checkpoint solo informativo | Progreso | No calcular ni mandar checkpoint |
| errors[].Code/UserMessage | string | Error con envelope | Backend | Mayúsculas de propiedad exactas | Errores | Código decide acción, mensaje se muestra |
| meta.RequestId / X-Correlation-ID | string | Respuesta | Backend | Soporte; no credencial | Todos | Copiable sin texto sensible |

El [diccionario](Contratos/Diccionario-De-Campos.md) amplía cada DTO, incluidos campos de solo salida. IDs/revisiones long son enteros64; JavaScript pierde precisión fuera de Number.MAX_SAFE_INTEGER. Validar el rango antes de convertir o adoptar parser de enteros sin pérdida; no cambiar el tipo HTTP unilateralmente.

## 7. Relación entre pasos

| Dato | Producido en | Debe conservarse | Consumido en | Riesgo si falta |
|---|---|---|---|---|
| revision de política | GET/PUT policy o PUT pause | Sí, por nivel | PUT del mismo nivel |409 o cambio sobre vista vieja |
| intentId/revision | Lista y detalle actual | Sí, junto al gabinete | Retry | Reintento del recurso equivocado |
| clave + payload exacto | Inicio de acción UI | Hasta resultado conocido | Repetición tras fallo de red | Duplicación lógica si se genera otra clave |
| operationId/statusUrl | POST202 | Sí durante seguimiento | GET operation/resume | Perder progreso de operación aceptada |
| revision de operación | GET operation actual | Sí; actualizar en cada lectura | Resume |409 si usa revisión del comando inicial |
| gabinete/documentId/versiones/referencia | Text/search | En memoria de la vista | Selección y refresco | Mezclar datos o evidencia vieja |

## 8. Valores que frontend debe conservar

Guardar un objeto de acción con clave y body exacto antes del primer envío. Tras timeout de red, repetir ese objeto; no corregir body usando la misma clave. Si el usuario cambia la operación, crear otra clave. Eliminar token/texto al cerrar sesión y separar estado por ámbito de sesión. Persistencia de acciones entre recargas requiere una decisión del producto; esta fase no añade almacenamiento local.

## 9. Reglas de validación y negocio

Formularios mandan únicamente propiedades permitidas. El backend valida presencia de false/0, herencia base, perfil/motor/límites, estado/lease/revisión/versión y alcance. Despausar no crea backfill.202 significa comando durable; esperar GET operation para saber avance. Resume pausado puede seguir paused si gates/política impiden despacho. GET text/search no crean extracción ni actualizan intenciones. Una consulta con presupuesto excedido es un rechazo completo400; reducir alcance con documentId, no aumentar pageSize.

## 10. Estados de UI recomendados

Loading inicial bloquea vista anterior de otro gabinete; loading por acción deshabilita doble envío. Success actualiza revisión. Empty lista muestra ausencia dentro del filtro. Pending/processing muestran estado de extracción; partial muestra fragmentos disponibles y aviso; failed/unsupported/excluded explican disponibilidad; obsolete limpia texto anterior. Error recuperable conserva acción para replay. Sin permisos oculta controles y limpia resultados. Feature deshabilitada se representa con effectiveEnabled/effectivePaused o estado paused, sin asumir fallo HTTP. Cancelación de fetch solo detiene espera del navegador; no cancela trabajo durable aceptado (no hay endpoint cancel en453). Polling con intervalo acotado configurable, backoff y AbortController; detener al salir de pantalla o estado terminal. No hacer retry POST por cada tick.

## 11. Manejo de errores

| HTTP | Código funcional | Escenario | Mensaje UI sugerido | Acción UI |
|---|---|---|---|---|
|401|Sin envelope garantizado|JWT ausente/expirado|Vuelve a iniciar sesión|Renovar sesión existente |
|400|POLICY_INVALID / PROFILE_INVALID / PAUSE_INVALID / BACKFILL_INVALID (prefijo STORAGE_PROCESSING_)|Contrato inválido|Usar UserMessage exacto|Corregir formulario |
|400|STORAGE_PROCESSING_QUERY_BUDGET|Alcance supera presupuesto|Restringe la consulta a un documento|Mantener filtros, no mostrar resultados parciales |
|403|STORAGE_PROCESSING_ADMIN_REQUIRED|Sin permiso administrativo|No tienes permiso para administrar|Ocultar acciones; no reintentar |
|404|STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE|Ausente/no acreditado|Documento no disponible para esta sesión|Limpiar texto, sin revelar existencia |
|404|STORAGE_PROCESSING_OPERATION_NOT_FOUND|Operación no visible|Operación no disponible|Volver al listado |
|409|STORAGE_PROCESSING_REVISION_CONFLICT|Otra escritura|La información cambió|Releer y confirmar con el usuario |
|409|STORAGE_PROCESSING_OPERATION_CONFLICT|Clave con payload distinto|La clave corresponde a otra solicitud|Conservar acción anterior; nueva acción usa nueva clave |
|409|STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE|Estado/versión no recuperable|Revisa el estado y diagnóstico|Releer; no bucle automático |
|500|STORAGE_PROCESSING_DATABASE_FAILED / REQUEST_FAILED / configuración|Fallo técnico|Usar UserMessage + RequestId|Soporte; replay seguro si red/resultado incierto |
|200|diagnostics[].code|Extracción no disponible|Usar diagnostics[].userMessage|Aviso; administración decide recuperación |

Catálogo exacto y completo en05. No imprimir technicalDetail como HTML ni derivar acciones de su texto. Usar textContent/render seguro. Console no es el canal de diagnóstico del producto; soporte usa correlación.

## 12. Ejemplos end to end

Administración: GET policy → conservar revision → PUT pause con esa revisión → conservar nueva revisión → POST backfill con clave estable →202 → GET statusUrl → si paused comprobar gates/política y, con revisión actual, POST resume → GET mismo statusUrl hasta terminal. Ante409 de política releer antes de otro intento; no sobrescribir automáticamente.

Lectura: usuario abre documento con gabinete e ID del contexto autorizado → GET text → ready renderiza fragments; failed muestra diagnostics; pending permite refresco limitado. Search con gabinete/query → renderizar data.items y total de coincidencias → seleccionar documento conserva gabinete/ID y vuelve a GET text. No convertir fragmentReference en fileId.

Ejemplo success completo y ejemplos error por cada endpoint están en05. Caso vacío search: success=true, data={diagnostics:[],items:[],page:1,pageSize:25,total:0}. Si diagnostics no está vacío, mostrar aviso de extracción aun con total0.

## 13. Tipos y helpers frontend

El ejemplo [Contratos/cliente-storage.ts](Contratos/cliente-storage.ts) contiene tipos de los once endpoints, errores/envelope y helper HTTP con detección de401/no-JSON, AbortSignal, query encoding y consumo de revisión. Es código de referencia, no un cambio del frontend ni una promesa de cliente generado. Usa el proveedor Bearer existente de la app; no codificar secretos.

## 14. Checklist de integración y debug

- Confirmar API base/proxy existente y ruta completa sin doble prefijo.
- Comprobar Bearer válido; para admin permiso/UsuarioIdInt y para texto IdUsuarioDa/permisos persistidos.
- Revisar casing: data camelCase, errors[].Code/UserMessage y meta.RequestId PascalCase.
- Confirmar que el body no incluye propiedades de solo salida ni alias/scope/actor.
- Inspeccionar requestId y UserMessage; no registrar JWT, body/texto ni rutas.
- Probar409 con revisión vieja y replay de POST tras respuesta perdida.
- Probar vacío, failed con200, presupuesto400 y revocación con mismo JWT.
- Confirmar11 contratos con [matriz E2E](Pruebas/Matriz-E2E.md), sin atribuir esas pruebas a la UI aún no implementada.

## 15. Compatibilidad y restricciones

No duplicar gabinete en paths que no lo reciben ni inventar parámetros de tenant. Preservar IDs, revisiones, claves y referencias opacas; backend calcula actor, scope, URLs de seguimiento, checkpoints, versiones y totales. No enviar snapshots, leases o rutas. Cambios de453 son aditivos y mantienen jobs/almacenamiento anteriores. No existe ACL universal por documento WF/RA/Solicitud: un consumidor que requiera esa ACL debe componerla antes de conteos/página. Las APIs nuevas no convierten gabinete autorizado en permiso general a todo contexto de negocio. Límites de búsqueda y collation deben considerarse en UX; no se acredita capacidad productiva por el dataset E2E.
