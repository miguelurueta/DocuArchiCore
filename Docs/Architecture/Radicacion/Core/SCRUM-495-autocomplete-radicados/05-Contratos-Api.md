# Contrato efectivo — SCRUM-495

`POST /api/radicacion/radicados/autocomplete`, JSON, autenticación existente. Tipo no significa interna/externa ni Nuevo/Anexo/Relacionado. Referencia completa de nombres/estados: [contrato v1](../AutocompleteRadicadosYDetalleDocumental/Exploracion/02-Contrato-Autocomplete-Radicados.md). Casing/valores se verificaron mediante HTTP controlado Production; capturas reales sanitizadas se enlazarán en 05-Pruebas.md cuando se ejecuten.

Request: idPlantilla entero seguro positivo (ID válido fuera de int→404), texto string trim 2..60, tipo string trim/minúsculas entrante|saliente, limite opcional omitido=10, entero 1..20, null explícito inválido. Rechazos de JSON/tipos se uniforman localmente sin cambiar binding de otras APIs. Nunca se usa tabla/alias/columna del cliente.

Éxito 200: success=true, message="Consulta de radicados realizada.", data={items,hasMore}, errors=[]. Cada item tiene ocho campos presentes: idRadicado documental positivo seguro, idPlantilla solicitado, radicado completo, label idéntico, tipo validado, asunto completo|null, remitente descriptivo|null y fechaRadicacion YYYY-MM-DD|null. meta conserva PascalCase: Total devuelto, Page=1, PageSize efectivo, Status=ok, RequestId correlacionado, ResponseVersion=1.0, RetryAfterMs/Metadata=null. Vacío es 200/items=[]/hasMore=false.

Fallo: success=false, data=null, mensaje funcional y errors con Type/Code/Message/UserMessage/Field PascalCase; Message=UserMessage. Contadores meta=0, Status=error o dependency-unavailable, correlación, versión y metadata Stage/Operation/TechnicalCode/TechnicalDetail segura. RetryAfterMs sólo si es conocido; actualmente null. Causa no disponible no se fabrica.

| HTTP | Sufijo de RADICADOS_AUTOCOMPLETE_ | Type / Field |
|---|---|---|
| 400 | SOLICITUD_INVALIDA | Validation / request |
| 400 | PLANTILLA_INVALIDA | Validation / idPlantilla |
| 400 | TEXTO_INVALIDO | Validation / texto |
| 400 | TIPO_INVALIDO | Validation / tipo |
| 400 | LIMITE_INVALIDO | Validation / limite |
| 400 | CONTEXTO_INVALIDO | Validation / contexto |
| 404 | PLANTILLA_NO_ENCONTRADA | Business / idPlantilla |
| 409 | IDENTIDAD_INCONSISTENTE | Business / null |
| 500 | CONFIGURACION_INVALIDA | Technical / null |
| 503 | DEPENDENCIA_NO_DISPONIBLE | Technical / null |
| 500 | CONSULTA_FALLIDA | Technical / null |

401/403 pertenecen a seguridad existente y pueden tener cuerpo vacío; no se presupone AppResponses ni se les impone ProblemDetails. OpenAPI declara void explícitamente en esos estados. La ausencia/duplicidad/default incoherente no se convierte en vacío exitoso; la selección incompatible no consulta otra plantilla. Detalle GET y alta existentes conservan contratos, casing y estados.
