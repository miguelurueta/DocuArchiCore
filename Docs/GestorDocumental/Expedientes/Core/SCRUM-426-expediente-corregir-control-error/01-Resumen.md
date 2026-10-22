# SCRUM-401 — Crear expediente — SCRUM-426

SCRUM-426 mejora el diagnóstico de los fallos técnicos de `POST /api/gestion-expedientes`. Conserva el código público `EXPEDIENTE_CREATE_FAILED`, `errors[].UserMessage` y `meta.RequestId`; agrega contexto seguro en `meta.Metadata`. La información original disponible se conserva internamente y nunca se serializa como excepción.

El alcance se limita al manejo de errores de creación y los tramos compartidos indispensables para preservar causas. No modifica SQL, esquema, retención, permisos, React ni el endpoint de edición. El fallo SQL de subseries tratado en SCRUM-427 y el incidente remoto de IIS son investigaciones distintas: esta mejora no acredita su resolución. El plan, las decisiones y las evidencias están en [el informe SCRUM-426](SCRUM-426-Discovery-Y-Plan.md).
