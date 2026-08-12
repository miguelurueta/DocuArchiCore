# Estados

```mermaid
stateDiagram-v2
  [*] --> archive_pr_pending
  archive_pr_pending --> ci_pending
  ci_pending --> ready_to_merge
  ready_to_merge --> remote_verification_pending
  remote_verification_pending --> completed
```
