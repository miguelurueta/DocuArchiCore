# Componentes

```mermaid
classDiagram
  class InvokeOrchestratePublishResume
  class OrchestrationState
  class PullRequestSnapshot
  class GitHubApi
  class SyncProjection
  InvokeOrchestratePublishResume --> OrchestrationState
  InvokeOrchestratePublishResume --> PullRequestSnapshot
  PullRequestSnapshot --> GitHubApi
  InvokeOrchestratePublishResume --> SyncProjection
```
