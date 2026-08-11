# Observabilidad

Al crear el estado se registra el evento estructurado `orchestration_state_created` con:

- `change`;
- `flowRunId`;
- `topologyTemplate`;
- `issueKey` del flujo.

El estado persiste `updatedAtUtc`, resultado de validación y datos de merge sin registrar secretos. Los logs no incluyen tokens, headers, payloads de Jira ni contenido documental.
