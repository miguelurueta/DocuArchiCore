## ADDED Requirements

### Requirement: RQ-01 Separar scripts
El paquete SHALL contener prevalidación técnica separada y un principal limitado a DML solicitado, control mínimo de paquete y final de ensayo. MUST mantener verificación posterior separada.

#### Scenario: Crear OCR
- **WHEN** se genera el catálogo OCR predeterminado
- **THEN** 02 contiene creación de menús/permiso/relaciones, sin information_schema ni UPDATE de Contexto Histórico/Terceros

### Requirement: RQ-02 Mantener vínculo transaccional
El principal SHALL escribir solo tras prevalidación aprobada de su mismo plan/revisión/fingerprint en la misma conexión; MUST limpiar autorización antes del final transaccional.

#### Scenario: Principal aislado
- **WHEN** se ejecuta 02 sin 00 o en otra conexión
- **THEN** no aplica DML

#### Scenario: Paquete diferente
- **WHEN** se combina prevalidación de un paquete con principal de otro
- **THEN** no aplica DML

### Requirement: RQ-03 Exportar y operar archivos coherentes
El API SHALL exportar cinco archivos con integridad y autorización existentes; UI/informe SHALL explicar orden, conexión común, ROLLBACK/COMMIT y regeneración de paquetes previos.

#### Scenario: Descarga
- **WHEN** una sesión autorizada descarga prevalidación
- **THEN** obtiene bytes cuyo hash coincide; otra sesión no puede leerlos

### Requirement: RQ-04 Preservar compatibilidad observable
El cambio SHALL conservar mensajes/códigos/estados HTTP existentes y seguridad, evidenciar pruebas reales, declarar extensión del inventario y límites sobre MySQL 5.1.

#### Scenario: Repetición controlada
- **WHEN** se repite 00 + copia revisada de 02 con COMMIT
- **THEN** no duplica filas ni cambia auditoría previa
