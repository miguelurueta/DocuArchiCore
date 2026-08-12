# Componentes

```mermaid
classDiagram
  class opsxj_ps1 {
    +Invoke-ValidationEvidence()
    +Invoke-OrchestrateArchive()
    +Invoke-PreparedArchiveResume()
    +Invoke-OrchestrateStatus()
  }
  class ValidationEvidence {
    issueKey
    changeName
    commitSha
    checks
    result
  }
  class ArchiveState {
    state
    worktreePath
    prUrl
    archiveCommitSha
  }
  class FlowMetrics {
    flowRunId
    phases
  }
  opsxj_ps1 --> ValidationEvidence
  opsxj_ps1 --> ArchiveState
  opsxj_ps1 --> FlowMetrics
```
