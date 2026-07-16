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
  class RespuestaHistoricalSourceDto

  RespuestaHistoricalContextController --> IRespuestaHistoricalContextService
  IRespuestaHistoricalContextService <|.. RespuestaHistoricalContextService
  RespuestaHistoricalContextService --> IRespuestaHistoricalContextReadRepository
  IRespuestaHistoricalContextReadRepository <|.. RespuestaHistoricalContextReadRepository
  RespuestaHistoricalContextResponseDto --> RespuestaHistoricalSourceDto
```
