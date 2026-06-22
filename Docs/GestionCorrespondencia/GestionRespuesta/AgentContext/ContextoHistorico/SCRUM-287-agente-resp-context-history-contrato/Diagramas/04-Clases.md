# Clases

```mermaid
classDiagram
    class RespuestaHistoricalContextController
    class IRespuestaHistoricalContextService
    class RespuestaHistoricalContextService
    class IRespuestaHistoricalContextReadRepository
    class RespuestaHistoricalContextReadRepository
    class RespuestaHistoricalContextRequestDto
    class RespuestaHistoricalContextResponseDto
    class RespuestaHistoricalContextReadModel

    RespuestaHistoricalContextController --> IRespuestaHistoricalContextService
    IRespuestaHistoricalContextService <|.. RespuestaHistoricalContextService
    RespuestaHistoricalContextService --> IRespuestaHistoricalContextReadRepository
    IRespuestaHistoricalContextReadRepository <|.. RespuestaHistoricalContextReadRepository
    RespuestaHistoricalContextService --> RespuestaHistoricalContextResponseDto
    RespuestaHistoricalContextReadRepository --> RespuestaHistoricalContextReadModel
    RespuestaHistoricalContextController --> RespuestaHistoricalContextRequestDto
```
