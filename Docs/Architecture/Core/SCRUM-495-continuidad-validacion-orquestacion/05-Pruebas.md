# Pruebas ejecutadas

1. `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-opsxj-same-change-evidence.ps1`: 21 aserciones aprobadas contra commits Git reales. Cubre registro de validación y revisión, reconciliación, otro cambio, nombre inválido, falta de contexto, ancestro y rechazo de código/docs/specs/tasks/design.
2. `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-opsxj-validation-evidence.ps1`: PASS; publicación estricta, registro versionado, precedencia sobre caché, docs_only, evidencia fallida e inválida. Fixture actualizado al estado 1.1 requerido.
3. `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-opsxj-architecture-review-gate.ps1`: PASS; revisión y evidencia requeridas, vigencia y semántica.

Las rutas/hashes y comandos constan en [verificacion.json](verificacion.json). No se presenta el fallo previo del fixture como regresión causada por la corrección; se reprodujo sin cambios y se corrigió su preparación. La suite completa y CI remoto conservan sus verificaciones posteriores; aquí solo se acreditan los controles ejecutados.

La recuperaci?n de checks remotos y el gate actual de CI se detallan en [Continuidad CI](07-Continuidad-CI.md), con 18 aserciones adicionales y regresiones renovadas.
