## ADDED Requirements

### Requirement: RQ-46 Archivos SQL autonomos
Cada archivo SQL SHALL declarar su configuracion de personas. 00 SHALL ejecutar diagnostico y cerrar su transaccion sin DML. Cada alternativa 02 SHALL iniciar su propia transaccion, revalidar personas/esquema/estado del plan y terminar con ROLLBACK o COMMIT sin depender de variables, sellos o transacciones de otro archivo. 03 SHALL declarar personas y poder consultar desde una conexion nueva. Se mantienen seis archivos, rutas, autorizacion y hashes; los paquetes nuevos identifican templateVersion4. El DBA MUST ejecutar cada archivo completo en una conexion dedicada con parada al primer error, sin mezclar fragmentos de paquetes.

#### Scenario: Aplicacion sin prevalidacion previa
- **WHEN** el DBA configura y ejecuta 02-aplicacion en una conexion nueva sin ejecutar 00
- **THEN** valida el estado actual y aplica solo el plan autorizado si todas las comprobaciones son correctas

#### Scenario: Ensayo seguido de aplicacion en otra conexion
- **WHEN** se ejecuta 02-ensayo y despues 02-aplicacion en conexiones distintas
- **THEN** el ensayo revierte y la aplicacion vuelve a validar antes de confirmar, sin repetir 00

### Requirement: RQ-47 Comprobaciones separadas e identificables
El generador SHALL emitir comprobaciones individuales con identificador estable por paquete y diagnostico de las fallidas, sin una expresion IF que encadene todas las condiciones ni un UNION ALL de todas las columnas del esquema. MUST conservar comprobaciones de esquema, cierre de relaciones, estado previo, equivalencia, idempotencia y auditoria. Datos incompatibles SHALL impedir DML; un fallo SQL requiere detener el cliente y ejecutar ROLLBACK.

#### Scenario: El destino cambia despues del diagnostico
- **WHEN** 00 es correcto y cambia una fila relevante antes de ejecutar 02
- **THEN** 02 detecta el conflicto por sus propias consultas y no aplica el plan

### Requirement: RQ-48 Operacion y evidencia coherentes
UI, reporte y ayuda SHALL explicar configuracion por archivo, alternativas autonomas y regeneracion de paquetes antiguos. MUST conservar evidencias historicas y registrar inventario, cuatro vistas, casos y pruebas actuales en SCRUM-PENDIENTE-sql-autonomo. LEG C# y nuevas revisiones ERR SHALL declararse no aplicables si no cambian codigo C#, contratos HTTP o manejo de errores.

#### Scenario: Verificacion con personas editadas
- **WHEN** se ejecuta 03 en otra conexion con los valores usados al aplicar
- **THEN** consulta esas personas sin copiar estado de sesion; la verificacion HTTP conserva el plan original y puede indicar divergencia
