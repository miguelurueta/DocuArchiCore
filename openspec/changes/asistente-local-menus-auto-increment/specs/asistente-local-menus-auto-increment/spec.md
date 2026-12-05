## ADDED Requirements

### Requirement: RQ-01 Generar IDs en MySQL
El asistente SHALL omitir IdMenuPrincipal en INSERT de menús nuevos y resolver relaciones por ValueNode, con padres antes de hijos, sin reservas manuales ni MAX+1.

#### Scenario: Menús nuevos
- **WHEN** se prepara padre e hijo con esquema compatible y sin IDs
- **THEN** el plan es aplicable, MySQL genera IDs al aplicar y las relaciones quedan correctas

#### Scenario: Repetir SQL
- **WHEN** se ejecuta el mismo paquete sobre sus filas equivalentes
- **THEN** no duplica registros ni sobrescribe auditoría y verifica por códigos

### Requirement: RQ-02 Exigir esquema compatible
El servidor y SQL SHALL verificar AUTO_INCREMENT de IdMenuPrincipal y unicidad de ValueNode, sin depender del próximo contador.

#### Scenario: Esquema incompatible
- **WHEN** falta AUTO_INCREMENT o índice único ValueNode
- **THEN** se rechaza preparación/exportación mediante contrato seguro existente, sin reparar la base

#### Scenario: Rollback consume IDs
- **WHEN** un ensayo se revierte y el contador avanza
- **THEN** el plan puede aplicarse con IDs distintos siempre que el snapshot funcional siga equivalente

### Requirement: RQ-03 Eliminar reservas de interfaz y contratos
La UI SHALL omitir campos y ayudas de reserva. Los contratos de planes SHALL aceptar reservas ausentes o vacías y rechazar asignación manual explícita de PK.

#### Scenario: Operación normal
- **WHEN** se prepara y confirma una propuesta sin reservas
- **THEN** se genera el paquete existente de cuatro archivos con ensayo ROLLBACK

### Requirement: RQ-04 Preservar protecciones
El cambio SHALL conservar CSRF/Origin, sesión, confirmaciones, conflictos/snapshot, envelope HTTP y diagnóstico seguro correlacionado en Production, con evidencia de pruebas y compatibilidad incremental.

#### Scenario: Datos divergentes
- **WHEN** ValueNode existe con contenido incompatible o cambia el snapshot
- **THEN** se rechaza mediante conflicto, sin sobrescribir registros ni publicar paquete parcial
