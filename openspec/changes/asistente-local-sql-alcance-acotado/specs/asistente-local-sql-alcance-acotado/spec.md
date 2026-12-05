## ADDED Requirements

### Requirement: RQ-01 Limitar precondiciones
El asistente SHALL generar precondiciones solo de registros afectados y dependencias, sin conteos globales ni volcado de filas ajenas.

#### Scenario: Cambio ajeno
- **WHEN** cambia un perfil/menú ajeno a la operación
- **THEN** exportación y ejecución del ensayo siguen admitidas si las dependencias están intactas

### Requirement: RQ-02 Proteger dependencias
El alcance SHALL incluir ancestros, rutas, relaciones completas por dueño, perfiles/permisos, actores y membresías compartidas revisadas. MUST rechazar cambios pertinentes o relaciones adicionales no previstas.

#### Scenario: Vínculo extra
- **WHEN** se agrega un permiso no previsto a un menú involucrado
- **THEN** revalidación o guards impiden aplicar el paquete

### Requirement: RQ-03 Mantener semántica SQL
El SQL SHALL conservar transacción, IDs automáticos, padres antes de hijos, ejecución repetible, auditoría y ensayo ROLLBACK, con texto seguro y legible.

#### Scenario: Repetir aplicación
- **WHEN** se ejecuta la misma copia revisada con COMMIT sobre sus filas equivalentes
- **THEN** no duplica registros ni modifica auditoría previa

### Requirement: RQ-04 Tamaño y compatibilidad
El tamaño del SQL MUST NOT crecer con filas ajenas; contratos y diagnóstico HTTP SHALL mantener envelope/estados/códigos existentes con evidencia de compatibilidad incremental.

#### Scenario: Catálogo ajeno grande
- **WHEN** aumenta el catálogo sin cambiar el cierre de dependencias
- **THEN** SQL y alcance permanecen equivalentes salvo metadatos de plan
