## ADDED Requirements

### Requirement: RQ-43 Personas parametrizadas en SQL
Las salidas SQL SHALL definir responsable_id y usuario_destinatario_id en el bloque editable de CADA archivo, sin consumir valores heredados de otra ejecucion (D-16/RQ-46). Las nuevas filas de auditoría SHALL usar responsable_id; destinatario solo en asignación ya solicitada/autorizada. IDs numéricamente iguales en auditoría histórica/membresías previas SHALL NOT reemplazarse globalmente. Modelo, formularios y contrato HTTP SHALL conservarse; proyección tipada solo para SQL.

#### Scenario: Cambiar responsable antes de validar
- **WHEN** el DBA cambia responsable_id en el bloque del archivo02 elegido por otro ID activo del mismo destino
- **THEN** nuevas auditorías usan ese ID y sus condiciones SQL lo comparan, sin cambiar responsables de registros conservados

### Requirement: RQ-44 Variables validadas en cada ejecucion
00 y cada alternativa02 SHALL validar ID positivo entero, existencia activa única y destinatario NULL cuando no hay asignación.02 SHALL comprobar por si mismo todo el estado del plan antes de DML, sin sellos de00. Estado previo del destinatario/relación incompatible SHALL bloquear en vez de reactivar o sobrescribir silenciosamente. Restricción de asignación a prueba local SHALL mantenerse en el plan.

#### Scenario: Variables cambiadas o no autorizadas
- **WHEN** el responsable configurado en02 esta inactivo o se introduce destinatario en un plan sin asignacion
- **THEN** precondiciones_ok no es1 y no se escriben filas ni eventos

### Requirement: RQ-45 Verificación SQL coherente con variables
03 SHALL declarar su propio bloque SET para filtrar destinatario y exponer auditoría real/configurada, sin asignar usuarios ni ampliar consultas a otros destinatarios si faltan variables. SHALL explicar que se configuran en03 los valores usados al aplicar y puede ejecutarse en una conexion nueva. Verificador HTTP SHALL seguir comparando el plan original sin inferir cambios manuales: si IDs se editaron puede devolver divergencia; no afirmar que se adaptó automáticamente.

#### Scenario: Verificar valores editados
- **WHEN** el DBA aplica con IDs variables distintos de los iniciales y ejecuta03 con ese mismo bloque de variables
- **THEN** consulta el destinatario y responsables aplicados; el ensayo conserva ROLLBACK y aplicación COMMIT sin cambios de interfaz
