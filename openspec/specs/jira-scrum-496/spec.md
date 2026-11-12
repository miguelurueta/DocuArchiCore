# jira-scrum-496 Specification

## Purpose
Garantizar que las operaciones de radicación existentes utilizan la única plantilla activa y predeterminada de su dirección, preservando identidad, autorización, compatibilidad HTTP y consistencia ante errores o concurrencia. Esta capacidad corresponde a SCRUM-496 y precede a la resolución documental de SCRUM-491.
## Requirements
### Requirement: RQ-01 Dirección inequívoca y aislamiento

El sistema MUST seleccionar la plantilla en el contexto autenticado y dirección resueltos por backend. Las direcciones admitidas son RADICACION ENTRANTE y RADICACION SALIENTE. Una dirección desconocida MUST rechazarse; no se infiere de modalidad, módulo, mayor ID ni interna/externa.

#### Scenario: Una activa por cada dirección
- **WHEN** hay una plantilla activa entrante y una saliente válidas, y la saliente tiene mayor ID
- **THEN** una operación entrante recibe la entrante y una solicitud interna saliente recibe la saliente, sin considerar ambas filas duplicadas del mismo tipo

#### Scenario: Dirección desconocida o contexto diferente
- **WHEN** la dirección no es reconocida o la operación pertenece a otro contexto autenticado
- **THEN** la dirección desconocida se rechaza y la selección nunca usa configuración del otro contexto ni un alias proporcionado por cliente

### Requirement: RQ-02 Única activa y marca coherente

El sistema MUST exigir exactamente una plantilla activa de la dirección solicitada y comprobar que esa misma fila está marcada como predeterminada. La cardinalidad MUST evaluarse sin descartar primero activas no marcadas. Cero activas, varias activas, activa sin marca y marca únicamente en inactiva MUST producir rechazo de configuración, sin reparar datos ni escoger primera/mayor ID.

#### Scenario: Dos activas con una sola predeterminada
- **WHEN** dos plantillas activas pertenecen a la misma dirección y solo una tiene marca default
- **THEN** se rechaza la configuración por duplicidad de activas, sin devolver la marcada como válida

#### Scenario: Cero activas o marca incoherente
- **WHEN** no hay activa para la dirección, la única activa no está marcada o la marca solo pertenece a una inactiva
- **THEN** se informa el motivo de configuración disponible y no se usa una plantilla inactiva, de otra dirección o de respaldo

### Requirement: RQ-03 Metadata de origen backend

El sistema MUST obtener ID y tabla de metadata persistida validada en el contexto vigente. Una tabla o identificador inválidos MUST rechazarse antes de la consulta documental; la solicitud pública no puede elegir tabla ni alias. La selección MUST preservar la identidad seleccionada, sin fallback a rad_gestion.

#### Scenario: Tabla persistida incompatible
- **WHEN** la metadata contiene un nombre de tabla no autorizado o un ID incompatible
- **THEN** la operación falla con diagnóstico seguro y no consulta ni escribe una tabla de respaldo

### Requirement: RQ-04 Compatibilidad de los once pares HTTP

El sistema MUST conservar rutas, verbos, parámetros, cuerpos, DTOs, casing, claims, autorización y significado de las respuestas de solicitudes válidas con configuración válida en las once combinaciones HTTP de D-03. No se introduce tipo, tipoPlantilla u otro argumento público para esta corrección, ni se exige cambio React.

#### Scenario: Consumo con requests actuales
- **WHEN** se ejecutan los requests vigentes de los diez servicios, incluidos GET y POST del listado por separado
- **THEN** mantienen el contrato serializado, HTTP status y datos compatibles con su baseline para configuración válida, usando la plantilla entrante resuelta internamente

#### Scenario: Propiedad pública no autorizada
- **WHEN** el cliente intenta determinar la dirección mediante una propiedad nueva o alterar el ID de plantilla asignado por backend
- **THEN** esa entrada no gobierna la selección ni sustituye la identidad persistida y se conserva el binding/validación compatible del contrato actual

### Requirement: RQ-05 Errores distintos de ausencia legítima

El sistema MUST distinguir ausencia válida de resultados de un fallo de selección/configuración/proveedor. Autocomplete token, fecha límite y listado de pendientes MUST propagar el fallo del selector y no devolver éxito vacío por esa causa. Con configuración válida MUST conservar la semántica de ausencia vigente de cada operación.

#### Scenario: Consulta sin coincidencias
- **WHEN** la selección es válida y no hay tokens, pendientes o resultado de negocio aplicable
- **THEN** se conserva el resultado vacío legítimo y su contrato vigente

#### Scenario: Fallo de selección antes de consultar datos
- **WHEN** falla la selección requerida por autocomplete token, fecha límite o listado
- **THEN** la respuesta indica fallo correlacionado y distinguible de ausencia, sin ocultar la causa disponible ni ejecutar una consulta con tabla equivocada

### Requirement: RQ-06 Estructura y autocomplete de la misma plantilla

La consulta de predeterminada, la estructura de campos y el autocomplete antiguo MUST utilizar la misma plantilla entrante válida. La estructura y rowTomSelect MUST conservar su contrato y límites actuales. La corrección no agrega un filtro documental de activa que elimine históricos ya consultables dentro del ámbito vigente.

#### Scenario: Datos distinguibles entre direcciones
- **WHEN** entrante y saliente contienen campos y consecutivos sintéticos diferentes
- **THEN** las tres operaciones entrantes devuelven únicamente estructura/tokens de su ámbito, sin escrituras documentales ni consumo de consecutivos

### Requirement: RQ-07 Coherencia de trámite y cálculo

El alta y la fecha límite MUST comprobar que el trámite existente pertenece a la plantilla operativa entrante validada. Una contradicción MUST rechazarse antes de consumir consecutivos o escribir. La fecha MUST conservar calendario, días hábiles y fechaBase opcional vigentes; el alta conserva asignación backend de IdPlantilla y sus modalidades implementadas.

#### Scenario: Trámite de otra plantilla
- **WHEN** se solicita alta o fecha con un trámite que contradice la plantilla operativa
- **THEN** se rechaza sin crear documento, cambiar estado ni consumir secuencia

#### Scenario: Fecha base válida
- **WHEN** el trámite es coherente y el calendario del fixture incluye fin de semana y feriado
- **THEN** el cálculo con y sin fechaBase coincide con los resultados independientes previstos por el contrato actual

### Requirement: RQ-08 Revalidación consistente del alta

El alta MUST contrastar dirección, selección e identidad esperada dentro de la misma transacción que protege sus escrituras, antes del consumo de secuencia y de insertar documentos. La comprobación MUST observar cambios concurrentes relevantes conforme al proveedor/aislamiento validados y conservar exclusión de activo, relaciones y rollback. Una lectura previa independiente no acredita esta garantía.

#### Scenario: Configuración cambia entre lectura y escritura
- **WHEN** una modificación de configuración se coordina con barreras entre prevalidación y revalidación del alta
- **THEN** el alta decide sobre el estado protegido, rechaza una selección contradictoria y no deja consumos ni escrituras parciales atribuibles al intento fallido

#### Scenario: Alta válida
- **WHEN** la selección continúa válida durante el intervalo protegido
- **THEN** documento, referencias y estados usan el mismo ID/consecutivo y las escrituras/incrementos corresponden exactamente a la operación vigente

### Requirement: RQ-09 Ámbito coherente de activo, contador y listado

Las consultas de activo, contador y listado MUST mantener usuario, contexto y plantilla entrante coherentes, preservando permisos y reentrada. Listado GET/POST MUST conservar paginación, búsqueda y orden. El total sin búsqueda MUST coincidir con el contador; una búsqueda compara su propio subconjunto.

#### Scenario: Pendientes propios y ajenos
- **WHEN** existen estados propios, ajenos, salientes e históricos de otras plantillas
- **THEN** las consultas reflejan solo su ámbito autorizado y el contador/total sin búsqueda coinciden con la persistencia independiente

#### Scenario: Lista filtrada
- **WHEN** se usa búsqueda/paginación/orden mediante cualquiera de los dos verbos existentes
- **THEN** se preservan filas, metadatos y total del subconjunto esperado, sin exigir que un total filtrado sea el contador global

### Requirement: RQ-10 Transiciones sin ampliación de autorización

Enviar y tomar MUST conservar identidad persistida, propietario, plantilla y estados permitidos, exactamente una fila afectada, control de activo, integración Workflow y compensación vigentes. Resolver históricamente un documento de plantilla inactiva no lo habilita para estas transiciones. No se sustituye su ID por la default actual.

#### Scenario: Enviar y volver a tomar propio
- **WHEN** se envía un activo propio coherente a pendiente y luego se toma válidamente
- **THEN** ocurre 0→1→0 sobre la misma identidad, con variaciones coherentes en activo/lista/contador y sin vínculos Workflow duplicados

#### Scenario: Repetición, ajeno, plantilla distinta y competencia
- **WHEN** hay petición repetida, estado incompatible, usuario ajeno, plantilla distinta/inactiva o competencia por un activo
- **THEN** se mantienen los rechazos existentes y la exclusión, sin modificar registros ajenos ni ampliar permisos sobre históricos

### Requirement: RQ-11 Diagnóstico público seguro y causa preservada

Las operaciones afectadas MUST conservar código público estable, mensaje funcional y requestId, con contexto técnico sanitizado disponible separado de message. MUST preservar causa interna disponible y distinguir primaria de secundarias de rollback/compensación/limpieza/logging; incluye fallo sin excepción. Sanitizar MUST preceder a truncar. No exponer SQL, rutas, stack traces, excepciones crudas, secretos ni datos personales/documentales en respuesta/logs. Aplican ERR-01..08 y compatibilidad de APIs existentes.

#### Scenario: Causa conocida y fallo secundario
- **WHEN** se induce fallo de proveedor y luego falla una compensación aplicable
- **THEN** respuesta y logs conservan correlación, contexto técnico seguro y distinción de causa principal/secundaria sin reemplazar la principal

#### Scenario: Fallo sin excepción o causa desconocida
- **WHEN** una dependencia devuelve resultado fallido sin lanzar o sin causa técnica conocida
- **THEN** el fallo se propaga como tal, el diagnóstico describe solo información disponible y no inventa una excepción o causa

#### Scenario: Datos sensibles y truncado
- **WHEN** el origen contiene datos sensibles antes y después del límite de longitud
- **THEN** la respuesta/log correlacionado usa proyección controlada sanitizada antes de truncar, sin filtración parcial de esos datos

### Requirement: RQ-12 Production y compatibilidad observable

El diagnóstico seguro MUST estar disponible en respuesta HTTP serializada en Production y correlacionado con logs mediante requestId. Los logs MUST registrar etapa, operación, código, estado, duración y usuario pertinente sin secretos. No depender de stdout/Development ni prometer Console sin verificación del consumidor. Códigos, HTTP status y significado de message existentes MUST conservarse, salvo los rechazos de configuración explícitos y documentados de RQ-05.

#### Scenario: Once respuestas Production
- **WHEN** se inducen errores controlados después de autenticar/resolver contexto en los once pares HTTP
- **THEN** Network y logs permiten correlacionar el rechazo, el cuerpo es seguro y el consumidor vigente interpreta el contrato compatible

### Requirement: RQ-13 Evidencia de recorrido y persistencia

La aceptación MUST acreditar PD-01..10 y E2E-PD-01..14 completas: diez servicios/once pares HTTP, autenticación real, cadena productiva y base real aislada, con aserciones independientes de persistencia y concurrencia. Inventario, discovery, dry-run, mocks y llamadas directas no acreditan E2E positiva. Omitidos o impedimentos de entorno MUST quedar explícitos sin convertirse en PASS.

#### Scenario: Recorrido integrado
- **WHEN** se ejecuta login → default → estructura → token → fecha → alta → activo → enviar → contador → listado GET/POST → tomar → estado final
- **THEN** las identidades, estados e incrementos se verifican entre pasos y en persistencia independiente, con resultados y limpieza propios del fixture

#### Scenario: Infraestructura ausente
- **WHEN** falta Docker, credenciales de prueba, base, host o Workflow requerido
- **THEN** los casos se registran como bloqueados/omitidos con causa y comandos, sin certificar aceptación completa ni alterar servicios compartidos

### Requirement: RQ-14 Trazabilidad documental y revisión vigente

La entrega MUST conservar trazabilidad SCRUM-496, documentación previa y evidencia propia en su carpeta técnica, incluyendo contratos, pruebas, funciones, diagramas, autorización y validaciones contrastados con código. MUST aplicar DOC-01..08 y LEG-01..08 con evidencia vigente y traspaso explícito a repos hermanos. La revisión textual/estructural no certifica comportamiento runtime y no añade tareas a CI.

#### Scenario: Revisión previa a publicación
- **WHEN** se solicita publicar la implementación
- **THEN** hay validación documental local vigente, revisión semántica de miembros afectados y apiErrorReview con evidencia ejecutada por ERR-01..08 vinculada a código/pruebas/resultados y commits reales

### Requirement: RQ-15 Contrato compartido y alcance histórico

La entrega de SCRUM-496 MUST ofrecer a SCRUM-491 una única selección operativa por dirección, con motivos de rechazo, composición y garantías de transacción documentados. La resolución histórica por ID explícito MUST mantener su semántica existente. El alcance no implementa activación administrativa, migración de datos, flujo saliente completo ni funcionalidades de BE-01..05.

#### Scenario: Adopción posterior en BE-01
- **WHEN** SCRUM-491 necesita selección operativa
- **THEN** reutiliza el contrato entregado por SCRUM-496 y conoce propiedad de conexión/transacción, sin requerir dirección nueva en HTTP ni otro selector global

#### Scenario: Documento histórico inactivo
- **WHEN** una operación de lectura histórica vigente resuelve por ID explícito una plantilla inactiva
- **THEN** conserva la resolución ya autorizada sin sustituir ID por la default y sin habilitar por ello enviar/tomar

