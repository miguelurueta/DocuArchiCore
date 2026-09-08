# Resumen

## Objetivo

Implementar el nucleo backend de extraccion documental para Contexto Historico de respuestas, orientado a worker/indexacion y no a ejecucion masiva desde API online.

## Alcance

- Resolver documentos fisicos por `stable_source_id` ya indexado.
- Reutilizar metadata documental, rutas activas y politica legacy de carpetas.
- Extraer texto de TXT y PDF cuando el archivo esta dentro del limite configurado.
- Fragmentar texto con `fragment_id` estable.
- Calcular hash SHA-256 del archivo.
- Persistir estado y fragmentos en el indice documental historico.
- Marcar imagenes como `pending_ocr`.
- Marcar formatos office/no soportados como `unsupported`.

## Fuera De Alcance

- No crea controller ni endpoint publico.
- No ejecuta OCR.
- No devuelve bytes, URLs temporales, paths fisicos ni texto completo por API.
- No modifica `DapperCrudEngine`.
- No modifica workflows de GitHub Actions.

## Ruta Canonica

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-291-agente-resp-context-history-extraccion-documental/`

