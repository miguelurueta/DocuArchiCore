## ADDED Requirements

### Requirement: RQ-01 Identificar campo inválido
La UI SHALL indicar el campo con mensaje accesible y foco, sin enviar la petición de plan si sus campos locales son inválidos.

#### Scenario: Motivo vacío
- **WHEN** se prepara una propuesta con responsable válido y motivo vacío o espacios
- **THEN** se indica Motivo obligatorio junto al campo, se enfoca y no se envía el plan

### Requirement: RQ-02 Respetar condiciones
La UI SHALL validar responsable, motivo, parejas de reservas y asignación opcional solo cuando corresponde, preservando borrador sin reservas. Constructor y perfil SHALL validar sus campos activos antes de editar definición.

#### Scenario: Borrador sin reservas
- **WHEN** responsable y motivo son válidos y reservas vacías
- **THEN** se envía reservas vacías para que el servidor prepare borrador

#### Scenario: Reserva parcial
- **WHEN** hay ID sin referencia o referencia sin ID
- **THEN** se indica el campo faltante y no se envía plan

#### Scenario: Perfil reutilizado
- **WHEN** el perfil está en modo requerir
- **THEN** no se exige nombre de perfil definido

### Requirement: RQ-03 Mantener contratos existentes
La UI SHALL mantener CSRF/inicialización y payloads existentes; el servidor sigue siendo autoridad final sin cambios HTTP en este alcance.

#### Scenario: Corrección de entrada
- **WHEN** el operador corrige el campo y vuelve a preparar
- **THEN** se retira su error y se envía el payload existente con valores válidos
