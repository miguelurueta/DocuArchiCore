# Observabilidad

El resumen de CI registra `status`, `decision`, `reason`, `failureCode`,
`validationUnitId`, perfiles, resultado de gate y resultado pesado. La
atestación agrega `runId`, comandos, conclusión y heads materializados.

No existe `requestId` HTTP porque no hay request público; como correlación se
usa `validationUnitId` y `runId`. Cada fase (`detect-plan`, `validation-gate`,
`multirepo-build`) publica su estado en el summary. Todo error se expresa con
un código `OPSXJ_*` y log sanitizado, sin token, stack trace ni path local.
