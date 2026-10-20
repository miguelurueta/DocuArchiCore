# jira-scrum-427 Specification

## Purpose
TBD - created by archiving change scrum-427-correccion-subserie-expediente. Update Purpose after archive.
## Requirements
### Requirement: RQ-08 Escritura y validación coherentes
El backend MUST aceptar nombre de hasta 70 caracteres, permitir renombrado con identidad por ID y concurrencia vigente, conservar propiedades opcionales omitidas al editar y distinguirlas de borrado explícito. MUST transportar y persistir tema, asunto, observación y solicitante en columnas propias y exponerlos en lectura. Los contadores MUST permanecer derivados y las propiedades JSON desconocidas MUST ser rechazadas.

#### Scenario: Omisión en edición
- **WHEN** un PUT válido omite campos opcionales
- **THEN** se conservan sus valores persistidos y se validan las relaciones y fechas efectivas

#### Scenario: Cambio y borrado explícitos
- **WHEN** se envían nombre válido y valores opcionales explícitos con versión vigente
- **THEN** se persiste el nombre sin cambiar ID y los campos opcionales se modifican o borran conforme a sus reglas

#### Scenario: Entrada inválida
- **WHEN** se supera un límite, se envía nombre vacío explícito en PUT, un campo desconocido o una fecha no calculable
- **THEN** se rechaza funcionalmente antes de escribir sin cambiar expediente ni auditoría

### Requirement: RQ-07 QA real encadenado de registro y edición
El escenario backend MUST reutilizar la infraestructura E2E vigente, registrar un expediente propio y editar ese mismo ID después de verificar su creación. MUST comprobar todas las propiedades del contrato soportado, conservación de columnas no modificadas, auditoría, XML y rechazo de concurrencia sin escrituras adicionales.

#### Scenario: Registro seguido de edición
- **WHEN** se ejecuta con ambiente, cuenta y fixtures autorizados
- **THEN** cada caso encadena POST, consulta SQL/HTTP, PUT y nueva consulta, comprobando nombre manual/generado, duplicados, clasificación y descripciones

#### Scenario: Campo sin contrato o ejecución pendiente
- **WHEN** un campo no admite escritura por API o no se ha ejecutado el escenario real
- **THEN** la evidencia identifica la limitación sin presentar pruebas del runner como validación real de ese campo

#### Scenario: Fallo durante una ejecución
- **WHEN** una operación o comprobación falla
- **THEN** se detienen nuevas mutaciones y se conserva evidencia sanitizada de casos e IDs creados sin borrar registros ajenos ni reintentar escrituras automáticamente

### Requirement: RQ-04 Nombre manual o generado en creación
La creación MUST guardar el nombreExpediente informado en CODIGO_UNICO, aceptar nombres repetidos y generar el código solo cuando el nombre esté ausente, sea null, vacío o solo espacios. El nombre efectivo MUST respetar el límite de 70 caracteres sin truncamiento.

#### Scenario: Nombre informado
- **WHEN** el frontend envía nombreExpediente prueba2
- **THEN** CODIGO_UNICO contiene prueba2 y se conservan la asignación de ID y el mecanismo de consecutivo

#### Scenario: Nombre ausente
- **WHEN** el nombre no está informado o solo contiene espacios
- **THEN** la creación no lo rechaza como obligatorio y CODIGO_UNICO se obtiene del generador existente

#### Scenario: Nombre repetido
- **WHEN** dos creaciones válidas informan el mismo nombre
- **THEN** ambas pueden persistir con ID_EXPEDIENTE distintos sin rechazo por duplicidad del nombre

#### Scenario: Nombre demasiado largo
- **WHEN** el nombre efectivo supera 70 caracteres
- **THEN** se rechaza antes de escribir sin truncarlo ni sustituirlo por un código generado

### Requirement: RQ-05 Tema y asunto independientes
El flujo de creación MUST transportar temaExpediente y asuntoExpediente desde los controles existentes a TEMA_EXPEDIENTE y ASUNTO_EXPEDIENTE respectivamente, sin reemplazarlos con el nombre ni con CODIGO_UNICO.

#### Scenario: Tres valores distintos
- **WHEN** se informa nombreExpediente prueba2, temaExpediente Tema A y asuntoExpediente Asunto B
- **THEN** cada valor se guarda en su columna correspondiente sin pérdida en el request

#### Scenario: Nombre generado con descripciones informadas
- **WHEN** falta el nombre y se informan tema y asunto
- **THEN** se genera únicamente CODIGO_UNICO y se conservan los valores independientes de tema y asunto

### Requirement: RQ-06 Evidencia separada de la ampliación
La entrega MUST distinguir la corrección de subserie ya probada de la ampliación de nombre/tema/asunto pendiente, y revisar consumidores y composición antes de publicar.

#### Scenario: Evidencia anterior
- **WHEN** se consultan las 38 pruebas aprobadas del fix de subserie
- **THEN** no se presentan como validación de nombre opcional, duplicados ni transporte independiente de tema/asunto

### Requirement: RQ-01 Nombre fisico y mapeo compatible
El lookup compartido MUST consultar Nombre_Subserie AS Name y conservar firmas y contratos conforme a openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Subserie valida
- **WHEN** las referencias anteriores y la subserie son validas
- **THEN** el lookup devuelve su nombre en SubSerie sin error SQL

### Requirement: RQ-02 Filtros y ausencia de subserie
El lookup MUST preservar filtros de identidad, serie, instrumento, estado y publicidad, y omitir la consulta de subserie cuando su identificador es null.

#### Scenario: Referencia incompatible
- **WHEN** la subserie no existe, pertenece a otra serie o instrumento, esta inactiva o no es publica
- **THEN** el lookup devuelve null y sus consumidores rechazan la referencia antes de escribir

#### Scenario: Sin subserie
- **WHEN** IdSubSerie es null y las restantes referencias son validas
- **THEN** el lookup tiene exito con SubSerie null

### Requirement: RQ-03 Evidencia reproducible
La entrega MUST distinguir pruebas aprobadas, omitidas y pendientes con trazabilidad a SCRUM-427.

#### Scenario: Regresion SQL
- **WHEN** se ejecuta el repositorio con Dapper y MySQL aislado con el identificador esperado
- **THEN** la prueba falla con la proyeccion anterior y pasa con la corregida

#### Scenario: Validacion funcional autorizada
- **WHEN** existen ambiente y cuentas autorizados para creacion y edicion
- **THEN** se registran respuestas, persistencia, auditoria y XML aplicable con y sin subserie sin exponer secretos

#### Scenario: Ambiente no autorizado
- **WHEN** no existe autorizacion explicita para escrituras E2E
- **THEN** la validacion queda pendiente y no se presenta como PASS ni se cierra el cambio

