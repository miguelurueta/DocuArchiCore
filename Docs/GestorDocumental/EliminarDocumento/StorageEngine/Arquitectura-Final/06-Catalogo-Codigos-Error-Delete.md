# Catálogo de Códigos de Error Delete

## Prefijos
1. `DEL-VAL-*` validación.
2. `DEL-BIZ-*` negocio.
3. `DEL-FS-*` físico/compensación.
4. `DELETE_*` legado interno estable.

## Códigos clave SCRUM-228
1. `DEL-BIZ-SHARED-ACTIVE`
2. `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
3. `DEL-FS-COMPENSATION-PERSISTED`
4. `DEL-FS-COMPENSATION-FAILED`
5. `DEL-FS-XML-INDEX-RECONCILE`

## Códigos workflow SCRUM-238
1. `DELETE_WORKFLOW_BLOCKED`
   - HTTP esperado: `409`.
   - `meta.status`: `business`.
   - Causales:
     - documento con relacion funcional en `dat_adic_tar{nombreRuta}` eliminado desde modulo distinto a `WORKFLOW` y sin `MASTER_ELIMINAR_REGISTRO`;
     - documento principal workflow sin sustituto valido;
     - documento principal workflow con sustituto intentado desde modulo externo.
   - No se decide por `logdocuarchi.ID_TAREA_WF` solamente; ese campo es pista historica.
2. `DELETE_RUNTIME_INVALID`
   - HTTP esperado: `400`.
   - Causales workflow:
     - `nombreRuta`, `nombreGabinete`, `defaulaliaswf` o metadatos dinamicos invalidos para consultar `dat_adic_tar{nombreRuta}`.

## Mapping funcional
1. `validation` -> HTTP `400`
2. `forbidden` -> HTTP `403`
3. `not_found` -> HTTP `404`
4. `business` -> HTTP `409`
5. `error` -> HTTP `500`

## Contrato de respuesta SCRUM-258

La normalizacion final de errores DELETE se implementa en:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorCatalog.cs
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorDescriptor.cs
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorResponseFactory.cs
```

El mapping MVC/HTTP se implementa en:

```text
DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteHttpResultMapper.cs
```

Reglas:

1. `response.message` es tecnico resumido, sanitizado, con `code` y `requestId`.
2. `errors[].Code` es el identificador estable del catalogo.
3. `errors[].Message` conserva `sourceMessage` tecnico seguro si existe; siempre sanitizado.
4. `errors[].UserMessage` siempre viene de `DeleteErrorDescriptor.UserMessage`.
5. `meta.RequestId` es obligatorio para correlacion de soporte.
6. `meta.Status` viene de `DeleteErrorDescriptor.MetaStatus`.
7. El status HTTP viene de `DeleteErrorDescriptor.HttpStatus` como entero.

`MiApp.Services` no debe usar `Microsoft.AspNetCore.Http.StatusCodes` ni `Microsoft.AspNetCore.Mvc` para esta normalizacion. La capa API decide el resultado MVC:

| HTTP | Resultado MVC |
|---|---|
| `400` | `BadRequestObjectResult` |
| `404` | `NotFoundObjectResult` |
| `403` | `ObjectResult` con `StatusCode = 403` |
| `409` | `ObjectResult` con `StatusCode = 409` |
| `500` | `ObjectResult` con `StatusCode = 500` |

## Descriptor canonico SCRUM-258

| Campo | Uso |
|---|---|
| `Code` | Codigo estable para frontend, logs y soporte. |
| `Type` | Tipo funcional/tecnico del error. |
| `Phase` | Fase o field por defecto. |
| `TechnicalMessage` | Mensaje tecnico base. |
| `UserMessage` | Mensaje controlado para usuario. |
| `ProbableCause` | Diagnostico operacional. |
| `SuggestedAction` | Accion recomendada. |
| `HttpStatus` | Status HTTP entero. |
| `MetaStatus` | Valor de `meta.Status`. |

## Sanitizacion SCRUM-258

`DeleteErrorResponseFactory.Sanitize` debe redactar:

- rutas Windows;
- rutas UNC;
- rutas Linux;
- SQL;
- passwords, secrets, tokens, bearer tokens, cookies y connection strings;
- stack traces;
- saltos de linea;
- mensajes mayores a 500 caracteres.

## Códigos SCRUM-251 - Anexos respuesta en delete

| Código | Tipo | Uso |
|---|---|---|
| `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND` | warning/informativo | No hay filas coincidentes en `ra_anexos_respuesta`; no bloquea delete |
| `DELETE_RESPONSE_ATTACHMENT_DUPLICATED` | warning/informativo | Existen multiples filas coincidentes; se limpian todas si son consistentes |
| `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT` | business | Fila resuelta no coincide con `idAlmacen`/`nombreGabinete` o FK invalida |
| `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED` | error | Resolver/delete falla o filas eliminadas no coinciden con filas resueltas |

Los codigos son catalogados en `StorageAnexoRespuestaErrorCatalog` para reutilizar el contrato existente de anexos respuesta.
