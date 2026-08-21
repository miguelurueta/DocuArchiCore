# Secuencia

```mermaid
sequenceDiagram
  participant P as PR
  participant D as detect-plan
  participant V as validación remota
  participant G as validation-gate
  P->>D: SHA y diff
  D->>V: unidad nueva si procede
  V-->>G: atestación schema 2
  D-->>G: plan normalizado
  G-->>P: éxito o código de bloqueo
```
