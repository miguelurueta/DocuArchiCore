## ADDED Requirements

### Requirement: RQ-52 Collations explicitas antes de concatenar
Las validaciones SQL SHALL usar operandos binarios en cada CONCAT_WS/NULLIF/IFNULL de diagnostico y metadatos, no solo convertir su resultado. MUST soportar conexiones latin1 y utf8 sobre metadatos latin1, sin cambiar collations de tablas ni configuracion global. Se conserva la representacion exacta de NULL/vacio, atributos y formato compacto.

#### Scenario: Cliente UTF8 y base latin1
- **WHEN** se ejecutan las sentencias generadas con SET NAMES utf8 en el servidor5.1
- **THEN** las validaciones no producen1270 y conservan sus resultados

### Requirement: RQ-53 Error de comprobacion no habilita DML
El generador SHALL iniciar aplicabilidad deshabilitada y contar solo las comprobaciones que terminaron su evaluacion. El resultado final MUST exigir todas las comprobaciones completadas y ausencia de fallos. Un error SQL o una sentencia omitida SHALL impedir DML aunque el cliente continue. Esto no sustituye la obligacion del DBA de detenerse al primer error ni promete atomicidad ante errores DML ignorados.

#### Scenario: El cliente continua tras error de validacion
- **WHEN** una comprobacion lanza un error o se omite y se ejecutan las siguientes
- **THEN** precondiciones_ok permanece0 y ningun INSERT/UPDATE condicionado aplica datos

### Requirement: RQ-54 Reproduccion y alcance de la evidencia
La correccion SHALL registrar el log aportado y lecturas del estado sin aplicar ni deshacer cambios reales. MUST probar SET/SELECT generados en conexiones latin1/utf8, distinguir esa prueba del SELECT global anterior y ejecutar DML exclusivamente en fixtures. Se conserva evidencia historica y documentacion propia en SCRUM-PENDIENTE-sql-collations.

#### Scenario: Compatibilidad real
- **WHEN** se verifica la correccion en la base configurada
- **THEN** solo ejecuta variables de sesion y SELECT en conexion dedicada; registra version, errores/codigos y resultados sin credenciales, SQL real ni datos personales
