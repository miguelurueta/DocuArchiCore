# Diagrama - Clases

```mermaid
classDiagram
    class RespuestaHistoricalContextGovernanceService {
        +EvaluateAsync(request)
        -CalculateStatus(evidence)
        -CalculateScores(evidence)
        -DetectMisclassification(candidates)
    }

    class RespuestaHistoricalContextGovernanceResult {
        +contextStatus
        +qualityScore
        +completenessScore
        +freshnessScore
        +classificationConfidence
        +possibleMisclassification
        +candidateTramites
    }

    class IRespuestaHistoricalContextRepository {
        +GetCandidatesAsync(queryOptions)
        +GetCheckpointAsync()
    }

    class RespuestaHistoricalGovernanceEvent {
        +requestId
        +idRespuestaRadicado
        +contextStatus
        +durationMs
        +errorCode
        +metaStatus
    }

    RespuestaHistoricalContextGovernanceService --> IRespuestaHistoricalContextRepository
    RespuestaHistoricalContextGovernanceService --> RespuestaHistoricalContextGovernanceResult
    RespuestaHistoricalContextGovernanceService --> RespuestaHistoricalGovernanceEvent
```

