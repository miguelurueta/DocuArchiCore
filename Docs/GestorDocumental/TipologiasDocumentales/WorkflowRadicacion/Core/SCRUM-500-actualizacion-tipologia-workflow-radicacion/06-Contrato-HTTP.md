# Contrato HTTP definido — SCRUM-500

Estado: contrato técnico implementado y probado por HTTP en hosts aislados con modo Production en el checkpoint [136](Evidencias/136-checkpoint-http-e2e.json). Controller, servicio, AutoMapper y DI propios se describen en [13](13-Integracion-HTTP-Y-E2E.md). La rectificación [140](Evidencias/140-rectificacion-e2e-supervisados.json) separa integración automatizada de E2E real. Después se ejecutaron casos reales documentados en 15..24; las matrices [14](14-E2E-Real-Supervisado.md) aún conservan escenarios pendientes. Las revisiones y evidencia actuales de ERR/LEG/DOC se detallan en [32](32-Revision-ERR-Y-Causa-JSON.md); integración final, matrices reales y publicación conservan sus gates. Sustituye la matriz provisional de P-04. D-16 excluye modificaciones de almacenamiento.

## Aplicabilidad y normas

Tipo: API nueva. Operación: actualizar tipología de un documento existente en Workflow/Radicación. Aplican las tareas vigentes de tasks.md 3.10..3.12, 4.10..4.61, 5.10, 6.10..6.16 y 7.10..7.13; PROMPT-04, especialmente contrato, escrituras y diagnóstico. Aplicar [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) en los traspasos, implementación y aceptación correspondientes.

Usar Controller -> Service/caso de uso -> Repository, interfaces y AutoMapper según las tareas. DTOs en MiApp.DTOs; SQL parametrizado con DapperCrudEngine/QueryOptions en MiApp.Repository. DI modular junto a AddTipologiasDocumentales conforme al prompt específico; no trasladar reglas/SQL a Controller ni modificar almacenamiento o su configuración global.

## Operación y autenticación

PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}

Authorization: Bearer con JWT vigente. Content-Type: application/json. Respuesta JSON mediante AppResponses. No es JSON Patch ni JSON Merge Patch; se procesa un comando de selección con presencia explícita. idDocumento es entero de 64 bits positivo del gabinete, no el ID del inventario.

Workflow exige wf.documentos.cambiar-tipologia; Radicación exige ra.documentos.cambiar-tipologia. Claims de identidad/alias salen del servidor: usuarioid, defaulalias y defaulaliaswf para WF o IdUsuarioRadicador para RA. Token ausente/inválido -> 401; permiso o identidad de módulo insuficientes -> 403. Error de infraestructura al resolver un alias autenticado -> 500. No aceptar alias/usuario de cliente ni fallback a otro módulo.

El pipeline nuevo debe normalizar binding, challenge/forbid y excepciones al contrato indicado con alcance limitado a esta ruta/Controller. No modificar respuestas JWT, ModelState o serialización globales de almacenamiento/otros endpoints. Los errores de transporte previos a la aplicación no se presentan como respuestas emitidas por esta API.

## Petición común y campos por contexto

DTO implementado: ActualizarTipologiaWorkflowRadicacionRequestDto, en la carpeta confirmada DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/ de MiApp.DTOs. Su convertidor específico conserva la selección presente/null y limita la validación a este contrato. El parámetro del Controller usa un atributo derivado de FromBody y un enlazador MVC exclusivo que conserva la excepción JSON para la factoría; no cambia el formatter global. JSON inválido con causa conocida publica TechnicalCode=JSON_INVALID; body ausente sin excepción conserva null. UTF-8/UTF-16 se comprobaron en 275/277; detalle en [32](32-Revision-ERR-Y-Causa-JSON.md).

| Campo | Tipo JSON | Presencia y semántica |
|---|---|---|
| Contexto | string | Obligatorio; WORKFLOW o RADICACION. Normalizar espacios extremos y mayúsculas, sin aceptar números de enum |
| NombreGabinete | string | Obligatorio, no vacío, máximo 64 caracteres y un identificador simple de letras/dígitos/guion bajo, empezando por letra/guion bajo. Es selector: acreditar contra configuración/system1 y contexto; no usarlo directamente como SQL |
| IdTipologiaDocumental | integer o null | Obligatorio incluso al quitar. Positivo de 64 bits = ID público del catálogo; null = retirada condicionada. Nunca ID de regla |
| IdTareaWf | integer o null | Obligatorio y positivo de 64 bits en WORKFLOW; no se permite con valor en RADICACION |
| IdRutaWf | integer o null | Solo WORKFLOW; opcional, entero de 32 bits positivo si tiene valor. Hint: debe coincidir con ruta resuelta desde tarea |
| Radicado | string o null | Obligatorio no vacío en RADICACION, máximo 60 caracteres. En WORKFLOW es opcional y, si tiene valor, debe coincidir con el radicado acreditado de la tarea |
| Tipo | string o null | Solo RADICACION; opcional entrante/saliente, normalizado sin distinguir mayúsculas. Filtra un candidato, no autoriza ni impone trámite/dirección |

En RADICACION se permiten IdTareaWf/IdRutaWf omitidos o null; con valor se rechaza 400, sin cambiar a WORKFLOW. En WORKFLOW, Tipo debe omitirse o ser null. Contexto de escritura y permiso siguen independientes del catálogo. Sin Tipo, Radicación debe resolver un único candidato autorizado; multiplicidad -> 409, no First(). El gabinete debe coincidir con el candidato canónico; una coincidencia de nombre por sí sola no acredita acceso al documento.

Nombres de propiedades publicados en PascalCase, conforme a PropertyNamingPolicy=null observado. Admitir variantes de mayúsculas de esos nombres como el binding existente; rechazar propiedades repetidas contando esas variantes como la misma propiedad. Rechazar campos no definidos, incluidas clasificación/descripciones, alias, usuario y VersionContrato; validación acotada al DTO nuevo.

Rechazar body ausente/null/no objeto, JSON mal formado, propiedades duplicadas, tipos incorrectos, números fraccionarios, números como strings, identificadores fuera de rango, omisión de IdTipologiaDocumental y cero/negativos. Null solo significa retirada cuando aparece en IdTipologiaDocumental; un long? sin evidencia de presencia no basta para el binding. Content-Type no admitido -> 415; Accept incompatible -> 406. No cambiar opciones globales para imponer estas reglas.

Ejemplos ficticios de petición; los identificadores no corresponden a un fixture ni autorizan ejecución:

```json
{
  "Contexto": "WORKFLOW",
  "NombreGabinete": "gabinete_ejemplo",
  "IdTareaWf": 901,
  "IdRutaWf": 12,
  "IdTipologiaDocumental": 45
}
```

```json
{
  "Contexto": "RADICACION",
  "NombreGabinete": "gabinete_ejemplo",
  "Radicado": "RAD-EJEMPLO-001",
  "Tipo": "entrante",
  "IdTipologiaDocumental": null
}
```

## Éxito y misma asignación

Usar AppResponses<ActualizarTipologiaDocumentalResponseDto>. success=true, message=OK, errors=[]; data contiene IdDocumento, NombreGabinete, IdRegistroProduccionDocumental, Contexto, CambioAplicado y Clasificacion. Clasificacion contiene IdArea/NombreArea, IdSerie/NombreSerie, IdSubSerie/NombreSubSerie e IdTipologiaDocumental/DescripcionTipologia. Nombres y valores salen de fuentes acreditadas/persistidas; valores de clasificación no asignados se representan explícitamente como null, sin mutar clasificación por esa proyección.

meta.RequestId se genera/correlaciona en servidor; ResponseVersion=1.0, Status=ok, Total=1; Page/PageSize=0 por no ser paginado, RetryAfterMs=null y Metadata=null salvo diagnóstico pertinente. Son campos heredados de AppMeta, no una paginación nueva. Con retirada, IdTipologiaDocumental/DescripcionTipologia se serializan como null presentes. No cambiar el AppResponses/AppMeta global.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "IdDocumento": 123,
    "NombreGabinete": "gabinete_ejemplo",
    "IdRegistroProduccionDocumental": 456,
    "Contexto": "WORKFLOW",
    "CambioAplicado": true,
    "Clasificacion": {
      "IdArea": 2,
      "NombreArea": "Área de ejemplo",
      "IdSerie": 8,
      "NombreSerie": "Serie de ejemplo",
      "IdSubSerie": 10,
      "NombreSubSerie": "Subserie de ejemplo",
      "IdTipologiaDocumental": 45,
      "DescripcionTipologia": "Tipología de ejemplo"
    }
  },
  "errors": [],
  "meta": {
    "Total": 1, "Page": 0, "PageSize": 0,
    "Status": "ok", "RequestId": "ejemplo-correlacion",
    "ResponseVersion": "1.0", "RetryAfterMs": null, "Metadata": null
  }
}
```

Si coinciden todos los efectos pretendidos y las representaciones requeridas, devolver 200 con CambioAplicado=false después de todos los controles; no producir auditoría funcional de un cambio inexistente. Los logs de la solicitud siguen permitidos. Mismo ID de tipología con clasificación diferente no es misma asignación: aplicar D-03 si las demás restricciones lo permiten. Cero filas afectadas exige distinguir igualdad acreditada, inexistencia y conflicto; no convertirlo directamente en éxito.

## Catálogo HTTP de la operación nueva

Los códigos siguientes están implementados en ErrorActualizacionTipologiaFactory para esta API nueva; el catálogo del GET conserva sus códigos, estados y mensajes. El inventario y los casos contrastados se enlazan en [27](27-Inventario-Tecnico.md) y [28](28-Casos-De-Uso-Y-Revision-HTTP.md).

| HTTP | Code | Condición y UserMessage funcional |
|---|---|---|
| 400 | TIPDOC-UPD-REQUEST-INVALID | Petición/binding inválido: «La solicitud de actualización no es válida.» |
| 401 | TIPDOC-UPD-AUTH-REQUIRED | JWT ausente/inválido: «Debe autenticarse para actualizar la tipología.» |
| 403 | TIPDOC-UPD-ACCESS-DENIED | Permiso, claims de módulo o acceso insuficientes: «No tiene autorización para actualizar este documento.» |
| 404 | TIPDOC-UPD-CONTEXT-NOT-FOUND | Contexto inexistente después de controles de exposición: «No se encontró el contexto documental.» |
| 404 | TIPDOC-UPD-DOCUMENT-NOT-FOUND | Documento inexistente dentro del contexto autorizado: «No se encontró el documento.» |
| 406 | TIPDOC-UPD-RESPONSE-TYPE-NOT-ACCEPTABLE | Accept incompatible; respuesta JSON de aplicación si puede emitirse, sin éxito ni mutación |
| 409 | TIPDOC-UPD-CONTEXT-MISMATCH | Hint de ruta/radicado/gabinete contradice el contexto autorizado: «Las referencias no corresponden al contexto del documento.» |
| 409 | TIPDOC-UPD-INVENTORY-INVALID | Inventario ausente, múltiple o no correspondiente: «El documento no tiene un registro de inventario válido.» |
| 409 | TIPDOC-UPD-TYPOLOGY-NOT-APPLICABLE | No hay regla del trámite/dirección para el ID seleccionado: «La tipología no está disponible para este trámite.» |
| 409 | TIPDOC-UPD-CONTEXT-AMBIGUOUS | Varios contextos/reglas/destinos: «No se pudo determinar un destino documental único.» |
| 409 | TIPDOC-UPD-TYPOLOGY-REQUIRED | Null prohibido por política acreditada: «La configuración exige una tipología documental.» |
| 409 | TIPDOC-UPD-TYPOLOGY-NOT-UNIQUE | UNICO incumplido por otro documento: «La tipología ya está asignada a otro documento del contexto.» |
| 409 | TIPDOC-UPD-DOCUMENT-SIGNED | Firma actual electrónica/digital acreditada: «El documento firmado no admite el cambio de tipología.» |
| 409 | TIPDOC-UPD-EXPEDIENTE-UNAVAILABLE | Expediente asociado cerrado/no disponible: «El expediente relacionado no admite modificaciones.» |
| 409 | TIPDOC-UPD-RELATION-INCONSISTENT | Referencia positiva rota o representación requerida incoherente: «Las relaciones documentales requieren revisión.» |
| 409 | TIPDOC-UPD-CONCURRENT-CHANGE | Cambio concurrente acreditado: «El documento cambió durante la operación. Actualice su información antes de continuar.» |
| 415 | TIPDOC-UPD-CONTENT-TYPE-NOT-SUPPORTED | Tipo de contenido no soportado: «Envíe la solicitud como application/json.» |
| 500 | TIPDOC-UPD-CONFIGURATION-INVALID | Política/configuración ausente/ambigua/desconocida: «No fue posible comprobar la configuración documental.» |
| 500 | TIPDOC-UPD-RESTRICTION-CHECK-FAILED | Firma/estado no acreditable o consulta fallida: «No fue posible comprobar las restricciones del documento.» |
| 500 | TIPDOC-UPD-PERSISTENCE-FAILED | Fallo SQL/archivo con recuperación confirmada: «No fue posible completar la actualización de tipología.» |
| 500 | TIPDOC-UPD-RECOVERY-PENDING | Commit/consistencia sin acreditar o recuperación incompleta: «La operación requiere verificación antes de volver a intentarla.» |
| 500 | TIPDOC-UPD-UNEXPECTED | Causa desconocida: «No fue posible completar la operación.» |

Los controles de exposición preceden a la revelación de existencia del documento/inventario. Una relación ajena al actor produce 403, no un detalle sobre el recurso de otro usuario. Detectar un fallo técnico no permite fingir 404 ni 409 funcional. No rechazar por pertenecer a otra serie/subserie cuando la regla es válida. D-15 permite ausencia legítima de expediente; no hay un código que la bloquee. D-14 sigue exigiendo documento/inventario.

## Contrato de error y causa

success=false; message contiene el Code estable de la operación nueva; data=null; errors no vacío con AppError.Code, UserMessage, Type, Message y Field. Type=Validation para petición/contenido, Business para rechazos de acceso/reglas/estado y Technical para infraestructura/desconocidos. Message usa un texto controlado (puede ser Code), nunca ex.Message. Field solo identifica un campo de validación seguro; null si no corresponde.

meta.Status=error, Total=0, Page/PageSize=0, ResponseVersion=1.0, RequestId correlacionado y RetryAfterMs=null. meta.Metadata.Stage/Operation identifican la fase/operación seguras. TechnicalCode conserva un código técnico permitido cuando está disponible: código numérico controlado/MySQL, JSON_INVALID, XML_INVALID o IO con HResult. Si no se identifica, es null; no se sustituye por el código funcional. TechnicalDetail se obtiene del descriptor controlado del catálogo, no de ex.Message ni de un texto libre sanitizado del proveedor. RequestId no es una clave de idempotencia.

Stage admite binding/auth/context/lookup/restrictions/planning/persistence/xml/recovery/endpoint, según la lista cerrada de la factoría. Un valor ajeno se proyecta como null. Operation también se limita al catálogo de operaciones conocidas y es null fuera de él. Repositorio/servicio conservan la causa interna, incluso en resultados fallidos sin excepción, y los fallos secundarios de rollback/cierre se conservan separados sin sustituirla ni serializar su texto crudo. Si existen, se publica únicamente SecondaryFailureCount; un fallo del logger añade LoggingStatus=unavailable sin reemplazar el resultado principal.

Sanitizar antes de truncar TechnicalDetail al límite controlado de 300 caracteres. No exponer SQL, secretos, rutas absolutas, stack traces, contenido documental ni datos personales en respuesta/logs. Correlacionar por RequestId y registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando está acreditado. El diagnóstico seguro se serializa también en Production.

```json
{
  "success": false,
  "message": "TIPDOC-UPD-RESTRICTION-CHECK-FAILED",
  "data": null,
  "errors": [{
    "Type": "Technical",
    "Code": "TIPDOC-UPD-RESTRICTION-CHECK-FAILED",
    "Message": "TIPDOC-UPD-RESTRICTION-CHECK-FAILED",
    "UserMessage": "No fue posible comprobar las restricciones del documento.",
    "Field": null
  }],
  "meta": {
    "Total": 0, "Page": 0, "PageSize": 0,
    "Status": "error", "RequestId": "ejemplo-correlacion",
    "ResponseVersion": "1.0", "RetryAfterMs": null,
    "Metadata": {
      "Stage": "restrictions", "Operation": "ComprobarDocumentoSinFirmas",
      "TechnicalCode": null,
      "TechnicalDetail": "La lectura o comprobación indicada no pudo completarse de forma fiable."
    }
  }
}
```

Un 500 no prueba que el commit no ocurriera. RECOVERY-PENDING exige reconciliar antes de permitir reintentos incompatibles. No prometer que un reintento HTTP sea inocuo ni agregar un header de idempotencia sin un protocolo implementado. La respuesta no detalla rutas, temporales, respaldos ni contenido del XML.

## Compatibilidad y componentes comunes

Los consumidores inspeccionados de gestionCorrespondencia/radicacion llaman al GET con Contexto/IdTareaWf/IdRutaWf y esperan data como arreglo de Id/Descripcion. Conservar exactamente ese contrato V1 y la alternativa V2, mensajes/códigos/estados y significado de IDs. No se encontró un consumidor de escritura implementado; esta definición crea un contrato nuevo, sin cambiar el frontend en SCRUM-500 ni exigir versión nueva del GET. La ruta enviada por esos consumidores sigue siendo hint en la API nueva; su obligatoriedad en el cliente actual no cambia la resolución canónica.

La base reutilizable de diseño contiene NombreGabinete, idDocumento y selección con presencia/null, más la respuesta de clasificación persistida. No exponer un campo que elija libremente la variante de mutación. Matriz para tickets posteriores:

| API | Ruta y responsabilidad | Campos/contexto específicos y límite |
|---|---|---|
| SCRUM-500 WF/RA | Ruta PATCH confirmada de este documento | Contexto y tarea/radicado según tabla; aplica clasificación de regla o retira conservando clasificación |
| SCRUM-501 Producción | Candidata de PROMPT-05: PATCH .../actualizacion/produccion/{idDocumento}; confirmar en su ticket | Resolver inventario/expediente/nivel y acceso propios. Solo tipología; política ACTIVA_OBLIGA_TRD. No fijar aquí un DTO de acceso no verificado |
| SCRUM-502 Migración | Candidata de PROMPT-06: PATCH .../actualizacion/migracion/{idDocumento}; confirmar en su ticket | Contexto/acceso de migración y clasificación actual acreditados. Solo tipología compatible; política de null sigue pendiente de su investigación |

No se publican rutas de 501/502 ni se certifican sus DTOs por preparar una base. El contrato nuevo no modifica almacenamiento, sus respuestas, sus compensadores ni sus registros DI.

## Verificación exigida antes de aceptación

Matriz exigida para aceptación, con ejecución automatizada registrada en [05](05-Pruebas.md), [13](13-Integracion-HTTP-Y-E2E.md) y [25](25-Ventanas-Fallo-Reinicio-Y-Concurrencia.md), y cobertura real parcial en 15..24: JSON positivo/null/omitido/duplicado/tipo incorrecto/campos ajenos; ambos contextos y mezclas; hints y referencias contradictorios; JWT/claims/permisos cruzados; ausencia de documento/inventario y expediente opcional; reglas/subseries/UNICO; firmas conocidas/desconocidas; 200 con/sin cambio y cero filas; errores de todos los grupos HTTP y normalización local; causa conocida/desconocida, resultado fallido sin excepción, sanitización antes de truncar, fallo secundario y correlación observable en Production. Para éxito comprobar respuesta y persistencia independiente, incluido XML cuando aplica; no aceptar solo success=true. Regresión GET V1/V2 y evidencia de que almacenamiento no cambia por la composición nueva.

Registrar apiErrorReview.scope=new_api con evidencia por ERR-01..08, commits/hashes de código/pruebas/resultados y comandos realmente ejecutados. El cierre técnico del contrato no constituye PASS runtime ni permite completar los checks de implementación/pruebas de tasks.md. La coordinación/recuperación propia fue implementada y su tarea 6.13 se comprobó con 69 pruebas focalizadas en 252; esa aceptación de componente no sustituye la matriz real ni ERR/LEG.
