## ADDED Requirements

### Requirement: RQ-01 Fuente normativa
El coordinador MUST publicar ERR-01 a ERR-08 en una sola fuente y enlazarla desde instrucciones, plantillas y revisión arquitectónica, manteniendo OPSXJ_BACKEND_RULES y SCRUM-425.
#### Scenario: Descubrimiento
- **WHEN** un agente consulta instrucciones del coordinador
- **THEN** encuentra la norma y sus límites hacia repos hermanos

### Requirement: RQ-02 Aplicabilidad
El revisor MUST activar requisitos para nuevas APIs o cambios explícitos al manejo de errores y distinguir referencias incidentales y ambigüedad.
#### Scenario: Referencia incidental
- **WHEN** tooling, documentación o frontend solo cita una API
- **THEN** la nueva regla no genera bloqueantes por esa cita
#### Scenario: Contradicción
- **WHEN** el alcance modifica y excluye una API simultáneamente
- **THEN** exige revisión manual sin eludir los requisitos aplicables

### Requirement: RQ-03 Hallazgos
El revisor MUST evaluar instrucciones de diagnóstico, causa, sanitización, correlación, Production y pruebas con códigos, severidad, evidencia y corrección. MUST normalizar acentos, casing y CRLF/LF.
#### Scenario: Omisión
- **WHEN** falta un requisito aplicable
- **THEN** emite su hallazgo sin duplicar sanitización histórica
#### Scenario: Palabras sueltas
- **WHEN** solo se listan campos o ejemplos JSON sin instrucciones
- **THEN** no acredita cumplimiento

### Requirement: RQ-04 Compatibilidad
El revisor MUST exigir compatibilidad en contratos existentes y aceptar diagnóstico equivalente sin imponer migración a Metadata.
#### Scenario: Alternativa sustentada
- **WHEN** se identifica el contrato alternativo y se exigen consumidores, serialización, HTTP status, conservación de message, evidencia y pruebas
- **THEN** no exige duplicar campos

### Requirement: RQ-05 Contrato del revisor
El cambio MUST preservar esquema, consola y exit 0/1/2. MAJOR MUST seguir sin forzar exit 1. Las pruebas MUST ser locales y aisladas.
#### Scenario: Revisión manual pendiente
- **WHEN** hay MAJOR sin BLOCKER
- **THEN** exit 0 conserva el hallazgo y no certifica semántica ni runtime

### Requirement: RQ-06 Evidencia
La entrega MUST documentar pruebas, funciones, diagramas del revisor, cobertura de instrucciones y revisión inmutable de PROMPT-16.
#### Scenario: Referencia expediente
- **WHEN** se revisa PROMPT-16
- **THEN** se registra resultado sin editarlo ni afirmar resuelto el incidente
