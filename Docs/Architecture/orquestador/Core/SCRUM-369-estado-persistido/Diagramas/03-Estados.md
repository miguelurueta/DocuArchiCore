# Estados

```mermaid
stateDiagram-v2
  [*] --> planned
  planned --> pr_created
  pr_created --> ci_pending
  ci_pending --> ready_to_merge
  ci_pending --> ci_failed
  ready_to_merge --> merged
  planned --> waiting_dependencies
  waiting_dependencies --> pr_created
  planned --> not_required
  ci_failed --> blocked
```
