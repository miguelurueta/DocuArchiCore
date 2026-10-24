# jira-scrum-416 Specification

## Purpose
TBD - created by archiving change scrum-416-actualiza-estado-pendiente-radicacion. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Fuente de módulo de servidor
La lectura MUST seleccionar COALESCE(tde.util_tipo_modulo_envio,0) en el join existente y conservarlo en el row interno Repository; el request MUST NOT decidir el módulo.

#### Scenario: Tipo configurado o join ausente
- **WHEN** se consulta el registro con módulo 2,3 o relación faltante
- **THEN** se lee 2,3 o 0 respectivamente sin una consulta adicional

### Requirement: RQ-02 Reutilizar o recuperar Workflow sólo para módulo 2
Módulo 2 MUST reutilizar una tarea persistida positiva sin provisionar; sólo si falta MUST usar recuperación backend confiable y exigir resultado positivo antes de activar.

#### Scenario: Tarea persistida
- **WHEN** existe relación positiva
- **THEN** se devuelve la misma tarea, WorkflowFueCreado=false y cero creación

#### Scenario: Recuperación
- **WHEN** no existe tarea y backend crea una positiva
- **THEN** se vincula esa tarea y WorkflowFueCreado=true

#### Scenario: Recuperación falla
- **WHEN** no se obtiene tarea positiva
- **THEN** se conserva estado pendiente sin update

### Requirement: RQ-03 Activación de módulo 3
Módulo 3 MUST activar sin provisionador, consultas Workflow ni alias WF obligatorio; MUST devolver tarea null, false de creación y contexto documental.

#### Scenario: Sin alias ni tarea
- **WHEN** módulo 3 carece de alias WF y tarea
- **THEN** se activa y serializa IdTareaWorkflow=null

#### Scenario: Relación incidental
- **WHEN** módulo 3 tiene tarea persistida o hint
- **THEN** se preserva la columna DB, el hint no activa Workflow y la respuesta sigue null

### Requirement: RQ-04 Hint no autoritativo
El backend MUST ignorar request.IdTareaWorkflow como autoridad y MUST NOT reemplazar la relación persistida ni saltar recuperación con el hint.

#### Scenario: Hint contradictorio
- **WHEN** cliente envía otra tarea
- **THEN** prevalece tarea persistida sin nuevo código de conflicto

#### Scenario: Hint sin relación
- **WHEN** cliente envía tarea pero fila no tiene una
- **THEN** módulo2 recupera desde servidor; módulo3 la ignora

### Requirement: RQ-05 Tipo no soportado
Tipos distintos de 2/3 MUST fallar cerrado con RADICACION_TOMAR_PENDIENTE_MODULE_TYPE_UNSUPPORTED sin Workflow ni update.

#### Scenario: Tipo no evaluable
- **WHEN** módulo es 0,1,negativo u otro
- **THEN** se devuelve Code/UserMessage/RequestId y diagnóstico descrito, HTTP400 y cero efectos

### Requirement: RQ-06 Persistencia y validaciones conservadas
La mutación MUST filtrar id,estado=1,usuario y plantilla; null MUST omitir tarea en valores y reglas de validación; positivo MUST persistirla. Debe conservar comprobación previa de activo y pertenencia.

#### Scenario: Update con tarea
- **WHEN** módulo2 activa con tarea final positiva
- **THEN** actualiza estado y tarea con todos los filtros

#### Scenario: Update sin tarea
- **WHEN** módulo3 activa
- **THEN** sólo estado cambia; tarea no figura en UpdateValues ni reglas

#### Scenario: Cardinalidad
- **WHEN** update devuelve 0 o más de 1
- **THEN** cero mantiene Code de concurrencia; más de uno es error de integridad con Code repository existente

#### Scenario: Precondición rechazada
- **WHEN** pertenencia/plantilla/estado/activo existente falla
- **THEN** se rechaza antes de provisionar o actualizar

### Requirement: RQ-07 Contrato nullable real
Response MUST declarar long? y serializar null explícito en nombres JSON actuales; request/ruta/auth MUST permanecer compatibles. OpenAPI MUST reflejar nullability.

#### Scenario: Wire de módulo3
- **WHEN** se serializa respuesta real de la API
- **THEN** data.IdTareaWorkflow existe y es null; no cambia casing global

#### Scenario: Wire de módulo2
- **WHEN** se activa con tarea
- **THEN** se conserva identificador positivo y contexto documental

### Requirement: RQ-08 HTTP y consumidor existente
HTTP MUST conservar resolución actual salvo FORBIDDEN=403 solicitado; el consumidor MUST comprobarse sin modificar React.

#### Scenario: Pertenencia rechazada
- **WHEN** usuario o plantilla no corresponde
- **THEN** se mantiene Code FORBIDDEN con HTTP403 explícitamente documentado

#### Scenario: Otros errores
- **WHEN** se rechaza por estado/activo/módulo/concurrencia
- **THEN** se conserva HTTP400; catch del controller mantiene500

#### Scenario: Contexto nullable
- **WHEN** el helper/hook recibe respuesta de módulo3
- **THEN** admite contexto sin tarea y no intenta resolver gabinete por tarea inexistente

### Requirement: RQ-09 ERR-01 a ERR-08 observables
El endpoint MUST preservar Code/UserMessage/significado de message y causa disponible; agregar diagnóstico safe en Metadata, correlacionar logs y HTTP, sanitizar antes de truncar y funcionar en Production. No debe publicar SQL/excepciones/secretos ni transformar fallo de lectura en ausencia de fila.

#### Scenario: Causa conocida
- **WHEN** QueryResult fallido conserva Cause
- **THEN** la cadena se mantiene hasta proyección controlada y el detalle identifica operación/causa disponible

#### Scenario: Causa desconocida
- **WHEN** dependencia sólo retorna AppResponses sin causa
- **THEN** se describe operación y limitación sin inventar diagnóstico

#### Scenario: Correlación y secreto
- **WHEN** HTTP Production recibe fallo con sentinelas sensibles
- **THEN** respuesta y log comparten RequestId y no filtran datos prohibidos

### Requirement: RQ-10 Verificación real y regresión
Implementación MUST extender pruebas existentes y agente E2E con API real y BD aislada propia; registrar SQL snapshots/limpieza y separar dobles de integración.

#### Scenario: Matriz real
- **WHEN** se ejercen módulos2/3 y rechazos con fixtures propios
- **THEN** se comprueba estado/tarea/Workflow antes y después, sin registros productivos

#### Scenario: Competencia misma fila
- **WHEN** dos solicitudes compiten sobre un pendiente
- **THEN** una activa; otra rechaza y la fila queda consistente, sin afirmar exclusión entre filas distintas

### Requirement: RQ-11 Documentación y entrega trazable
El corte MUST tener carpeta propia enlazada a322, actualizar premisas vigentes sin reescribir evidencia, catálogo descrito y tareas D/RQ atómicas; revisión y reconstrucción finales deben tener evidencia real.

#### Scenario: Aprobación final
- **WHEN** se publica/cierra el cambio
- **THEN** ERR01..08 con código/prueba/resultado SHA256, SHAs fusionados y reconstrucción PASS; nada pendiente se registra como aprobado

### Requirement: RQ-12 Tratamiento de errores uniforme en todo el recorrido tomar
El endpoint, servicio y provisionador MUST compartir una proyección local controlada de errores conforme a ERR-01..08; Repository MUST conservar causa técnica disponible sin depender de Services. Se MUST reutilizar contratos existentes sin migración global ni cambios de HTTP adicionales. El catálogo MUST describir códigos públicos/técnicos/fallbacks y las pruebas MUST observar el contrato serializado.

#### Scenario: Error delegado contiene datos sensibles
- **WHEN** un resultado de recuperación aporta Message o UserMessage con sentinelas sensibles o un objeto de error arbitrario
- **THEN** la fábrica publica texto controlado, conserva Code conocido compatible, RequestId y diagnóstico disponible, y no filtra contenido en respuesta ni log

#### Scenario: Lectura SQL falla sin lanzar excepción
- **WHEN** QueryResult.Success=false con Cause de proveedor disponible
- **THEN** la causa permanece hasta su proyección segura, se describe la operación de lectura y no se responde como registro inexistente

#### Scenario: Misma política en rechazo temprano y catch
- **WHEN** falla un claim, una validación, provisión Workflow, actualización o catch técnico
- **THEN** el AppResponses tiene UserMessage comprensible y Metadata descrito con RequestId correlacionado; se conserva el significado de message y HTTP compatible

#### Scenario: Ausencia de compensación observable
- **WHEN** el recorrido no aporta datos de rollback o compensación
- **THEN** no se inventan banderas ni se afirma reversión DA/WF; se conserva la causa principal disponible y se documenta el límite

### Requirement: RQ-13 Causas de base de datos y catálogo completo
El recorrido tomar MUST conservar las causas disponibles antes de convertir resultados de consulta/registro a contratos públicos. Cada error propio, delegado o secundario MUST tener descripción segura no vacía y entrada de catálogo. El diagnóstico MUST distinguir ausencia, consulta fallida, escritura fallida y fallo de limpieza sin alterar políticas de APIs ajenas.

#### Scenario: Consulta fallida frente a ausencia real
- **WHEN** una consulta DA o WF devuelve Success=false con causa disponible o lanza una excepción
- **THEN** el contexto interno conserva la causa/operación y la API devuelve descripción controlada correlacionada; no lo clasifica como ausencia de registro

#### Scenario: Falla registro y falla rollback o limpieza
- **WHEN** falla el registro Workflow y además falla rollback, Dispose de transacción o de conexión
- **THEN** se conserva el primer fallo y se describen por separado los secundarios realmente observados; se intentan los cierres restantes y no se afirma reversión exitosa

#### Scenario: Commit confirmado y limpieza fallida
- **WHEN** la escritura confirma commit pero después falla limpieza
- **THEN** el diagnóstico distingue persistencia confirmada de fallo de limpieza y no invita a repetir ciegamente la creación

#### Scenario: Catálogo y descripciones completos
- **WHEN** se serializa un rechazo propio, delegado, desconocido o secundario
- **THEN** cada Code tiene UserMessage no vacío, cada TechnicalCode tiene detalle seguro y ambos están documentados; no hay texto crudo ni mensajes que sólo repitan el código

#### Scenario: Consumidor anterior de repositorio compartido
- **WHEN** otro consumidor usa la firma anterior del método compartido
- **THEN** conserva su contrato y política sin duplicación SQL ni cambio del motor DapperCRUD

### Requirement: RQ-14 Causa interna del update base
UpdateDynamicWithValidationAsync MUST conservar la excepción disponible en la propiedad interna Cause antes de devolver el resultado fallido, sin cambiar sus contratos públicos ni SQL.

#### Scenario: MySQL rechaza una actualización real
- **WHEN** un trigger del fixture MySQL rechaza la escritura
- **THEN** la API describe DB_UPDATE_FAILED, conserva el estado pendiente y no expone texto del proveedor

