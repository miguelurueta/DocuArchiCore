# Estados de archive

```mermaid
stateDiagram-v2
  [*] --> prepared
  prepared --> archive_pr_pending
  archive_pr_pending --> ci_pending
  ci_pending --> ready_to_merge: checks PASS
  ready_to_merge --> remote_verification_pending: merge solicitado
  remote_verification_pending --> completed: archive remoto verificado
  ci_pending --> ci_pending: resume
  completed --> completed: resume idempotente
```
