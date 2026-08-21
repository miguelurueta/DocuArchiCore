# SCRUM-385 — Validación local canónica

`Tools/jira-open/ci-validate.ps1` es el punto de entrada local para validar una unidad de integración. Consume un `build-manifest` y un `validation-plan` versionados, valida sus contratos y produce un informe sanitizado con `origin=local_preflight`.

La salida local es preflight: no es atestación remota, no sustituye los checks de GitHub y no habilita por sí sola un merge. El perfil `docs` no ejecuta restore/build/tests; los perfiles restantes quedan explícitos en el plan y no se reducen silenciosamente.
