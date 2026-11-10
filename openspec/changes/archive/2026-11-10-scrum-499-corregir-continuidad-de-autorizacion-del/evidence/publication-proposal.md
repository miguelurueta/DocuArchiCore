# Resolución de publicación — mismo SCRUM-499

El usuario eligió «mejor corregir el tiket actual». La propuesta de crear otro ticket queda descartada; no se creó ninguno. Se aplicó la revisión 1 del plan de SCRUM-499 con snapshot original íntegro, autorización explícita y deltas en [scope-correction.json](scope-correction.json).

Repository, Services y API se declaran como implementación con dependencias Repository -> Services -> API -> Core. DTOs y Models conservan contexto sin diffs. El PR coordinador #766 permanece asociado; los PRs satélite, merges y publicación siguen pendientes. No se cambió el publicador ni se omitieron gates. La revisión global conserva pendiente la correlación de la petición manual y las comprobaciones efectivas de publicación.
