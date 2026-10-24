## Purpose

Permitir observabilidad opcional dentro de publish para diagnosticar la estabilización con decisiones y tiempos realmente observados, preservando el flujo vigente.

## ADDED Requirements

### Requirement: RQ-01 Activación aditiva
Publish SHALL admitir `-MeasurePublish`; sin la opción SHALL conservar el comportamiento previo sin cargar el observador ni crear su salida.

#### Scenario: Publicación sin medición
- **WHEN** se ejecuta publish sin la opción
- **THEN** conserva sus resultados y no crea capturas de medición

### Requirement: RQ-02 Reporte automático atribuible
Con la opción, publish SHALL producir JSON y Markdown por invocación con tiempo, fases, decisiones y checks/identidades disponibles; SHALL indicar límites de cobertura, datos ausentes y truncamiento.

#### Scenario: Decisión de bloqueo ya obtenida del remoto
- **WHEN** el gate observado bloquea un repositorio
- **THEN** el reporte relaciona repositorio, decisión, checks y runIds disponibles sin otra consulta remota

### Requirement: RQ-03 Conservación del flujo
El observador SHALL NOT añadir peticiones remotas, commits, pushes, reejecuciones, cambios de visibilidad ni acciones Jira, ni alterar las decisiones del gate.

#### Scenario: Medición de Resume o AutoMerge
- **WHEN** se activa la opción en cualquiera de esos modos
- **THEN** conserva la naturaleza de lectura/acción original y captura solo los hechos que esa ejecución ya obtiene

### Requirement: RQ-04 Salida local segura
La medición SHALL escribir únicamente en su destino propio ignorado/no rastreado, contenido en el repositorio y sin redirección mediante reparse points; SHALL NOT cambiar reglas Git para habilitarlo.

#### Scenario: Destino inseguro o no ignorado
- **WHEN** no se puede validar el destino
- **THEN** la medición informa indisponibilidad controlada y publish conserva su comportamiento

### Requirement: RQ-05 Aislamiento de resultados y errores
El observador SHALL conservar objetos/stdout y error original; Output json SHALL NOT recibir texto de medición adicional. Fallos del observador SHALL informarse separadamente sin revelar datos sensibles.

#### Scenario: Publish y observador fallan
- **WHEN** falla el flujo y también la captura/finalización
- **THEN** se preserva el error original y se comunica por separado el fallo controlado de medición

### Requirement: RQ-06 Sanitización y límites
El reporte SHALL aplicar allowlist de campos y límites de eventos/checks; SHALL NOT persistir mensajes, URLs, excepciones o configuración crudos. Métricas no observables SHALL permanecer desconocidas.

#### Scenario: Fuente con secreto y eventos excesivos
- **WHEN** el flujo aporta datos libres sensibles o supera el límite de captura
- **THEN** el secreto no aparece y el reporte declara truncamiento sin bloquear la publicación
