## Purpose

Definir el comportamiento del prompt de captura pasiva de una línea base OPSXJ, con evidencia atribuible y conservación del flujo autorizado antes de introducir mejoras de rendimiento.

## ADDED Requirements

### Requirement: RQ-01 Observación sin cambios del flujo

El prompt SHALL conservar los comandos, decisiones, contratos y reglas de error del flujo observado y SHALL NOT crear commits, pushes, workflows, reintentos, cambios de visibilidad o transiciones Jira con el propósito de medir.

#### Scenario: Captura durante un comando autorizado
- **WHEN** el agente observa un comando nativo del SCRUM autorizado
- **THEN** registra evidencia externa disponible sin cambiar su invocación ni su resultado

### Requirement: RQ-02 Salida local aislada

El prompt SHALL verificar que su destino de sesión es propio, local, ignorado por Git y no rastreado antes de persistir la captura; SHALL NOT editar reglas de Git para conseguirlo.

#### Scenario: Destino no ignorado o preexistente sin propiedad
- **WHEN** no se puede verificar un destino de captura seguro
- **THEN** no escribe allí ni altera el repositorio para habilitarlo y comunica la limitación de captura

### Requirement: RQ-03 Identidad y evidencia existente

El prompt SHALL identificar issue, sesión, repositorio y fuentes disponibles, separar PR/head/unidad/run/intento/job y preferir logs/salidas ya emitidos, sin atribuir al flujo de la sesión eventos históricos ajenos.

#### Scenario: Un log contiene varios intentos y sesiones
- **WHEN** el agente extrae evidencia para una sesión concreta
- **THEN** conserva referencias e identidad suficientes y marca como ambiguos los eventos que no puede atribuir

### Requirement: RQ-04 Presupuesto de observación remota

El prompt SHALL limitar las lecturas remotas adicionales a un snapshot por comando nativo completado y uno final por repositorio participante, registrar su coste disponible y SHALL NOT introducir polling ni reintentos de medición.

#### Scenario: Fuente remota falla o se agota el presupuesto
- **WHEN** una observación remota no produce los datos esperados
- **THEN** marca el dato no disponible y no repite comandos del flujo ni la consulta de medición

### Requirement: RQ-05 Métricas honestas y no aditivas

El prompt SHALL distinguir tiempo total, comandos, CI, colas, espera humana y observación; SHALL representar desconocidos como null con motivo, y SHALL NOT sumar intervalos solapados para afirmar tiempo total ni convertir duración de jobs en coste facturado.

#### Scenario: Jobs paralelos y fase sin timestamp inicial
- **WHEN** el resumen combina eventos con solapamientos o cobertura incompleta
- **THEN** conserva los intervalos por fuente y declara la duración no derivable como no disponible

### Requirement: RQ-06 Sanitización de la captura

El prompt SHALL conservar únicamente campos permitidos y diagnósticos controlados con referencias de fuente; SHALL NOT persistir secretos, comandos libres, configuración privada, logs o excepciones crudos.

#### Scenario: Una salida contiene credenciales o texto libre sensible
- **WHEN** se prepara el evento de medición
- **THEN** se conserva únicamente la identidad y clasificación sanitizada necesarias, omitiendo el contenido sensible

### Requirement: RQ-07 Fallos de captura separados de fallos del flujo

El prompt SHALL registrar errores del observador por separado y SHALL NOT reemplazar el exit code, la decisión ni la causa de un fallo del workflow; la falta de medición no autoriza operaciones correctivas remotas.

#### Scenario: Fallan el comando original y la escritura auxiliar
- **WHEN** se comunica el resultado al usuario
- **THEN** se preserva el fallo original y se informa aparte la captura incompleta sin afirmar éxito ni repetir la operación por medir

### Requirement: RQ-08 Entrega verificable sin ahorro inventado

El paquete SHALL proporcionar prompt, plantillas y checklist que distingan plantilla, captura real y resultado derivado; una sesión SHALL NOT demostrar por sí sola un porcentaje de mejora ni ausencia universal de regresiones.

#### Scenario: Paquete documental listo antes del próximo SCRUM
- **WHEN** se valida esta implementación documental
- **THEN** se comprueban artefactos, vínculos y ausencia de cambios ejecutables, y se declara que todavía no hay una medición real de rendimiento
