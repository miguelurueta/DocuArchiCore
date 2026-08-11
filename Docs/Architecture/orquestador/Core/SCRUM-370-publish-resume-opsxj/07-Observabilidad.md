# Observabilidad

Cada transición `orchestrate_publish_resume_transition` registra:

```text
flowRunId, repo, pr, sha, dependency, durationMs, errorCode, metaStatus
```

La reconciliación usa timeout de 30 segundos y máximo tres intentos para fallos transitorios. Los códigos `OPSXJ_GITHUB_TRANSIENT`, `OPSXJ_GITHUB_REMOTE_FAILURE` y `OPSXJ_VALIDATION_RERUN_UNAVAILABLE` tienen siguiente acción segura.
