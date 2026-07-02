# Secuencia

```text
Caller -> IOfficeExtractionService.ExtractAsync
IOfficeExtractionService -> IOfficeConfigurationResolver.ResolveAsync
IOfficeExtractionService -> IOfficeJobRepository.CreateQueuedJobAsync
IOfficeExtractionService -> IOfficeJobRepository.TryStartAsync
IOfficeExtractionService -> IOfficeTextExtractor.ExtractAsync
IOfficeExtractionService -> IOfficeTextQualityEvaluator.Evaluate
IOfficeExtractionService -> IOfficeArtifactStore.StoreAsync
IOfficeExtractionService -> IOfficeTextChunkService.ChunkAsync
IOfficeExtractionService -> IOfficeJobRepository.CompleteAsync
```
