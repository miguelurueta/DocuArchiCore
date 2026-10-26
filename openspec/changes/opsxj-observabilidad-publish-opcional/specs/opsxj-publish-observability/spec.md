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
Con `-MeasurePublish` el observador SHALL NOT añadir peticiones remotas. Con `-MeasurePublishCi` SHALL permitir consultas GET de historial CI y declarar su cobertura. Ningún modo SHALL añadir commits, pushes, reejecuciones, cambios de visibilidad ni acciones Jira, ni alterar las decisiones del gate.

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

### Requirement: RQ-07 Consolidación por issue
La medición SHALL producir un reporte consolidado de las sesiones disponibles del mismo issue, con ventana observada, unión de actividad publish, errores de invocación y decisiones fechadas. SHALL mantener intactas las capturas históricas y declarar períodos sin clasificación.

#### Scenario: Varias sesiones con tiempos superpuestos
- **WHEN** existen varias invocaciones y algunas se superponen
- **THEN** el reporte calcula unión temporal, sin sumar duración duplicada ni atribuir huecos a CI sin evidencia

### Requirement: RQ-08 Historial CI opcional
`-MeasurePublishCi` SHALL implicar medición y consultar commits de PR, runs, intentos y jobs en modo lectura con límites temporales y de volumen. El reporte SHALL conservar identidad, tiempos de cola/ejecución disponibles, conclusiones, steps fallidos sanitizados y recuperación del mismo run. SHALL deduplicar run/intento y distinguir fallo real de decisiones repetidas del gate. Un comando independiente SHALL permitir generar el consolidado sin publicar.

#### Scenario: Fallo seguido de reintento exitoso
- **WHEN** un run tiene un intento fallido seguido de otro exitoso
- **THEN** se registra un fallo y un reintento distintos, con ubicación sanitizada y tiempo de recuperación; checks paralelos no duplican tiempo total

#### Scenario: GitHub no disponible o datos parciales
- **WHEN** falta acceso remoto, timestamps o se alcanza un límite
- **THEN** se registra cobertura parcial o valor desconocido, sin exponer errores crudos ni modificar el resultado de publish
