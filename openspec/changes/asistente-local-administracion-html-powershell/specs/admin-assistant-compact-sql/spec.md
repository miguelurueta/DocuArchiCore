## ADDED Requirements

### Requirement: RQ-49 SQL compacto sin perder autonomia
Los SQL nuevos SHALL conservar configuracion propia, transaccion completa, revalidacion de personas/esquema/estado y finales de ensayo/aplicacion de D-16. MUST reducir la repeticion del generador: una sentencia de acumulacion por condicion y una consulta por tabla para metadatos, con comparacion exacta y diferenciacion NULL/vacio. SHALL NOT introducir hashes de datos, GROUP_CONCAT truncable, procedimientos persistentes, DDL ni ejecucion SQL desde HTTP.

#### Scenario: Mismo plan y destino
- **WHEN** se comparan salidas del mismo fixture antes y despues de compactar
- **THEN** los archivos00/02 reducen bytes y lineas, conservan identidades/auditoria y no dependen de otros archivos

### Requirement: RQ-50 Comprobaciones compactas equivalentes
El SQL SHALL seguir bloqueando cambios relevantes de columnas, filas, miembros, permisos y personas. Metadatos SHALL comparar tipo, nullable, longitud, charset y extra por columna; las columnas adicionales fuera del alcance no deben invalidar el plan. La representacion debe ser exacta y no ambigua, sin limites de concatenacion agregada. SHALL conservar diagnostico de condiciones fallidas, sin repetir tres SET y una explicacion larga por comprobacion.

#### Scenario: Cambio de metadatos
- **WHEN** cambia un atributo de columna requerido, falta una columna o cambia una relacion relevante
- **THEN** la alternativa02 autonoma informa precondiciones0 e impide DML

### Requirement: RQ-51 Evidencia propia del incremento
La implementacion SHALL conservar evidencia D-16 historica y registrar documentacion, comparacion antes/despues y pruebas actuales en SCRUM-PENDIENTE-sql-compacto. Compatibilidad MySQL5.1 SHALL declararse solo para operaciones realmente probadas; SQL Docker5.7 no certifica DML5.1. No cambia contrato HTTP ni requiere CI nuevo.

#### Scenario: Entrega
- **WHEN** termina la correccion
- **THEN** existe evidencia con hashes actuales, limites y medicion del tamano; el asistente actualizado permite regenerar los paquetes inmutables anteriores
