# Modelo de requerimientos

## Requerimientos funcionales

| Id | Requerimiento | Validacion |
| --- | --- | --- |
| RF-01 | Consultar anexos de una respuesta radicada por id. | Filtro `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`. |
| RF-02 | Mantener contrato legacy. | `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>`. |
| RF-03 | Exponer contrato canonico paginado. | `DocumentoAdjuntoRespuestaRadicadoListDto`. |
| RF-04 | Aplicar claims obligatorios. | `defaulalias` y `usuarioid`. |
| RF-05 | Normalizar paginacion y sort. | page 1, pageSize 25, max 100, sort allowlist. |

## Requerimientos tecnicos

- Cumple `openspec/context/OPSXJ_BACKEND_RULES.md`.
- No crea modelos en `MiApp.Models`; el cambio es de DTO/consulta.
- No reutiliza `ListaDocumentosRadicados`.
- DI del componente queda en extension method.

## Fuera de alcance

- Descarga o visualizacion binaria del archivo.
- Eliminacion de anexos.
- Cambios de esquema de base de datos.
