# jira-scrum-400 Specification

## Purpose
TBD - created by archiving change scrum-400-api-pintar-formulario-expedient. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-400.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-400

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: RQ-01 E2E real sobre infraestructura existente

La implementación MUST incorporar una prueba E2E viva en `Tools/e2e-agent` reutilizando sus
módulos de autenticación, configuración, HTTP y consulta MySQL, sin crear infraestructura paralela.

#### Scenario: Ejecución integrada exitosa
- **GIVEN** credenciales autorizadas, conexiones y fixtures reales disponibles
- **WHEN** se ejecuta el runner vivo de SCRUM-400 contra la API compilada localmente
- **THEN** autentica con JWT real, consume los endpoints implementados y genera evidencia sanitizada con estado `passed`

#### Scenario: Precondición real ausente
- **GIVEN** que falta una credencial, conexión o fixture obligatorio
- **WHEN** se ejecuta el runner vivo
- **THEN** la ejecución falla explícitamente y no se reporta como omitida ni aprobada

### Requirement: RQ-02 Cobertura E2E del modelo de creación

La prueba E2E MUST validar el contrato real de `GET /api/gestion-expedientes/create-model`, la
autorización y los catálogos por dominio efectivamente implementados en SCRUM-400.

#### Scenario: Usuario autorizado obtiene el modelo inicial
- **WHEN** un usuario real con permiso de registro consulta `create-model`
- **THEN** recibe HTTP 200, `AppResponses<T>` exitoso, `requestId` y únicamente los catálogos iniciales autorizados

#### Scenario: Usuario sin permiso no crea alcance
- **WHEN** un usuario real autenticado sin permiso de registro consulta `create-model`
- **THEN** recibe HTTP 403 o el error funcional autorizado por el contrato final, sin datos fuera de alcance

#### Scenario: El modelo evita colecciones masivas dependientes
- **WHEN** el usuario autorizado consulta `create-model`
- **THEN** la respuesta no contiene responsables masivos ni series/subseries masivas

#### Scenario: Catálogos respetan datos y filtros reales
- **WHEN** la prueba consulta fondos, unidades de conservación, organigramas, áreas y responsables disponibles en el alcance final
- **THEN** contrasta los resultados deterministas con la base real, valida activos, organigrama, alcance y límites defensivos aplicables

### Requirement: RQ-03 Evidencia E2E auditable y sanitizada

La ejecución MUST guardar un resumen JSON y un reporte HTML con escenario, HTTP, `requestId`,
duración y contrato sanitizado, sin secretos, cadenas de conexión ni datos personales innecesarios.

#### Scenario: Evidencia incompleta o prueba omitida
- **WHEN** la prueba termina sin ejecutar escenarios, queda `skip` o no genera evidencia `passed`
- **THEN** el runner retorna código distinto de cero y bloquea la publicación

### Requirement: RQ-04 Flujo técnico AS-BUILT en formato texto

La documentación final MUST contener un esquema técnico de texto plano que refleje exclusivamente
el código finalmente implementado y muestre el recorrido completo desde el cliente hasta la
respuesta.

#### Scenario: Trazabilidad completa del recorrido
- **WHEN** finaliza la implementación de SCRUM-400
- **THEN** el esquema muestra con cajas, flechas y decisiones `Cliente -> Controller -> Service -> Repository -> Respuesta`, incluyendo clases, métodos, parámetros, tipos, retornos y rutas fuente reales

#### Scenario: Seguridad y caminos alternativos
- **WHEN** una operación contiene autenticación, autorización, claims, validaciones, filtros o bifurcaciones
- **THEN** el esquema identifica cada decisión implementada y sus salidas exitosas o de error con HTTP y código funcional cuando exista

#### Scenario: Ausencia de una capa
- **WHEN** una operación implementada no utiliza alguna capa del recorrido de referencia
- **THEN** el esquema declara explícitamente que la capa no participa y no inventa clases ni comportamientos

#### Scenario: Actualización posterior al código final
- **WHEN** cambia una firma o decisión antes del cierre
- **THEN** el esquema AS-BUILT se actualiza dentro del mismo cambio y conserva correspondencia con la compilación y las pruebas finales

