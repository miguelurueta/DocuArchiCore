# Clases y relaciones

```mermaid
classDiagram
  class OrchestrationState {
    +schemaVersion
    +issueKey
    +changeName
    +repos[]
    +archive
  }
  class RepoState {
    +name
    +dependsOn[]
    +pr
    +validation
    +merge
  }
  class SyncProjection {
    +Update-SyncFromOrchestrationState()
  }
  OrchestrationState "1" --> "many" RepoState
  OrchestrationState --> SyncProjection
```
