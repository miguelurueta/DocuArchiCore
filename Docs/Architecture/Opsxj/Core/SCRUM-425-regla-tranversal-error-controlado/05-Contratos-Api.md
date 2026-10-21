# Contratos
No se modifica una API HTTP. La [fuente normativa](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) incluye el ejemplo compatible de expediente: message conserva EXPEDIENTE_CREATE_FAILED, UserMessage sigue funcional y Metadata es aditiva cuando compatible.
El contrato del revisor conserva status, promptPath, skillSource, reviewedAtUtc, summary y findings. Cada finding mantiene severity, code, message, expected y evidence. Archivo: Tools/jira-open/.opsxj/reports/prompt-review-report.json.
PASS/exit 0 significa ausencia de BLOCKER; revisar MAJOR y evidencia. Exit 1: bloqueantes. Exit 2: error de entrada/ejecución. No se convierte toda severidad MAJOR en fallo.
