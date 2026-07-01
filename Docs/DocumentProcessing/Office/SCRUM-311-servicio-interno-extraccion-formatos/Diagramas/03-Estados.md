# Estados

```text
queued -> processing -> ready
queued -> processing -> unsupported
queued -> processing -> low_quality
queued -> processing -> converter_unavailable
queued -> processing -> failed
```

`ready` solo aplica si la calidad textual fue valida y la persistencia de artefacto/chunks fue exitosa.
