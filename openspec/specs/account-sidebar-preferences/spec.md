# account-sidebar-preferences Specification

## Purpose
Permitir que cada usuario autorizado conserve una combinación personal de color y patrón del sidebar, durable entre sesiones y compartida por los módulos vinculados a su cuenta canónica, con aislamiento, concurrencia y errores verificables.
## Requirements
### Requirement: RQ-01 Acceso autenticado y propósito permitido

Las dos operaciones MUST exigir autenticación válida y acceso vigente. Una identidad ausente, inválida o expirada MUST responder 401 SIDEBAR_PREFERENCE_UNAUTHORIZED. Un principal autenticado con propósito de recuperación o contexto no permitido MUST responder 403 SIDEBAR_PREFERENCE_FORBIDDEN.

#### Scenario: Token ausente o expirado
- **WHEN** se consulta o guarda sin autenticación válida
- **THEN** se devuelve 401 sin consultar ni modificar preferencias

#### Scenario: Token de recuperación
- **WHEN** un principal autenticado presenta un token de propósito RECOVERY
- **THEN** se devuelve 403 y no se accede a las preferencias

### Requirement: RQ-02 Propiedad canónica compartida entre módulos

El sistema MUST resolver el propietario desde la identidad validada y su relación acreditada con la cuenta de Gestión. Una misma cuenta canónica MUST recuperar la misma preferencia desde Gestión, Workflow, Workflow extendido, DocuArchi y Radicación cuando cada acceso esté autorizado. Los identificadores numéricos de módulos distintos MUST NOT confundirse por igualdad de valor.

#### Scenario: Misma cuenta en dos módulos
- **WHEN** dos identidades autorizadas de módulos distintos resuelven al mismo propietario canónico
- **THEN** ambas consultan la misma configuración y comparten su revisión

#### Scenario: Identificadores iguales con propietarios diferentes
- **WHEN** usuarios de módulos distintos tienen el mismo identificador numérico pero propietarios diferentes
- **THEN** cada solicitud accede solo a la preferencia de su propietario

### Requirement: RQ-03 Acreditación de ámbito y vigencia

El sistema MUST validar el contexto autorizado de empresa/módulo y la existencia, estado y vigencia aplicables al origen y propietario. Un vínculo ausente, inexistente o no acreditable MUST provocar rechazo controlado sin defaults exitosos ni reparación automática. Un fallo técnico de resolución MUST conservarse como error técnico, no como denegación funcional o ausencia.

#### Scenario: Vínculo ausente o propietario inactivo
- **WHEN** la identidad autenticada no tiene vínculo acreditable o su propietario no tiene acceso vigente
- **THEN** se devuelve 403 sin leer ni crear una preferencia

#### Scenario: Fuente temporalmente no disponible
- **WHEN** la resolución del propietario falla por una dependencia temporalmente indisponible identificada
- **THEN** se devuelve 503 SIDEBAR_PREFERENCE_UNAVAILABLE y no se presenta un usuario inexistente

#### Scenario: Inversa ambigua y vínculo directo acreditado
- **WHEN** existen relaciones inversas duplicadas pero el vínculo directo y el ámbito de la solicitud están acreditados
- **THEN** el propietario procede del vínculo acreditado y no de elegir la primera coincidencia inversa

### Requirement: RQ-04 Solicitud estricta sin selección de propietario

PUT MUST aceptar exactamente sidebarColor y sidebarPattern como strings, y expectedRevision como número entero entre 0 y 2147483647. Los tres campos MUST estar presentes. Campos adicionales/duplicados, null, omisiones o tipos incorrectos MUST producir 400 SIDEBAR_PREFERENCE_INVALID sin escritura. El cliente MUST NOT seleccionar propietario, empresa, organización, conexión ni timestamps en body/query; GET MUST carecer de parámetros funcionales.

#### Scenario: Revisión omitida
- **WHEN** el body omite expectedRevision
- **THEN** se devuelve 400 y no se interpreta la omisión como revisión cero

#### Scenario: Selector ajeno o fecha enviada
- **WHEN** la solicitud incorpora un identificador de propietario o timestamp como campo adicional o selector de query
- **THEN** se devuelve 400 sin acceder a una cuenta elegida por el cliente

#### Scenario: Tipo JSON incorrecto o nombre duplicado
- **WHEN** se envía revisión como string, fracción, null o fuera del rango, o una propiedad repetida
- **THEN** la solicitud se rechaza con 400 sin modificación parcial

### Requirement: RQ-05 Catálogos exactos

El sistema MUST aceptar colores blue, violet, lightBlue, sky, white y gray, y patrones none, school, technology, documents, geometry y nature, con sensibilidad a mayúsculas. Los 36 pares MUST ser válidos. Códigos desconocidos, espacios añadidos, CSS o URLs MUST rechazarse sin normalización silenciosa.

#### Scenario: Combinación permitida
- **WHEN** se guarda cualquiera de los 36 pares con revisión vigente
- **THEN** el par se acepta conforme a las reglas de versión

#### Scenario: Diferencia de mayúsculas o recurso visual
- **WHEN** se envía Blue, un código con espacios o una URL en lugar de un identificador permitido
- **THEN** se devuelve 400 y se conserva la configuración previa

### Requirement: RQ-06 Ausencia real y lectura sin escritura

GET MUST devolver blue, none, revision 0 y updatedAt null cuando el propietario válido no tenga configuración persistida. La consulta MUST NOT crear filas ni modificar fechas/revisión. Los fallos de consulta MUST NOT responder defaults con success true.

#### Scenario: Primer acceso válido sin configuración
- **WHEN** un propietario autorizado consulta sin registro persistido
- **THEN** obtiene los defaults con revisión cero y fecha null, sin escrituras

#### Scenario: Lectura fallida
- **WHEN** falla la consulta de persistencia
- **THEN** se devuelve el error correspondiente y no una lectura exitosa con defaults

### Requirement: RQ-07 Respuesta y caché

GET y PUT exitosos MUST responder HTTP 200 con el sobre success/message/data/errors y metadatos compatibles con el sistema. data MUST contener sidebarColor, sidebarPattern, revision y updatedAt con esos nombres JSON. updatedAt MUST ser null por ausencia o ISO 8601 UTC por persistencia. Las respuestas MUST llevar Cache-Control: no-store.

#### Scenario: Consulta persistida
- **WHEN** se consulta una preferencia existente
- **THEN** se devuelve el par, revisión y fecha realmente persistidos con nombres JSON y no-store correctos

#### Scenario: Error de binding HTTP real
- **WHEN** el framework rechaza el JSON recibido en el nuevo endpoint
- **THEN** se devuelve el sobre de error acordado, no un contrato alternativo accidental

### Requirement: RQ-08 Primera persistencia

Un PUT válido con expectedRevision 0 y ausencia real MUST crear una sola configuración en revisión 1. La respuesta exitosa MUST emitirse después de confirmar la persistencia del par completo.

#### Scenario: Primera escritura
- **WHEN** un propietario sin configuración guarda un par válido con revisión cero
- **THEN** se persiste el par en revisión 1 y se devuelve 200 tras confirmarlo

#### Scenario: Revisión positiva sin registro
- **WHEN** no existe configuración y se envía expectedRevision mayor que cero
- **THEN** se devuelve 409 SIDEBAR_PREFERENCE_CONFLICT sin crear el registro

### Requirement: RQ-09 Cambio real y operación sin cambios

Con revisión vigente, un cambio de color o patrón MUST persistir ambos valores e incrementar la revisión una sola vez. El mismo par con revisión vigente MUST devolver el registro actual sin modificar revisión ni fechas.

#### Scenario: Cambio de un valor
- **WHEN** la revisión coincide y cambia solo el patrón
- **THEN** se conserva el color enviado como parte del par, se persiste el patrón y la revisión aumenta en uno

#### Scenario: Mismo par con revisión vigente
- **WHEN** el par y la revisión coinciden con el estado persistido
- **THEN** se devuelve 200 con la misma revisión y fechas

### Requirement: RQ-10 Conflicto antes de comparar contenido

Una revisión distinta de la persistida MUST producir 409 SIDEBAR_PREFERENCE_CONFLICT sin escritura, incluso cuando el par enviado coincide con el actual. El sistema MUST NOT actualizar automáticamente la revisión del cliente y repetir una escritura.

#### Scenario: Revisión obsoleta con par diferente
- **WHEN** se guarda un borrador basado en una revisión anterior
- **THEN** se devuelve 409 y permanece el estado confirmado más reciente

#### Scenario: Revisión obsoleta con par idéntico
- **WHEN** los valores coinciden pero expectedRevision es obsoleta
- **THEN** se devuelve igualmente 409 sin alterar revisión o fecha

### Requirement: RQ-11 Creación y edición concurrentes

Dos primeras escrituras simultáneas del mismo propietario con revisión cero MUST producir una sola configuración, un ganador y un 409. Dos cambios simultáneos que compiten por una revisión existente MUST permitir un ganador, incrementar una sola vez y rechazar al otro sin actualización parcial.

#### Scenario: Primera creación simultánea
- **WHEN** dos solicitudes independientes guardan por primera vez con revisión cero
- **THEN** una confirma revisión 1 y otra obtiene 409; existe una sola configuración

#### Scenario: Edición simultánea
- **WHEN** dos solicitudes distintas intentan cambiar la misma revisión
- **THEN** solo una confirma su par y la otra obtiene 409, sin mezcla de valores

### Requirement: RQ-12 Límite de revisión

Una modificación real sobre revisión 2147483647 MUST rechazarse con 409 SIDEBAR_PREFERENCE_CONFLICT y un mensaje funcional que identifique el límite. El sistema MUST NOT desbordar, reiniciar la revisión ni sugerir un reintento automático equivalente. Un par idéntico con revisión máxima vigente MUST conservar el éxito sin cambios.

#### Scenario: Cambio real con revisión máxima
- **WHEN** la configuración está en revisión máxima y se solicita otro par con esa revisión
- **THEN** se devuelve el conflicto por límite, conservando todos los valores y fechas

#### Scenario: Mismo par en revisión máxima
- **WHEN** se envía el par actual con revisión máxima vigente
- **THEN** se devuelve el estado existente sin incrementar ni fallar por overflow

### Requirement: RQ-13 Fechas de registro y modificación

El servidor MUST generar created_at y updated_at en UTC al persistir por primera vez, con el mismo valor y precisión almacenada. Un cambio real MUST conservar creación y reasignar modificación; una operación sin cambio MUST conservar ambas. Ninguna solicitud de consulta, navegación, renovación o cierre de sesión MUST modificarlas. La revisión, no la fecha, resuelve concurrencia.

#### Scenario: Creación y modificación
- **WHEN** se crea y posteriormente modifica una configuración
- **THEN** creación permanece estable y updatedAt refleja el instante UTC persistido del cambio con la precisión disponible

#### Scenario: Cambios dentro del mismo segundo
- **WHEN** dos modificaciones sucesivas ocurren dentro de la misma unidad de precisión temporal almacenada
- **THEN** pueden compartir fecha, pero sus revisiones distinguen el orden sin inventar timestamps futuros

### Requirement: RQ-14 Atomicidad y resultados inciertos

Un fallo con rollback confirmado MUST conservar el estado previo completo. El sistema MUST NOT confirmar éxito antes del commit. Ante commit incierto o pérdida de respuesta, MUST permitir consultar el estado persistido para reconciliar y MUST NOT afirmar ausencia de escritura si no puede acreditarla.

#### Scenario: Fallo anterior a commit
- **WHEN** la operación falla y el rollback queda confirmado
- **THEN** no queda color/patrón parcial ni revisión adelantada

#### Scenario: Commit incierto
- **WHEN** la dependencia no permite determinar si confirmó el guardado
- **THEN** se devuelve un diagnóstico seguro y GET permite determinar el estado, sin reintento ciego

#### Scenario: Respuesta perdida tras confirmación
- **WHEN** el guardado se confirmó pero el cliente no recibió la respuesta
- **THEN** un GET posterior recupera el par/revisión persistidos para reconciliar

### Requirement: RQ-15 Durabilidad y ciclo de vida

La configuración MUST sobrevivir al reinicio de aplicación, cambio de sesión y acceso desde otro equipo de la misma cuenta. Logout y desactivación de cuenta MUST conservar el dato; una cuenta inhabilitada MUST dejar de poder acceder. Restablecer MUST usar el mismo PUT con blue/none y revisión conocida.

#### Scenario: Nueva sesión y reinicio
- **WHEN** el usuario vuelve con otra sesión después de reiniciar la aplicación
- **THEN** recupera la última configuración confirmada y su revisión

#### Scenario: Restablecimiento
- **WHEN** se guarda blue/none con revisión vigente
- **THEN** se aplican las mismas reglas de cambio/no cambio y se conserva la fecha de creación

### Requirement: RQ-16 Diagnóstico seguro y correlacionado

Los errores MUST separar código público estable, mensaje funcional y diagnóstico técnico disponible conforme a ERR-01..08. La causa y su cadena MUST preservarse entre capas, también en resultados fallidos sin excepción, diferenciando fallos secundarios. Las respuestas y logs MUST estar correlacionados por requestId y sanitizados antes de truncar, sin secretos ni datos sensibles. Production MUST mantener el diagnóstico seguro visible en la respuesta HTTP.

#### Scenario: Resultado fallido sin excepción
- **WHEN** una dependencia devuelve un resultado fallido con causa disponible sin lanzar excepción
- **THEN** HTTP y logs conservan la clasificación y correlación seguras, sin presentar ausencia de datos como éxito

#### Scenario: Fallo secundario de rollback
- **WHEN** una operación falla y también falla el rollback
- **THEN** el diagnóstico distingue la causa principal de la secundaria sin exponer contenido crudo

#### Scenario: Production y sanitización
- **WHEN** una causa contiene SQL, token, ruta o datos personales, incluso después de un prefijo largo
- **THEN** la respuesta Production y los logs eliminan esos contenidos antes de truncar y conservan requestId

### Requirement: RQ-17 Compatibilidad y superficie API

La entrega MUST añadir solo las dos operaciones previstas y conservar las rutas, serialización, códigos/estados y autorización de las operaciones existentes. La normalización de autenticación del nuevo componente MUST preservar la ruta histórica de tipologías y el comportamiento JWT fuera de su alcance. OpenAPI MUST describir Cuenta.Preferencias, enums, nulabilidad, ejemplos y códigos HTTP.

#### Scenario: Comparación OpenAPI
- **WHEN** se compara la superficie anterior y posterior
- **THEN** aparecen GET y PUT de sidebar y sus esquemas, mientras las operaciones históricas conservan sus contratos

#### Scenario: Regresión de autorización existente
- **WHEN** se prueba una solicitud no autorizada del sidebar y otra de la ruta histórica de tipologías en el mismo host
- **THEN** cada una conserva el contrato que le corresponde sin sustitución accidental de handlers

### Requirement: RQ-18 Entrega verificable de SCRUM-508

La entrega MUST cumplir ERR-01..08, LEG-01..08 y DOC-01..08 aplicables, con pruebas y evidencia propias de SCRUM-508. La persistencia y las carreras MUST probarse con el motor autorizado y conexiones independientes; las respuestas MUST observarse por HTTP serializado en Production. La integración final MUST identificar siete commits y completar la entrega local requerida, sin certificar pruebas con datos de otro SCRUM.

#### Scenario: Evidencia ajena o prueba no ejecutada
- **WHEN** un resultado corresponde a SCRUM-506, al PR documental #812 o a una prueba no ejecutada
- **THEN** se conserva como antecedente o pendiente y no se presenta como PASS de la implementación SCRUM-508

#### Scenario: Cierre de integración
- **WHEN** se solicita aprobar la integración funcional
- **THEN** existen resultados propios de aislamiento, concurrencia, durabilidad, diagnóstico y documentación/legibilidad ligados a los commits entregados

