# Clases

```mermaid
classDiagram
    class RespuestaHistoricalContextIndexacionController
    class IRespuestaHistoricalContextIndexacionAdminService
    class RespuestaHistoricalContextIndexacionAdminService
    class IRespuestaHistoricalBackfillService
    class IRespuestaHistoricalIncrementalService
    class IRespuestaHistoricalIndexOperationRepository
    class IRespuestaHistoricalContextEventRepository
    class IRespuestaHistoricalContextCheckpointRepository
    class RespuestaHistoricalIndexacionOperationResponseDto
    class RespuestaHistoricalIndexacionStatusResponseDto

    RespuestaHistoricalContextIndexacionController --> IRespuestaHistoricalContextIndexacionAdminService
    IRespuestaHistoricalContextIndexacionAdminService <|.. RespuestaHistoricalContextIndexacionAdminService
    RespuestaHistoricalContextIndexacionAdminService --> IRespuestaHistoricalBackfillService
    RespuestaHistoricalContextIndexacionAdminService --> IRespuestaHistoricalIncrementalService
    RespuestaHistoricalContextIndexacionAdminService --> IRespuestaHistoricalIndexOperationRepository
    RespuestaHistoricalContextIndexacionAdminService --> IRespuestaHistoricalContextEventRepository
    RespuestaHistoricalContextIndexacionAdminService --> IRespuestaHistoricalContextCheckpointRepository
    RespuestaHistoricalContextIndexacionAdminService --> RespuestaHistoricalIndexacionOperationResponseDto
    RespuestaHistoricalContextIndexacionAdminService --> RespuestaHistoricalIndexacionStatusResponseDto
```
