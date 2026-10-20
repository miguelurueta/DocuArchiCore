## ADDED Requirements

### Requirement: RQ-01 Nombre fisico y mapeo compatible
El lookup compartido MUST consultar Nombre_Subserie AS Name y conservar firmas y contratos conforme a openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Subserie valida
- **WHEN** las referencias anteriores y la subserie son validas
- **THEN** el lookup devuelve su nombre en SubSerie sin error SQL

### Requirement: RQ-02 Filtros y ausencia de subserie
El lookup MUST preservar filtros de identidad, serie, instrumento, estado y publicidad, y omitir la consulta de subserie cuando su identificador es null.

#### Scenario: Referencia incompatible
- **WHEN** la subserie no existe, pertenece a otra serie o instrumento, esta inactiva o no es publica
- **THEN** el lookup devuelve null y sus consumidores rechazan la referencia antes de escribir

#### Scenario: Sin subserie
- **WHEN** IdSubSerie es null y las restantes referencias son validas
- **THEN** el lookup tiene exito con SubSerie null

### Requirement: RQ-03 Evidencia reproducible
La entrega MUST distinguir pruebas aprobadas, omitidas y pendientes con trazabilidad a SCRUM-427.

#### Scenario: Regresion SQL
- **WHEN** se ejecuta el repositorio con Dapper y MySQL aislado con el identificador esperado
- **THEN** la prueba falla con la proyeccion anterior y pasa con la corregida

#### Scenario: Validacion funcional autorizada
- **WHEN** existen ambiente y cuentas autorizados para creacion y edicion
- **THEN** se registran respuestas, persistencia, auditoria y XML aplicable con y sin subserie sin exponer secretos

#### Scenario: Ambiente no autorizado
- **WHEN** no existe autorizacion explicita para escrituras E2E
- **THEN** la validacion queda pendiente y no se presenta como PASS ni se cierra el cambio
