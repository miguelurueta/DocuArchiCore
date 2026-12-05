## Purpose

Entregar paquetes completos y explicables de SQL y reportes HTML, ligados a una
propuesta revisada, para ensayo y aplicación manual del DBA con comprobación
posterior de lectura y preservación de evidencia.

## ADDED Requirements

### Requirement: RQ-14 SQL completo para filas y relaciones necesarias
El asistente SHALL generar del plan las altas o reactivaciones autorizadas y sus
relaciones de permiso, perfil, nodo y usuario, sin sentencias incompletas ni
sustituciones textuales de plantillas específicas OCR para otros perfiles.
SHALL preservar datos existentes equivalentes y auditar responsable/motivo.
SHALL NOT generar creación de usuarios, concesiones masivas o cambios de esquema.

#### Scenario: Alta personalizada completa
- **WHEN** se revisa un plan de menú, permiso y perfil nuevos con asignación individual
- **THEN** el SQL contiene todas las filas/relaciones necesarias en orden de dependencia y su verificación, no solo parámetros de ejemplo.

#### Scenario: Preset OCR ya provisionado
- **WHEN** existen nodos, permisos o asignaciones equivalentes del recorrido OCR
- **THEN** se conservan sus IDs y auditoría y una repetición no duplica registros.

### Requirement: RQ-15 IDs reservados y borradores no aplicables
Para nodos nuevos el asistente SHALL exigir IDs reservados por DBA y referencia
de reserva, contrastar colisiones y validar precondiciones antes de emitir un
paquete aplicable. Sin esos datos SHALL permitir solo borrador claramente marcado
con parámetros NULL que no habiliten escrituras. SHALL NOT elegir MAX(id)+1.

#### Scenario: Reserva válida
- **WHEN** los IDs declarados están aprobados y no colisionan
- **THEN** el paquete identifica la reserva y prepara los IDs exactos del plan.

#### Scenario: Reserva ausente o colisión
- **WHEN** falta la reserva o un ID pertenece a otro nodo
- **THEN** el resultado es borrador no aplicable o conflicto bloqueante, nunca una reasignación automática.

### Requirement: RQ-16 Ensayo, aplicación manual y precondiciones
El SQL SHALL contener precondiciones de base, estado relevante, identidades y
equivalencia, cambios de datos transaccionales acotados, comprobación final y
alternativa explícita de ensayo con ROLLBACK y alternativa de aplicación con COMMIT
según RQ-37..39. Las precondiciones inválidas SHALL impedir escrituras.
El procedimiento SHALL exigir cliente con parada al primer error, ejecución
completa del archivo02 elegido, con configuracion editable y validaciones propias, y ROLLBACK ante fallo.00 es diagnostico opcional cerrado y03 declara sus personas (D-16/RQ-46..48). SHALL NOT ejecutar esos pasos
desde la herramienta ni prometer reversión de DDL.

#### Scenario: Ensayo de un plan válido
- **WHEN** el DBA ejecuta el archivo de ensayo sobre tablas transaccionales compatibles
- **THEN** observa los resultados esperados y al terminar otra conexión confirma que no se guardaron los cambios.

#### Scenario: Aplicación equivalente repetida o fallo intermedio
- **WHEN** el DBA repite una aplicación ya equivalente, o el cliente se detiene por un error intermedio
- **THEN** no hay duplicados ni reinicio de auditoría, o el ROLLBACK conserva el estado previo sin continuar hasta COMMIT.

#### Scenario: Base o estado previo no coincide
- **WHEN** las precondiciones del archivo no coinciden con el ambiente de ejecución
- **THEN** no se aplican cambios y el resultado indica revisión pendiente.

### Requirement: RQ-17 Exportación confinada, segura y coherente
El asistente SHALL escribir bajo una raíz de salida local configurada al inicio,
con nombres derivados de planId, sin rutas arbitrarias desde HTTP, sobreescritura
de otros paquetes ni exposición de archivos parciales. SHALL codificar valores
SQL/HTML sin depender de modos de escape y rechazar texto incompatible con el
charset del destino. SHALL excluir credenciales, tokens y SQL en los logs.

#### Scenario: Exportación completa
- **WHEN** todos los archivos del plan se generan correctamente dentro del límite
- **THEN** se publica un paquete único con hashes, reporte autónomo, SQL de ensayo y verificación, sin CDN ni secretos.

#### Scenario: Inyección, path traversal o fallo al escribir
- **WHEN** hay contenido con comillas/control, una ruta no admitida o una escritura incompleta
- **THEN** el contenido se codifica o rechaza, no escapa de la raíz y no se entrega un paquete parcial como éxito.

### Requirement: RQ-18 Reporte y comprobación posterior a la aplicación
El reporte SHALL explicar servidor/base autorizados, identidades seleccionadas,
filas existentes/propuestas, impacto, árbol, reserva, fingerprint, pasos y límites.
La verificación posterior SHALL consultar datos reales y distinguir pendiente,
coincidente y divergente. SHALL NOT confiar en una declaración manual para
afirmar que el DBA aplicó SQL o que el login, menú de producto y pantalla funcionan.

#### Scenario: DBA guarda el cambio esperado
- **WHEN** la lectura posterior coincide con el plan aplicado
- **THEN** el asistente informa coincidencia de datos y los pasos separados de nuevo login y comprobación del menú.

#### Scenario: Cambio no aplicado o divergente
- **WHEN** faltan filas o sus valores son diferentes del plan
- **THEN** se muestran pendientes/diferencias sin marcarlas como éxito ni realizar reparaciones.
