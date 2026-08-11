# Estados

```mermaid
stateDiagram-v2
  [*] --> planned
  planned --> pr_created
  planned --> waiting_dependencies
  waiting_dependencies --> pr_created: dependencias merged
  pr_created --> ci_pending
  ci_pending --> ready_to_merge: checks success
  ci_pending --> ci_failed: check failure/skipped
  ready_to_merge --> merged: -AutoMerge
  ready_to_merge --> [*]: merge manual
  ci_failed --> ci_pending: -Resume
  planned --> blocked: GitHub/context error
```
