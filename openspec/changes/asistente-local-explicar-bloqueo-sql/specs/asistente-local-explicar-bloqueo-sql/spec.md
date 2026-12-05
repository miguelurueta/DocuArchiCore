## ADDED Requirements

### Requirement: RQ-01 Explicar bloqueo
La UI SHALL explicar junto al botón por qué no se genera SQL, distinguir reservas y confirmaciones y conservar bloqueo del servidor.

#### Scenario: Borrador confirmado
- **WHEN** se marca revisión pero el plan no es aplicable por falta de IDs
- **THEN** el botón permanece deshabilitado y se muestran menús pendientes y acción de corrección

### Requirement: RQ-02 Volver a reservas
La UI SHALL volver a destino y enfocar una reserva pendiente sin borrar valores; MUST invalidar el plan y exigir prepararlo nuevamente.

#### Scenario: Completar reservas
- **WHEN** el operador usa Completar reservas
- **THEN** conserva responsable/motivo/reservas, llega al campo pendiente y no conserva plan exportable

### Requirement: RQ-03 Exportar con requisitos
La UI SHALL habilitar exportación solo con plan aplicable y confirmaciones requeridas; el servidor MUST seguir rechazando exportación directa de borradores.

#### Scenario: Plan listo
- **WHEN** se completa la reserva real y prepara una propuesta aplicable, luego confirma revisión
- **THEN** se habilita generar el paquete existente, sin cambiar contrato ni ejecutar SQL
