# Estados

```mermaid
stateDiagram-v2
  [*] --> Detectando
  Detectando --> Bloqueado: SHA/manifiesto/evidencia inválida
  Detectando --> UnidadNueva: perfil funcional
  Detectando --> Reutilizada: evidencia allowlisted compatible
  UnidadNueva --> Atestada: checks PASS
  UnidadNueva --> Bloqueado: check FAIL
  Reutilizada --> [*]
  Atestada --> [*]
  Bloqueado --> [*]
```
