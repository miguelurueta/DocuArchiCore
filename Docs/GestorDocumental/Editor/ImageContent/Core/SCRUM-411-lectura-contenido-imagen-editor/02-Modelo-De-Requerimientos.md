# SCRUM-411 — Casos de uso implementados

## Objetivo

Describir los casos observables de lectura autenticada de imágenes y relacionarlos con firmas verificadas.

## Actores

- Usuario autenticado: solicita visualizar una imagen de su empresa.
- Frontend Axios: adjunta Bearer, pide Blob y administra ObjectURL.
- Middleware JWT: acepta o rechaza la solicitud antes del controller.
- Base empresarial: origen externo seleccionado exclusivamente por `defaulalias`.

## Precondiciones generales

- Para llegar al controller existe un JWT aceptado por el middleware.
- `defaulalias` debe existir y ser no vacío para consultar.
- Un éxito requiere exactamente una fila activa, storage `db`, bytes no vacíos y MIME permitido.

## Matriz de casos de uso

| ID | Caso implementado | Endpoint | Métodos participantes | Resultado |
|---|---|---|---|---|
| CU-01 | Recuperar imagen activa | `GET .../{imageUid}/content` | `GetContent` → `ValidateClaim<string>` → `GetAsync` → `GetActiveByUidAsync` → `GetAllAsync<RaEditorDocumentImage>` | `200` con bytes y MIME seguro |
| CU-02 | Revalidar por ETag | Mismo endpoint + `If-None-Match` | `GetContent` después de `GetAsync` exitoso | `304` sin cuerpo |
| CU-03 | Rechazar UID inválido | Mismo endpoint | `GetAsync` → `TryNormalizeUid` | `400`, `GD_EDITOR_IMAGE_UID_INVALID`; repository no se invoca |
| CU-04 | Rechazar contexto empresarial inválido | Mismo endpoint | `GetContent` → `ValidateClaim<string>` | `400`, `GD_EDITOR_IMAGE_CLAIM_INVALID`; service no se invoca |
| CU-05 | Ocultar ausencia o eliminación | Mismo endpoint | Repository filtra `DeletedAt IS NULL`; service conserva defensa `DeletedAt != null` | `404`, `GD_EDITOR_IMAGE_NOT_FOUND` |
| CU-06 | Rechazar storage no DB | Mismo endpoint | `GetAsync` valida `StorageTypeCode` | `409`, `GD_EDITOR_IMAGE_STORAGE_UNSUPPORTED` |
| CU-07 | Rechazar contenido inconsistente | Mismo endpoint | Repository detecta duplicado; service valida bytes/MIME | `500`, `GD_EDITOR_IMAGE_CONTENT_INVALID` |
| CU-08 | Reportar fallo de lectura | Mismo endpoint | Repository convierte fallo/exception a `InfrastructureError`; service sanitiza detalle | `500`, `GD_EDITOR_IMAGE_READ_FAILED` |
| CU-09 | Rechazar solicitud anónima | Mismo endpoint | Middleware por `[Authorize]` | `401`; no se ejecuta `GetContent` |

## Flujo principal CU-01

1. El middleware autentica el Bearer.
2. `GetContent(string, CancellationToken)` fija headers de seguridad, crea `requestId` y registra inicio.
3. `ValidateClaim<string>("defaulalias")` obtiene el alias confiable.
4. `GetAsync(string?, string?, CancellationToken)` normaliza el GUID a formato `N` minúsculo.
5. `GetActiveByUidAsync(string, string, CancellationToken)` construye `QueryOptions` con tabla, alias, `RawSelect` de columnas `snake_case` a propiedades C#, filtro parametrizado `image_uid`, `deleted_at IS NULL` y `Limit=2`.
6. El service exige una fila, storage `db`, bytes y MIME permitido; `image/jpg` se normaliza a `image/jpeg`.
7. El controller devuelve `FileContentResult` y usa la longitud real de `ImageBytes`.

## Reglas

- El alias procede sólo del claim; el request no puede seleccionar empresa.
- El éxito requiere storage `db`, bytes no vacíos y MIME permitido.
- Cero filas y eliminada son indistinguibles; duplicados no se ocultan.
- La operación no muta estado.

## Flujos alternativos y errores

- `If-None-Match` se compara de forma ordinal con el ETag exacto `"{imageUid normalizado}"`; listas, wildcards y ETag débil no tienen lógica especial.
- Una divergencia `FileSize`/bytes no bloquea: se registra warning y se usa `Bytes.LongLength`.
- Un código desconocido en el factory cae en el descriptor `GD_EDITOR_IMAGE_READ_FAILED`.
- `403` aparece en OpenAPI, pero no hay política focal adicional que pueda documentarse como implementada.

## Postcondiciones

- El flujo es sólo lectura: no modifica imagen, vínculo, documento ni `DeletedAt`.
- Blob y ObjectURL existen sólo en memoria frontend; sólo `imageUid` permanece como metadata.
- Los errores públicos contienen `meta.RequestId`, `meta.Status`, `errors[].Code` y `errors[].UserMessage`.

## Criterios

- Ruta, verbo y `[Authorize]` coinciden con el controller compilado.
- Diagramas, firmas y propiedades coinciden con `diagram-contract.json` y los assemblies.
- Las diferencias no verificables se enumeran explícitamente.

## Fuera De Alcance

Autorización por propietario/documento, Range, URL pública, filesystem, inspección mágica del binario, migraciones y cambios a upload/full-save/resolve.
