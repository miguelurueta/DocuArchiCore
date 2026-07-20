# Flujo Optimizado

## Publish

```mermaid
sequenceDiagram
    participant CLI as opsxj publish
    participant OS as OpenSpec
    participant GH as GitHub
    participant RV as repo-visibility

    CLI->>CLI: preflight gates
    CLI->>OS: leer sync.md
    alt TemporaryPublicRepos
        CLI->>RV: abrir ventana publica
    end
    CLI->>GH: crear PR solo si hay diff real
    CLI->>OS: actualizar sync.md
    alt TemporaryPublicRepos
        CLI->>RV: restaurar privado
    end
    CLI->>CLI: emitir Timing summary
```

## Archive

```mermaid
sequenceDiagram
    participant CLI as opsxj archive
    participant GH as GitHub
    participant OS as OpenSpec
    participant JIRA as Jira

    CLI->>CLI: preflight gates
    CLI->>GH: validar PRs mergeados
    CLI->>CLI: cleanup pre-archive
    CLI->>OS: openspec archive
    CLI->>CLI: eliminar active change si quedo duplicado
    CLI->>JIRA: transicionar a Done
    CLI->>CLI: cleanup final
```

## Status

```mermaid
stateDiagram-v2
    [*] --> ActiveLookup
    ActiveLookup --> Active: openspec/changes/<change> existe
    ActiveLookup --> ArchiveLookup: active no existe
    ArchiveLookup --> Archived: archive/<date>-<change> existe
    ArchiveLookup --> NotStarted: no existe active ni archive
```
