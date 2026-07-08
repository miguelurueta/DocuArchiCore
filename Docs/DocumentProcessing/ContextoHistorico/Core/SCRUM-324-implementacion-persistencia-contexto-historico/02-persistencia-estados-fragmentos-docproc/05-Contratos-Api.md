# Contratos API

## API Publica

No aplica. SCRUM-324 no crea ni modifica controller publico.

## Contrato Interno

```csharp
Task<RespuestaHistoricalDocumentProcessingPersistenceResult> PersistAsync(
    RespuestaHistoricalDocumentProcessingPersistenceRequest request,
    CancellationToken cancellationToken);
```

Campos minimos de request:

| Campo | Tipo | Obligatorio | Uso |
|---|---|---|---|
| IdRespuestaRadicado | long | Si | Trazabilidad funcional |
| DocumentContextId | long? | Si | FK logica para fragmentos |
| OperationId | string | Si | Trazabilidad Document Processing |
| StableSourceId | string | Si | Hashes y deduplicacion |
| DocprocJobId | long? | No | Referencia cruzada |
| ProcessorType | string? | No | Diagnostico |
| ProcessorJobId | long? | No | Diagnostico |
| DocumentProcessingStatus | string | Si | Mapeo de estado |
| ExtractedText | string? | Solo ready | Fuente de fragmentos |
| UsuarioId | int | Si | Observabilidad |
| RequestId | string | Si | Observabilidad |
| DefaultDbAlias | string | Si | Conexion tenant |

## AppResponses

No aplica contrato HTTP. Los repositories internos conservan `AppResponses<T>` segun patron existente.
