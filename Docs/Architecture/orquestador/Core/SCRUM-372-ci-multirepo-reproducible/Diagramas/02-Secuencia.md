# Secuencia

```mermaid
sequenceDiagram
  participant CI as GitHub Actions
  participant M as Manifest
  participant W as Workspace
  CI->>M: valida catálogo/SHAs
  M->>W: materializa y checkout --detach
  W->>CI: HEADs exactos
  CI->>CI: restore y build solución
```
