## ADDED Requirements

### Requirement: RQ-01 Renovar uso activo
La UI SHALL renovar una sesión vigente durante interacción reciente y visible, a lo sumo cada cinco minutos y sin solicitudes concurrentes de renovación.

#### Scenario: Edición prolongada
- **WHEN** el operador interactúa con el formulario después de la última renovación
- **THEN** la UI recupera la misma sesión y conserva campos sin ejecutar acciones de negocio

### Requirement: RQ-02 Respetar inactividad
La UI MUST NOT renovar automáticamente documentos ocultos, sin actividad reciente o sin sesión inicializada. La política servidor SHALL conservar su timeout.

#### Scenario: Ventana abandonada
- **WHEN** no existe actividad reciente o el documento está oculto
- **THEN** no se envían renovaciones periódicas

### Requirement: RQ-03 Vencimiento sin resurrección
La UI SHALL detener renovación ante 401, conservar campos y explicar cómo iniciar otra sesión sin consumir un secreto anterior ni reintentar operaciones de negocio.

#### Scenario: Sesión rechazada
- **WHEN** el servidor devuelve 401 a la renovación
- **THEN** se exige ejecutar nuevamente el iniciador y no se crea una sesión anónima
