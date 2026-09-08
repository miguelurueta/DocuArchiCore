# jira-scrum-373 Specification

## Purpose
TBD - created by archiving change scrum-373-e2e-configurable. Update Purpose after archive.
## Requirements
### Requirement: Inventario E2E local y derivado

El agente MUST exponer un comando de inventario que funcione sin configuración local, credenciales, red, API ni base de datos. MUST derivar sus hallazgos de artefactos versionados, clasificar la capacidad encontrada, indicar la ruta fuente, producir JSON estable y emitir una recomendación sin afirmar que ejecutó una prueba.

#### Scenario: Ámbito con runner vivo existente

- **WHEN** se consulta un ámbito que aparece en un archivo `*.live.e2e.test.js`
- **THEN** el inventario informa un hallazgo `live_e2e`, su ruta y el comando focal reutilizable.

#### Scenario: Ámbito sin coincidencias específicas

- **WHEN** no hay runner ni documentación específica para el ámbito
- **THEN** el inventario informa cobertura vacía y recomienda un flujo genérico o declarar un escenario, sin conexión de red.

### Requirement: Escenario declarativo seguro

El agente MUST validar escenarios versionados sin secretos y MUST reutilizar el cliente HTTP, login, validación de contrato, enmascaramiento y reporte existentes para su ejecución. Las mutaciones MUST estar bloqueadas por defecto y `DELETE` MUST requerir aprobación explícita en escenario, configuración y línea de comandos.

#### Scenario: Lectura permitida y operación denegada

- **WHEN** un escenario declara claims requeridos y prohibidos, una lectura permitida y una operación negativa segura
- **THEN** el runner verifica las precondiciones del JWT antes de ejecutar pasos y registra únicamente evidencia sanitizada de claims, estado HTTP, duración y aserciones.

### Requirement: Carga por identidad real

Cuando `authPerUser` está habilitado, el agente MUST requerir perfiles locales suficientes para los usuarios virtuales y MUST obtener un token aislado por usuario virtual. El agente MUST NOT reutilizar el token de un usuario virtual en otro.

#### Scenario: Perfiles insuficientes

- **WHEN** se solicitan más usuarios virtuales que perfiles de autenticación locales
- **THEN** la carga falla antes de enviar solicitudes de negocio y explica la precondición.

### Requirement: Orquestador orienta sin ejecutar

Las tareas creadas por `opsxj:orchestrate:new` para cambios grandes o end-to-end MUST pedir inventario E2E y evidencia de la decisión de prueba. El orquestador MUST NOT ejecutar comandos Node, leer configuración local, iniciar sesión ni llamar API para satisfacer ese requisito.

#### Scenario: Generación de ticket

- **WHEN** se genera un cambio con `opsxj:orchestrate:new`
- **THEN** las tareas mencionan `Tools/e2e-agent`, el comando de inventario y la trazabilidad requerida, sin invocar el agente E2E.

### Requirement: Trazabilidad y reglas de arquitectura

El cambio MUST conservar la trazabilidad a SCRUM-373 y seguir `openspec/context/OPSXJ_BACKEND_RULES.md` en lo aplicable. Las reglas de API, DTO, model, repository y DI se documentan como no aplicables, porque este cambio no altera esas capas.

#### Scenario: Revisión de cambio de tooling

- **WHEN** se revisan los artefactos y el diff de SCRUM-373
- **THEN** se evidencia que las reglas backend no aplicables no produjeron cambios en API, DTOs, models, services, repositories ni DI

