# Modelo de requerimientos y casos de uso

## Actores

- Usuario autenticado: aporta `defaulalias` para aislamiento y `usuarioid` para auditoría.
- Frontend del editor: resuelve, guarda y reutiliza `documentId`.
- MySQL de empresa: persiste documento, contexto e imágenes.

## CU-01 Resolver contenido inicial

- Precondiciones: JWT válido, contexto/entidad válidos, `idTareaWf > 0` cuando no existe documento.
- Flujo: controller valida alias; service resuelve contexto, confirma ausencia, obtiene contenido inicial, resuelve definición y devuelve versión usada.
- Alternos: un contexto legítimamente sin plantilla devuelve ID/versión `null`.
- Errores: pareja parcial o definición inexistente devuelve `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`.
- Resultado: `mode=initial`, `documentId=null`, HTML y metadatos coherentes.

## CU-02 Resolver documento existente

- Precondiciones: existe exactamente un contexto activo.
- Flujo: consulta por `contextCode + entityId`, carga documento e imágenes y resuelve el código de plantilla.
- Alternos: más de un documento activo devuelve conflicto.
- Resultado: `mode=existing`, mismo `documentId`, plantilla, versión, HTML e imágenes persistidos.

## CU-03 Crear documento

- Precondiciones: claims `defaulalias` y `usuarioid`, request válido y pareja de plantilla coherente.
- Flujo: resuelve contexto, guarda documento con actor como creador/actualizador, guarda contexto, sincroniza imágenes y confirma.
- Error: cualquier fallo hace rollback.
- Resultado: `data.documentId > 0`.

## CU-04 Actualizar documento

- Precondiciones: `documentId > 0` y pertenece a `contextCode + entityId`.
- Flujo: carga estado existente; conserva creador y plantilla; guarda contenido, contexto e imágenes; confirma.
- Alternos: omitir ambos campos de plantilla conserva la pareja; enviar otra pareja se rechaza.
- Errores: ID ajeno al contexto devuelve `GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH`.
- Resultado: mismo `documentId`, creador original y actualizador autenticado.

