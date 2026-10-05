## Context

- Jira issue key: SCRUM-411
- Jira summary: API-EDITOR-RECUPERA-IMAGEN
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-411

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTÓNICO - Lectura autenticada de imágenes del editor Tiptap ROL ESPERADO Actúa como arquitecto backend .NET senior y ejecutor multirrepositorio, experto en Core, JWT, entrega segura de binarios, MySQL, DapperCrudEngine, QueryOptions, AppResponses<T> , editor Tiptap y pruebas automatizadas. Implementa, verifica y documenta completamente esta capacidad. No entregues sólo análisis, pseudocódigo o propuesta. CONTEXTO Y FUENTE DE VERDAD Antes de cambiar código, inspecciona firmas, contratos, DI y pruebas vigentes en: DocuArchi.Api/Controllers/GestorDocumental/Editor/
  GuardaEditorImageController.cs
  FullSaveEditorDocumentController.cs
  ResolveEditorDocumentController.cs
  SolicitaEditorDocumentByIdController.cs
MiApp.Services/Service/GestorDocumental/Editor/
MiApp.Repository/Repositorio/GestorDocumental/Editor/
MiApp.Models/Models/GestorDocumental/Editor/RaEditorDocumentImage.cs
MiApp.DTOs/DTOs/GestorDocumental/Editor/
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
DocuArchiCore/Docs/GestorDocumental/Editor/ Hechos verificados: POST /api/gestor-documental/editor/guardar-imagen
  guarda en ra_editor_document_images.ImageBytes;
  genera ImageUid como Guid formato N;
  retorna StorageTypeCode="db" y PublicUrl=null.

POST /api/gestor-documental/editor/document/full-save
  persiste documento y sincroniza el conjunto completo ImageUids.

GET /api/gestor-documental/editor/document/resolve
  recupera HTML y metadata, pero no bytes ni URL de lectura. La recomendación histórica publicUrl ?? imageUid es incorrecta: imageUid identifica el recurso, no es URL. Si el código difiere, localiza el equivalente vigente y documenta la diferencia; no crees duplicados por falta de búsqueda. OBJETIVO Implementar: GET /api/gestor-documental/editor/images/{imageUid}/content Debe recuperar con autenticación el binario de una imagen activa en ra_editor_document_images , usando imageUid como identidad y defaulalias del JWT como frontera de empresa. Debe: devolver bytes reales con MIME correcto, nunca Base64 ni JSON en éxito; impedir lectura anónima y cruce entre empresas; excluir imágenes eliminadas; diferenciar validación, autenticación, ausencia, conflicto e infraestructura; permitir al frontend solicitar responseType:"blob" y crear un ObjectURL temporal; conservar los contratos públicos de upload, full-save y resolve ; mantener PublicUrl=null para storage DB protegido. Flujo: guardar-imagen -> imageUid
-> nodo Tiptap conserva imageUid como metadata
-> full-save envía todos los imageUids vigentes
-> resolve devuelve HTML + metadata
-> GET content con Bearer devuelve Blob
-> ObjectURL sólo en memoria y URL.revokeObjectURL al finalizar La ruta protegida no es publicUrl ni debe asignarse directamente a <img src> cuando la autenticación depende del interceptor Axios: una etiqueta img no adjunta automáticamente ese Bearer. ALCANCE MULTIRREPOSITORIO OBLIGATORIO Modificar sólo donde corresponda: DocuArchi.Api: controller HTTP, autorización, headers, status y DI.
MiApp.Services: validación, reglas, errores y resultado tipado.
MiApp.Repository: consulta focal por ImageUid.
MiApp.Models o MiApp.DTOs: modelo interno mínimo para bytes/metadata.
DocuArchiCore/tests: pruebas unit, focal, contract, integración y regresión.
DocuArchiCore/Docs: contrato frontend, arquitectura y evidencia. Rutas físicas canónicas obligatorias: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Para este caso, usar GestorDocumental/Editor o su subdivisión canónica. Piezas sugeridas: SolicitaEditorImageContentController
ServiceSolicitaEditorImageContent / IServiceSolicitaEditorImageContent
SolicitaEditorImageContentRepository / ISolicitaEditorImageContentRepository
resultado interno focal, sólo si RaEditorDocumentImage expone datos innecesarios Mantener interfaces específicas. No agregar lectura al repository de escritura sólo por comodidad. La DI debe vivir en: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs queda limitado a: builder.Services.Add<Modulo>(builder.Configuration); Las llamadas AddScoped , AddTransient , AddSingleton y dependencias de repositories quedan prohibidas directamente dentro del composition root. Registrar cada dependencia una sola vez en la extensión modular, sin refactor masivo. CONTRATO HTTP OBLIGATORIO Request GET /api/gestor-documental/editor/images/{imageUid}/content
Authorization: Bearer {token} imageUid es obligatorio: GUID hexadecimal de 32 caracteres, formato N . Normalizar Trim -> Guid.TryParse -> ToString("N").ToLowerInvariant() . No aceptar desde el cliente imageId , alias, nombre, ruta, storage, MIME, publicUrl ni documentId para decidir qué bytes devolver. Respuesta 200 HTTP/1.1 200 OK
Content-Type: image/png | image/jpeg | image/webp
Content-Length: {longitud real}
Content-Disposition: inline
X-Content-Type-Options: nosniff
Cache-Control: private, no-cache
ETag: "{imageUid}"

{bytes originales} Reglas: éxito mediante FileContentResult o equivalente, no AppResponses<T> ; errores mediante AppResponses<T> y patrón enterprise definido abajo; no Base64, data , JSON, application/octet-stream ni attachment; Content-Length usa la longitud real del array; MIME permitido: PNG, JPEG y WebP; normalizar image/jpg a image/jpeg ; no inferir MIME por extensión ni reflejar filename sin necesidad; no cargar copias innecesarias en memoria. Si If-None-Match coincide y la imagen sigue activa y autorizada, retornar 304 . Autenticación, empresa y estado se validan antes; ETag no autoriza. No implementar Range en v1: el upload limita a 5 MiB. Ejemplo frontend: const response = await clienteApi.get<Blob>(
  `/api/gestor-documental/editor/images/${encodeURIComponent(imageUid)}/content`,
  { responseType: "blob" }
);
const objectUrl = URL.createObjectURL(response.data);
// No persistir objectUrl. Revocarlo al reemplazar/desmontar. ARQUITECTURA Y RESPONSABILIDADES SolicitaEditorImageContentController
  -> IClaimValidationService: defaulalias confiable
  -> IServiceSolicitaEditorImageContent
     -> valida/normaliza UID
     -> ISolicitaEditorImageContentRepository
        -> ra_editor_document_images
     -> valida estado, storage, MIME, bytes y tamaño
  -> FileContentResult / 304 / error tipado Resultado interno mínimo: ImageUid, ContentType, FileSize, StorageTypeCode, ImageBytes, DeletedAt
Status: Success | ValidationError | NotFound | UnsupportedStorage |
        IntegrityError | InfrastructureError No ampliar el DTO público de upload ni agregar bytes a resolve o consulta de documento. Controller declarar [ApiController] , [Authorize] y ruta exacta; validar route, claims y propagar CancellationToken ; delegar a service/use case; mapear resultado a 200/304/400/403/404/409/500 ; establecer headers y devolver archivo en éxito; no SQL en controller; no acceso directo a repositories o repositorios desde controller; no contener reglas de persistencia/storage. Service validar UID y alias; aplicar reglas de disponibilidad/integridad; normalizar MIME; devolver resultado interno tipado, no IActionResult ; propagar cancelación; traducir fallos sin exponer detalles técnicos. Repository lectura parametrizada focal con DapperCrudEngine + QueryOptions ; alias únicamente del claim validado; distinguir cero filas, duplicidad y fallo de BD; no decidir HTTP, registrar bytes ni mutar datos. REGLAS DE NEGOCIO Una imagen es legible si: UID válido y coincidente
DeletedAt == null
StorageTypeCode == "db"
ImageBytes no nulo ni vacío
ContentType permitido Caso Resultado 0 coincidencias 404 imagen eliminada 404 , indistinguible de inexistente 1 imagen válida 200 UID duplicado 500 ; nunca elegir primera storage diferente de DB 409 ; no leer path ni redirigir DB con bytes nulos/vacíos 500 MIME no permitido 500 ; no octet-stream FileSize diferente warning sanitizado y usar longitud real El endpoint no crea vínculos ni modifica documentos/ DeletedAt . Debe permitir imágenes aún no vinculadas, porque upload ocurre antes de full-save . El GUID no es autorización: JWT y aislamiento por alias son obligatorios. SEGURIDAD Y AUTORIZACIÓN [Authorize] activo, nunca comentado; obtener defaulalias mediante IClaimValidationService o equivalente; no aceptar alias/usuario desde request; consultar exclusivamente la base de la empresa autenticada; no buscar el UID en otras empresas; no usar UID como única prueba de acceso ni incluir tokens en URL; no habilitar CORS global adicional; no revelar existencia en otra empresa; eliminado e inexistente producen el mismo 404 ; headers mínimos: nosniff , private, no-cache y Content-Security-Policy: default-src 'none'; sandbox . Frontera mínima v1: JWT válido + defaulalias válido + base de empresa + UID opaco No exigir vínculo activo: bloquearía imágenes entre upload y full-save . Investigar si existe autorización real reutilizable que no rompa imágenes pendientes. Si no existe, documentar el riesgo residual por empresa y proponer aparte propietario/estado temporal o autorización documental. No inventar controles inexistentes. ERRORES Y SEMÁNTICA HTTP HTTP Uso 200 Binario activo y consistente. 304 ETag vigente tras autenticación y validación. 400 UID/claim inválido según convención. 401 JWT ausente, inválido o expirado. 403 Sin acceso, si existe política aplicable. 404 Inexistente o eliminada. 409 Storage no soportado. 500 Integridad o infraestructura. Códigos: GD_EDITOR_IMAGE_UID_INVALID
GD_EDITOR_IMAGE_NOT_FOUND
GD_EDITOR_IMAGE_STORAGE_UNSUPPORTED
GD_EDITOR_IMAGE_CONTENT_INVALID
GD_EDITOR_IMAGE_READ_FAILED Usar o extender, sin duplicar: ErrorCatalog: códigos y descriptores.
ErrorDescriptor: Code, Type, Field, UserMessage, HttpStatus, MetaStatus.
ErrorResponseFactory: construye AppResponses<T>, AppError y AppMeta.
Sanitizacion: elimina SQL, rutas, secretos, stack trace y detalle técnico. Nombres focales aceptables si no hay abstracción compatible: EditorImageContentErrorCatalog
EditorImageContentErrorDescriptor
EditorImageContentErrorResponseFactory Primero localizar con rg ; crear pruebas del catálogo, descriptor y factory. Todo error público exige: meta.requestId confiable
meta.status = MetaStatus estable
errors[].Code funcional estable
errors[].UserMessage seguro y accionable No exponer ex.Message crudo hacia el frontend. El detalle técnico queda sólo en logs backend autorizados. La Sanitizacion cubre SQL, parámetros, rutas, alias, secretos, tokens, passwords, connection strings, stack trace y ex.Message. No convertir fallo de BD en 404/400 , lista vacía o archivo vacío; no retornar 200 con success=false . ACCESO A DATOS query parametrizada por UID; DefaultAlias sólo del claim; filtrar DeletedAt IS NULL con el mecanismo real del engine; seleccionar columnas requeridas; no SELECT * si hay proyección; no buscar primero por ImageId , filename o URL; detectar duplicados, no FirstOrDefault() ni LIMIT 1 silencioso; propagar CancellationToken donde el stack lo soporte; no SQL concatenado ni Entity Framework; no transacción, N+1, auditoría o mutación; verificar índice/unicidad de ImageUid ; no corregir datos ni crear índice sin precheck. RESTRICCIONES CRÍTICAS Prohibido: bytes en JSON/AppResponses exitoso o Base64; imageUid como URL o modificación artificial de PublicUrl ; quitar autorización o aceptar alias del cliente; leer eliminadas, StoragePath o redirects; inferir MIME por extensión u ocultarlo como octet-stream; exponer SQL, paths, stack, alias, secretos o mensajes técnicos; registrar bytes, JWT, Authorization, HTML o blob URL; seleccionar arbitrariamente duplicados; cambiar upload, full-save o resolve sin evidencia; crear tablas, dependencias o refactors ajenos; dejar bypass, mock o fake en producción. OBSERVABILIDAD Logs estructurados mínimos: requestId, usuarioId, imageUidHash, storageTypeCode, contentType,
fileSizePersistido, fileSizeReal, httpStatus, errorCode,
fase/stage, durationMs, metaStatus No registrar UID completo si es sensible. usuarioId procede de claim confiable. Aplicar Sanitizacion. Prohibido registrar: tokens
passwords
connection strings
contenido documental
SQL sensible
Authorization/JWT
ImageBytes/Base64
URL blob Information : inicio/éxito resumido. Warning : validación, 404, storage o tamaño. Error : duplicidad, integridad o infraestructura con stack sólo en backend. Evitar logs duplicados por capa. PRUEBAS OBLIGATORIAS Contrato/controller ruta/verbo exactos, [Authorize] efectivo y anónimo 401 ; claim inválido controlado; UID inválido 400 sin repository; 200 con bytes/MIME exactos, no JSON/Base64; image/jpg -> image/jpeg ; headers, ETag y 304 sólo tras validar acceso/estado; 404 , 409 , 500 correctos sin detalles internos. Service/repository normalización UID y validación alias; PNG/JPEG/WebP activos; inexistente/eliminada; storage no DB; bytes vacíos; MIME inválido; mismatch de tamaño usa longitud real y warning; excepción -> InfrastructureError ; cancelación se propaga; query parametrizada y aislamiento entre empresas; cero filas distinto de fallo BD; duplicados no se ocultan; bytes no se alteran y lectura no muta; integración o skip explícito justificado. Regresión/seguridad alias del request no cambia empresa; inexistente/eliminado son indistinguibles; no datos sensibles en logs/errores; sin path traversal porque no se usa StoragePath ; no rompe upload, full-save , resolve, documentId ni limpieza; no agrega bytes a listados y conserva límite upload 5 MiB. Ejecutar: dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~EditorImageContent|FullyQualifiedName~GuardaEditorImage|FullyQualifiedName~FullSaveEditorDocument|FullyQualifiedName~ResolveEditorDocument"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj Reportar comando, exit code, cantidad de pruebas y fallos. Distinguir fallos nuevos de preexistentes. Probar ciclo HTTP: upload PNG, capturar UID, leer con Bearer, comparar bytes/MIME, verificar 401 , verificar 404 eliminada y revertir fixture. Antes de E2E, ejecutar e2e:inventory o exploración en Tools/e2e-agent/ ; registrar evidencia y ejecutar el caso viable o justificar formalmente el impedimento. DOCUMENTACIÓN TÉCNICA OBLIGATORIA Flujo obligatorio: ubicar documentación existente por endpoint, controller, service, repository, tabla y SCRUM-141/144/148/154; actualizar documentación existente afectada; enlazarla con la nueva; si no se encuentra o es ambigua, solicitar ruta al usuario; no crear fuente paralela. Patrón canónico: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Ruta concreta si se confirma que no existe otra canónica: Docs/GestorDocumental/Editor/ImageContent/Core/
  SCRUM-000-lectura-contenido-imagen-editor/ Crear/actualizar: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Seguridad-Y-Autorizacion.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Actualizar Docs/GestorDocumental/Editor/SCRUM-141-Integracion-Frontend.md : sustituir publicUrl ?? imageUid por responseType:"blob" -> ObjectURL temporal . Documentar contrato/curl/Axios, estados/códigos, aislamiento, diferencia UID/publicUrl/blob, ciclo upload/full-save/resolve, ETag/cache, headers, riesgo residual, pruebas y compatibilidad. Cada función pública nueva o modificada debe documentar funciones, parámetros, retorno, errores, ruta, namespace, responsabilidad, dependencias, observabilidad y prueba. Diagramas con Mermaid válido. SWAGGER/OPENAPI Documentar ruta, UID, Bearer, 200 binario con MIME permitidos, 304/400/401/403/404/409/500 , envelopes de error, publicUrl=null y tag vigente. Usar XML/atributos compatibles. No cambiar Swagger global ni política JSON. CRITERIOS DE ACEPTACIÓN Y DEFINICIÓN DE TERMINADO endpoint exacto implementado por controller -> service -> repository; JWT, claim y aislamiento entre empresas comprobados; bytes/MIME exactos; éxito binario, nunca Base64/AppResponses; eliminada/inexistente 404 ; storage/integridad diferenciados; headers/ETag seguros sin omitir autorización; UID no se usa como URL y PublicUrl no cambia; upload, full-save , sincronización, resolve y limpieza sin regresión; repository parametrizado, sin duplicados ocultos ni efectos laterales; ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion probados; DI modular registrada exactamente una vez; build, pruebas focales/unit/contract/integración/regresión y E2E aplicable ejecutados o formalmente justificados; Swagger, frontend docs, documentación técnica y diagramas completos; opsxj:prompt-review y git diff --check pasan; no secretos, binarios, artefactos temporales ni cambios ajenos. ENTREGABLE FINAL Reportar: resultado funcional; archivos por repositorio; decisiones; contrato HTTP; seguridad/MIME/cache/ETag; comandos, exit codes y pruebas; documentación; compatibilidad con el ciclo del editor; riesgos reales. No presentar trabajo pendiente como completado. INSTRUCCIÓN FINAL Implementa integralmente GET /api/gestor-documental/editor/images/{imageUid}/content , reutilizando ra_editor_document_images , aislando por defaulalias del JWT, devolviendo bytes con MIME seguro y excluyendo eliminadas. Mantén upload, full-save y resolve ; no conviertas UID en URL, no uses Base64, no declares pública la ruta protegida y no afirmes una autorización por recurso inexistente.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-411-api-editor-recupera-imagen.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |