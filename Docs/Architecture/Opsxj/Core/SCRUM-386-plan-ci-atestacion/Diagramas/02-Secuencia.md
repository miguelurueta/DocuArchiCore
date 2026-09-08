# Secuencia

```mermaid
sequenceDiagram
  participant P as PR/push
  participant D as Detector
  participant A as Artifact
  participant V as Validador
  P->>D: base/head, manifest, diff
  D->>A: busca atestación compatible
  alt Unidad nueva
    D->>V: plan inmutable
    V-->>A: atestación remota
  else Evidencia permitida
    D-->>P: gate ligero reutiliza evidencia
  end
```
