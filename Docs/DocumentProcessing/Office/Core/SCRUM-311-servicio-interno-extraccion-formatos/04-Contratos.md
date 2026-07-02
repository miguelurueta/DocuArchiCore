# Contratos internos

## OfficeExtractionRequest

Campos principales:

- `OperationId`
- `StableSourceId`
- `InputFilePath`
- `InputFileHash`
- `InputFileSizeBytes`
- `FileExtension`
- `RequestedProfileKey`
- `UsuarioId`
- `Usuario`
- `RequestId`
- `DefaultDbAlias`
- `Context`
- `Metadata`

## OfficeExtractionResult

Campos principales:

- `Success`
- `OfficeJobId`
- `PlainTextArtifactId`
- `ChunkCount`
- `Status`
- `Provider`
- `ExtractedText`
- `TextLength`
- `SheetCount`
- `PageCount`
- `TextWasTruncated`
- `TextChunkingRecommended`
- `UsedLegacyConversion`
- `ConvertedFilePath`
- `ErrorCode`
- `UserMessage`
- `DurationMs`

## Persistencia

- `ra_office_job.text_length` guarda longitud y metadata, no texto completo.
- `ra_office_artifact` registra el artefacto `plain_text`.
- `ra_office_text_chunk` guarda segmentos indexables del texto.
