# Responsabilidades propuestas
```mermaid
classDiagram
  class RespuestaHistoricalContextResponseDto
  class AgentContextEnvelope
  class SourceRef
  class IAgentContextSourceResolver
  class IAgentContextEvidenceRepository
  class IAgentContextSourceAuthorization
  RespuestaHistoricalContextResponseDto o-- AgentContextEnvelope
  AgentContextEnvelope o-- SourceRef
  IAgentContextSourceResolver --> IAgentContextEvidenceRepository
  IAgentContextSourceResolver --> IAgentContextSourceAuthorization
```
