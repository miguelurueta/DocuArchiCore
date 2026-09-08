# Secuencia

```mermaid
sequenceDiagram
  participant O as Operador
  participant X as OPSXJ
  participant G as GitHub
  participant J as Jira
  O->>X: archive -Resume -AutoMerge
  X->>X: localizar archive preparado
  X->>G: consultar PR y checks
  alt checks PASS
    X->>G: merge PR
    X->>G: verificar archive en main
    X->>J: confirmar Done
  else pendiente o fallo
    X-->>O: ci_pending/archive_pr_pending
  end
```
