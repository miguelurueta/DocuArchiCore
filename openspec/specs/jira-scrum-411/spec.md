# jira-scrum-411 Specification

## Purpose
TBD - created by archiving change scrum-411-api-editor-recupera-imagen. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Contrato HTTP binario autenticado
El sistema MUST exponer `GET /api/gestor-documental/editor/images/{imageUid}/content` bajo `[Authorize]`. Un éxito MUST ser contenido binario y MUST NOT usar `AppResponses<T>`, Base64 ni JSON.

#### Scenario: Imagen válida
- **WHEN** un JWT válido solicita una imagen activa de su empresa
- **THEN** responde `200` con los bytes originales, `Content-Length` real y MIME `image/png`, `image/jpeg` o `image/webp`

#### Scenario: Solicitud anónima
- **WHEN** falta o es inválido el Bearer token
- **THEN** el middleware responde `401` antes de leer la imagen

### Requirement: RQ-02 Identidad y normalización
El servicio MUST aceptar solamente `imageUid`, normalizar `Trim -> Guid.TryParse -> ToString("N").ToLowerInvariant()` y MUST NOT usar `imageId`, filename, path, URL, storage o documentId enviados por el cliente para seleccionar bytes.

#### Scenario: UID inválido
- **WHEN** el valor no representa un GUID
- **THEN** responde `400` con `GD_EDITOR_IMAGE_UID_INVALID` sin invocar el repository

### Requirement: RQ-03 Aislamiento por empresa
La API MUST obtener `defaulalias` exclusivamente mediante `IClaimValidationService` y el repository MUST consultar solamente esa base. El UID por sí solo MUST NOT conceder acceso.

#### Scenario: Imagen de otra empresa
- **WHEN** el UID existe únicamente en otra base empresarial
- **THEN** responde `404` sin revelar su existencia

### Requirement: RQ-04 Disponibilidad e integridad
Una imagen es legible únicamente si hay exactamente una coincidencia activa, `StorageTypeCode == "db"`, bytes no vacíos y MIME permitido. Eliminada e inexistente MUST ser indistinguibles.

#### Scenario: Ausente o eliminada
- **WHEN** no existe una fila activa para el UID
- **THEN** responde `404` con `GD_EDITOR_IMAGE_NOT_FOUND`

#### Scenario: Storage no soportado
- **WHEN** la fila activa no usa storage `db`
- **THEN** responde `409` con `GD_EDITOR_IMAGE_STORAGE_UNSUPPORTED`

#### Scenario: Duplicidad o contenido inválido
- **WHEN** existen múltiples filas activas, los bytes están vacíos o el MIME no es permitido
- **THEN** responde `500` con `GD_EDITOR_IMAGE_CONTENT_INVALID` sin elegir arbitrariamente una fila

### Requirement: RQ-05 MIME y longitud
El servicio MUST normalizar `image/jpg` a `image/jpeg`, MUST NOT inferir MIME desde filename/extensión y MUST usar la longitud real del arreglo aunque difiera de `FileSize`.

#### Scenario: Tamaño persistido divergente
- **WHEN** `FileSize` no coincide con los bytes
- **THEN** entrega los bytes con longitud real y registra un warning sanitizado

### Requirement: RQ-06 Cache condicional y headers
La respuesta `200` MUST incluir `Content-Disposition: inline`, `X-Content-Type-Options: nosniff`, `Cache-Control: private, no-cache`, `Content-Security-Policy: default-src 'none'; sandbox` y `ETag: "{imageUid}"`. Un `If-None-Match` coincidente MUST producir `304` sólo después de autenticar y validar la imagen.

#### Scenario: ETag vigente
- **WHEN** la imagen sigue activa/autorizada y `If-None-Match` coincide
- **THEN** responde `304` sin cuerpo

### Requirement: RQ-07 Resultado interno y semántica de errores
El service MUST devolver un resultado interno tipado con estados `Success`, `ValidationError`, `NotFound`, `UnsupportedStorage`, `IntegrityError` e `InfrastructureError`; el controller MUST mapearlos a `200/304/400/404/409/500`.

#### Scenario: Falla de base de datos
- **WHEN** la consulta falla
- **THEN** responde `500` con `GD_EDITOR_IMAGE_READ_FAILED`, nunca `404`, lista vacía ni archivo vacío

### Requirement: RQ-08 Error envelope seguro
Todo error público MUST usar `AppResponses<T>`, `meta.requestId`, `meta.status`, `errors[].Code` y `errors[].UserMessage`. La sanitización MUST impedir SQL, rutas, alias, secretos, tokens, connection strings, stack trace y `ex.Message` crudo.

#### Scenario: Excepción técnica sensible
- **WHEN** una dependencia produce detalle sensible
- **THEN** el frontend recibe sólo el descriptor seguro y el detalle técnico queda limitado al log backend

### Requirement: RQ-09 Acceso a datos focal
El repository MUST usar `DapperCrudEngine + QueryOptions`, proyección explícita de columnas reales a propiedades C#, filtro parametrizado por `image_uid`, `deleted_at IS NULL`, límite suficiente para detectar duplicados y cero mutaciones.

#### Scenario: Dos filas activas
- **WHEN** la consulta retorna dos coincidencias
- **THEN** el repository informa duplicidad y no usa `FirstOrDefault()`/`LIMIT 1`

### Requirement: RQ-10 DI y arquitectura
Controller, service y repository MUST permanecer separados y registrarse exactamente una vez en `GestorDocumentalServiceCollectionExtensions`; `Program.cs` MUST limitarse a `AddGestorDocumental(builder.Configuration)` para esta capacidad.

#### Scenario: Resolución de dependencias
- **WHEN** se construye el host de API
- **THEN** todas las dependencias del caso de uso se resuelven sin registros nuevos directos en `Program.cs`

### Requirement: RQ-11 Compatibilidad del editor
Upload MUST conservar `StorageTypeCode="db"` y `PublicUrl=null`; full-save/resolve MUST conservar sus contratos y ningún listado MUST incorporar bytes.

#### Scenario: Ciclo Tiptap
- **WHEN** upload retorna un UID, full-save lo vincula y resolve devuelve metadata
- **THEN** el frontend obtiene bytes por el endpoint autenticado con Axios `responseType: "blob"`, crea un ObjectURL temporal y lo revoca

### Requirement: RQ-12 Verificación y documentación
El cambio MUST incluir pruebas de controller/contrato, service, repository, errores/sanitización, DI y regresión; MUST documentar contrato frontend, seguridad, riesgos, pruebas y diagramas Mermaid. Se aplica `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Validación del cambio
- **WHEN** se ejecutan build, tests focales, suite completa, inventario E2E, prompt review y `git diff --check`
- **THEN** la evidencia registra comandos, exit codes, conteos, fallos y cualquier impedimento real sin presentarlo como completado

### Requirement: RQ-13 Trazabilidad estructural de documentación
La documentación MUST declarar el alcance revisado, inventariar endpoints, clases, interfaces, métodos y DTOs implementados, y mantener un inventario explícito de los cuatro diagramas requeridos. Una prueba automática MUST comprobar archivos y sintaxis Mermaid soportada, rutas fuente, tipos compilados, propietarios, sobrecargas, parámetros, retornos y propiedades; sólo los símbolos marcados `[EXTERNAL]` o `[CONCEPT]` quedan excluidos de resolución contra código.

#### Scenario: Diagrama o firma desactualizados
- **WHEN** falta un diagrama requerido o una referencia deja de coincidir con el assembly compilado
- **THEN** la prueba documental falla indicando archivo, símbolo y motivo

#### Scenario: Alcance de la prueba
- **WHEN** la prueba documental pasa
- **THEN** demuestra existencia y correspondencia estructural, pero no afirma por sí sola fidelidad conductual completa ni cobertura total de casos de uso

### Requirement: RQ-14 E2E live y concurrencia
El cambio MUST disponer de una prueba live que autentique contra la API real, resuelva la base empresarial desde el JWT, use una fixture real o reversible y valide `401`, `400`, `404`, contenido `200`, ETag `304` y lecturas concurrentes sin escrituras de negocio. La evidencia MUST registrar resultados fallidos y bloqueos reales sin convertirlos en éxito.

#### Scenario: Lecturas concurrentes
- **WHEN** se ejecutan entre 2 y 50 lecturas simultáneas de una imagen válida, alternando lectura normal y ETag vigente
- **THEN** todas responden con bytes `200` o `304` según corresponda, sin corrupción, respuestas `500` ni modificación de la fila

#### Scenario: Esquema desplegado incompatible
- **WHEN** el repository genera columnas que no existen en la base empresarial real
- **THEN** la prueba falla, conserva el status HTTP observado y registra la divergencia de nombres sin exponer credenciales, alias, UID completo ni bytes

