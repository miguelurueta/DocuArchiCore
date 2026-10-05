# SCRUM-411 — Lectura autenticada de imágenes del editor

## Objetivo

Exponer los bytes originales de una imagen activa almacenada en `ra_editor_document_images` mediante `GET /api/gestor-documental/editor/images/{imageUid}/content`.

## Repos

Implementación en `MiApp.Repository`, `MiApp.Services` y `DocuArchi.Api`; pruebas, OpenSpec y documentación en `DocuArchiCore`. `MiApp.DTOs` y `MiApp.Models` no cambian.

## Endpoint

`GET /api/gestor-documental/editor/images/{imageUid}/content`, autenticado con Bearer.

## Alcance

- JWT obligatorio y empresa obtenida exclusivamente del claim `defaulalias`.
- Lectura por UID GUID, no por ID, nombre, ruta, URL ni documento.
- Éxito binario PNG/JPEG/WebP; errores con `AppResponses<T>` seguro.
- Inexistente y eliminada producen el mismo `404`.
- Upload, full-save, resolve y `PublicUrl=null` no cambian.

## Flujo compatible

`guardar-imagen → imageUid → Tiptap conserva metadata → full-save sincroniza UIDs → resolve recupera HTML/metadata → GET content recupera Blob autenticado`.

## Riesgo residual

La frontera v1 autoriza por empresa y UID opaco, no por vínculo documental. Esto permite leer una imagen todavía no vinculada entre upload y full-save. Una política futura de propietario/estado temporal debe diseñarse sin romper ese intervalo.
