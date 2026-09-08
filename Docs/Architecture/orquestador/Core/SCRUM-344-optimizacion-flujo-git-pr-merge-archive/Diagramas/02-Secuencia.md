# Secuencia

```mermaid
sequenceDiagram
    participant CLI as opsxj
    participant OS as OpenSpec
    participant GH as GitHub
    participant JIRA as Jira

    CLI->>OS: resolver active/archive
    CLI->>CLI: ejecutar gates
    CLI->>GH: publicar PRs con diff real
    CLI->>OS: archivar change
    CLI->>CLI: eliminar active duplicado
    CLI->>JIRA: transicionar si corresponde
    CLI->>CLI: cleanup final
```
