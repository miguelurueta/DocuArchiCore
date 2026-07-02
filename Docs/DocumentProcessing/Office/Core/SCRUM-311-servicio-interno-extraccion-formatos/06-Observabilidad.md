# Observabilidad

## Eventos principales

- `office_extraction_completed`
- `office_extraction_failed`
- `office_artifact_created`
- `office_text_chunks_created`

## Campos obligatorios

- `requestId`
- `usuarioId`
- `operationId`
- `stableSourceId`
- `extension`
- `provider`
- `officeJobId`
- `artifactId`
- `chunkCount`
- `textLength`
- `durationMs`
- `errorCode`
- `metaStatus`

## Restricciones

No registrar en logs:

- contenido documental completo,
- tokens,
- passwords,
- connection strings,
- SQL sensible.
