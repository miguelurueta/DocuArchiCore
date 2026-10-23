# jira-scrum-428 Specification

## Purpose
TBD - created by archiving change scrum-428-terminar-tarea-workflow-corregir-pprop-e. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Preservar evaluación documental tipada
El comando de terminación MUST conservar causas y violaciones disponibles desde el lector/evaluador hasta preparación y servicio, sin clasificar por mensajes. El rechazo MUST preceder las escrituras.

#### Scenario: Incumplimiento Normal o Final
- **WHEN** un lector controlado devuelve Unsatisfied para un requisito habilitado en Normal o Final
- **THEN** preparación y servicio conservan el requisito y la causa, y no invocan UoW ni notificación

#### Scenario: Requisitos satisfechos o deshabilitados
- **WHEN** la evaluación permite continuar
- **THEN** Normal y Final mantienen sus planes y contratos actuales, sin añadir clasificación al preview

### Requirement: RQ-02 Clasificar funcional y configuración sin 503 falso
El comando MUST usar el catálogo público existente y precedencia configuración > incumplimiento, conservando los demás resultados.

#### Scenario: Requisito incumplido
- **WHEN** la causa documental reconocida es incumplimiento y no existe configuración incompleta
- **THEN** HTTP es 422, el primer Code es WORKFLOW_RULE_VALIDATION_FAILED y MetaStatus es rule_validation_failed

#### Scenario: Lector ausente duplicado o indeterminado
- **WHEN** falta un lector, hay más de uno o devuelve Indeterminate
- **THEN** HTTP es 409 con WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE, conservando la razón técnica distinguible y sin éxito ni 503 genérico

#### Scenario: Violaciones mixtas o resultado inconsistente
- **WHEN** concurren configuración e incumplimiento, o Allowed=false carece de causa reconocida
- **THEN** el resultado bloquea como configuración incompleta sin inventar satisfacción ni ocultar las causas tipadas disponibles

### Requirement: RQ-03 Conservar contrato y publicar detalle permitido
La respuesta MUST mantener message y el primer error del descriptor, y MAY añadir detalles documentales permitidos según D-02. MUST usar Metadata existente sin modificar DTOs compartidos.

#### Scenario: Consumidor que sólo conoce el primer error
- **WHEN** se serializa un rechazo con varios requisitos
- **THEN** el primer AppError sigue siendo el principal y los adicionales usan sólo Code/Field/textos autorizados, deduplicados y hasta seis detalles

#### Scenario: Diagnóstico Production
- **WHEN** el POST falla con contexto conocido en un host Production
- **THEN** el JSON real incluye meta.Metadata con Stage, Operation, TechnicalCode y TechnicalDetail seguros, con casing existente y sin depender de Development

### Requirement: RQ-04 Sanitizar causa conocida y desconocida
Respuestas y logs MUST seleccionar diagnóstico por tipos/razones controlados y sanitizar antes de truncar; MUST NOT copiar excepciones o valores internos. Los campos desconocidos MUST NOT inventarse.

#### Scenario: Fallo sin excepción o excepción conocida
- **WHEN** llega un resultado fallido tipado o un timeout conocido
- **THEN** su causa disponible atraviesa las capas hasta el diagnóstico permitido, sin sustituirla por el Code genérico principal

#### Scenario: Entradas sensibles y extensas
- **WHEN** mensajes, violaciones o excepciones contienen SQL, rutas, stack, tokens, claves, datos personales o textos extensos
- **THEN** ni respuesta ni logs exponen esos valores, y TechnicalDetail controlado no excede 300 caracteres

#### Scenario: Excepción desconocida antes o durante transacción
- **WHEN** falla replay, preparación, topología, eventos o escritura sin causa más precisa disponible
- **THEN** el resultado técnico conserva la etapa realmente conocida, con descripción segura sin causa fabricada; cancelación no se convierte en error de negocio

### Requirement: RQ-05 Correlación independiente de idempotencia
El comando MUST resolver una correlación una vez, reutilizar el contexto HTTP y propagarla sin añadirla a request DTO, clave o hash de idempotencia.

#### Scenario: Header válido o inseguro
- **WHEN** llega X-Correlation-ID válido, incluidos formatos de 1..128 y puntos, o un candidato inseguro
- **THEN** el ID seguro resuelto coincide en header, meta.RequestId y logs; el inseguro no se refleja ni provoca una segunda normalización divergente

#### Scenario: Replay con otra correlación
- **WHEN** se repite la intención con el mismo payload y clave, pero otra petición/correlación
- **THEN** se conserva replay e identidad persistida sin duplicar efectos, y cada respuesta se correlaciona con sus propios logs sin registrar la clave completa

### Requirement: RQ-06 Garantías de efectos y rollback
La corrección MUST conservar autorización, concurrencia, una transacción y error principal. Fallos secundarios MUST quedar distinguidos de manera segura cuando estén disponibles.

#### Scenario: Rechazo documental previo
- **WHEN** falla preparación documental
- **THEN** consultas posteriores y aserciones de efectos muestran cero cambios en origen, estados, sucesoras, auditoría de éxito, idempotencia, outbox y notificación

#### Scenario: Escritura falla y rollback falla
- **WHEN** una operación transaccional falla y además falla rollback en MySQL o SQL Server
- **THEN** la causa y semántica principal se conservan, el fallo secundario se distingue y no se afirma rollback exitoso; cancelación conserva OperationCanceledException

### Requirement: RQ-07 Compatibilidad delimitada y regresión
El cambio MUST limitar HTTP 503 → 409/422 a los casos documentales definidos y MUST clasificar como técnico (500) el fallo de consulta de la segunda resolución de conectores que antes se ocultaba como ConnectorUnavailable/409, conforme a RQ-12. MUST preservar request, selección exclusiva, éxito, replay, significado de message y demás Code/HTTP. MUST comprobar consumidor real o registrar su ausencia.

#### Scenario: Escenarios existentes ajenos al defecto
- **WHEN** se observa acceso denegado, versión obsoleta, token de preview inválido, atomicidad no disponible o respuesta requerida/incompleta/aprobación pendiente
- **THEN** Code y HTTP conservan su contrato actual y el destino gestionado no recibe reglas documentales nuevas

#### Scenario: Cliente compartido y consumidor no localizado
- **WHEN** las respuestas capturadas pasan por helper/cliente React existentes
- **THEN** se recuperan primer UserMessage, Code y RequestId y se documenta la conducta por 409/422/503; ausencia de consumidor POST no se declara prueba de formulario ni reintento específico

### Requirement: RQ-08 Evidencia HTTP Production ejecutada
La aceptación MUST incluir host real ASP.NET en Production, respuesta serializada, logs y suites focales. Llamadas directas al controller, compilación y prompt-review MUST NOT sustituirla.

#### Scenario: Matriz HTTP completa
- **WHEN** se ejecutan incumplimiento, configuración, causas conocidas/desconocidas, datos sensibles y replay
- **THEN** las aserciones observan status/casing/errores/Metadata y correlación con logs, identificando explícitamente autenticación y lectores controlados

### Requirement: RQ-09 E2E con persistencia real y límites explícitos
Las pruebas MUST reutilizar Tools/e2e-agent e infraestructura existente, API/login reales y registros aislados con consultas antes/después y limpieza verificable. MUST NOT cerrar tareas productivas ni presentar lectores dobles como productivos.

#### Scenario: API y MySQL reales
- **WHEN** se ejecuta el runner específico con fixtures propios
- **THEN** lector ausente, éxito Normal/Final, replay y rama gestionada se verifican según precondiciones reales, con IDs de prueba, snapshots, efectos esperados y ausencia de residuos

#### Scenario: Infraestructura o lector concreto ausente
- **WHEN** no hay lector real, host, credenciales, motor o fixture seguro
- **THEN** se registra el bloqueo reproducible y la cobertura controlada por separado; escenarios no ejecutados no figuran como passed

### Requirement: RQ-10 Documentación propia y trazabilidad
Cada entrega MUST conservar SCRUM-428, D-01..10, rutas por repo, documentación propia y vínculos a implementaciones previas sin reescribir evidencia histórica.

#### Scenario: Revisión técnica del cambio
- **WHEN** se abre Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores
- **THEN** se encuentran contratos antes/después, significado de Code, funciones, diagramas, consumidor, comandos, evidencias y límites propios de esta implementación

### Requirement: RQ-11 Revisión arquitectónica y publicación verificable
La implementación MUST aplicar OPSXJ_BACKEND_RULES, el estándar de arquitectura y ERR-01..08, con handoff explícito a satélites y revisión ligada a commits/evidencias vigentes.

#### Scenario: Revisión previa a publicar
- **WHEN** se solicita publicar implementación
- **THEN** architecture-review.json declara existing_api_errors y exactamente ocho requisitos con código/prueba/resultado, hashes y comandos realmente ejecutados; el manifest fija los SHAs reales revisados y las tareas pendientes no se marcan aprobadas por validación textual

### Requirement: RQ-12 Descripción obligatoria y causa de consulta o registro preservada
Cada fallo del comando y sus dependencias de lectura/escritura MUST conservar la causa disponible y una descripción segura no vacía. MUST distinguir operación fallida de consulta exitosa sin datos, sin ocultar fallos bajo null/false/listas vacías. MUST reutilizar QueryResult.Cause interno sin publicarlo.

#### Scenario: Consulta fallida con causa disponible
- **WHEN** el motor devuelve Success=false con Cause o información tipada de error, sin lanzar una excepción al consumidor
- **THEN** Repository, resolver, preparación, servicio y HTTP conservan operación/causa hasta un diagnóstico seguro y descrito; no se presenta como consulta exitosa vacía, tarea inexistente o regla incumplida

#### Scenario: Escritura fallida y datos sensibles
- **WHEN** falla cierre, inserción de estado, auditoría, actualización de Radicación o completado de idempotencia
- **THEN** se conserva internamente la causa disponible y la operación exacta, con Code/UserMessage/TechnicalDetail descritos y sin publicar SQL, rutas, nombres físicos, valores ni excepción cruda

#### Scenario: Vacío exitoso duplicado intencional y concurrencia
- **WHEN** la consulta tiene éxito sin filas, la reserva devuelve DuplicateKey reconocido o una escritura condicional afecta cero filas
- **THEN** se conservan respectivamente las reglas de ausencia, resolución de idempotencia o concurrencia; no se confunden con fallos técnicos distintos ni se absorben otros errores de registro

#### Scenario: Fallo inesperado sin causa precisa
- **WHEN** no hay información tipada adicional disponible
- **THEN** se describe de forma controlada la operación que no pudo completarse y la limitación del diagnóstico; UserMessage y TechnicalDetail no quedan vacíos ni contienen sólo el código

### Requirement: RQ-13 Catálogo documental completo y consistente
La documentación propia MUST incluir todos los Code públicos emitidos por el comando, descripciones, HTTP, significado, acción y origen; MUST distinguir códigos técnicos propuestos de implementados y mantener su relación con operaciones de consulta/registro.

#### Scenario: Código emitido sin descripción o sin documentación
- **WHEN** la prueba de cobertura revisa códigos públicos/técnicos emitidos y detalles documentales
- **THEN** falla si un código no tiene descripción funcional/técnica según su rol o carece de entrada documental; no se declara cubierto por una fila genérica de error desconocido

#### Scenario: Cambio revisado y evidenciado
- **WHEN** se termina la implementación
- **THEN** 05-Contratos-Api.md contiene catálogo y matriz de consulta/registro, ejemplos capturados y límites, diferenciando rechazo previo, rollback y alarma posterior al commit

