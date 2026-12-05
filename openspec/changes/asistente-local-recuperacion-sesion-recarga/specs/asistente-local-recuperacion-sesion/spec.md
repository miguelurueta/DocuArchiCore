## Purpose

Permitir recargar el asistente local recuperando una sesión vigente con las mismas garantías de origen y sin reutilizar secretos de arranque ni interferir con otras instancias.

## ADDED Requirements

### Requirement: RQ-01 Recuperar sesión vigente
POST /local/session SHALL admitir {reanudar:true} con cookie vigente de su instancia y Origin/Host exactos. MUST devolver el mismo CSRF y no crear una sesión distinta. Bootstrap mediante secretoInicio MUST mantener uso único y TTL de 120 segundos.

#### Scenario: Recarga sin fragmento
- **WHEN** una página autenticada se recarga sin fragmento de arranque
- **THEN** recupera la sesión y permite validar/descargar la plantilla

#### Scenario: Bootstrap repetido
- **WHEN** se reutiliza el secreto inicial ya consumido
- **THEN** se rechaza con 401 aunque exista una cookie

### Requirement: RQ-02 Aislar instancias y proteger recuperación
Cada puerto SHALL tener cookie propia. Recuperación MUST rechazar cookie ausente/desconocida/vencida, Origin incorrecto o ausente, mezcla de cuerpos y tipos inválidos. Operaciones de negocio MUST seguir exigiendo CSRF válido.

#### Scenario: Dos puertos en un navegador
- **WHEN** se abren dos instancias y se recarga la primera
- **THEN** ambas conservan sus sesiones sin sobrescribirse

#### Scenario: Recuperación no autorizada
- **WHEN** falta cookie válida o se usa Origin de otra instancia
- **THEN** no se revela CSRF ni se crea una sesión

#### Scenario: Sesión vencida
- **WHEN** se intenta recuperar una sesión vencida
- **THEN** se exige un inicio nuevo y no se renueva la sesión vencida

### Requirement: RQ-03 Esperar inicialización y preservar diagnóstico
La UI SHALL esperar la inicialización antes de validar/descargar, sin guardar CSRF o secretos en localStorage/sessionStorage. HTTP/logs MUST conservar códigos/estados y diagnóstico seguro correlacionado en Production, sin cookies ni secretos en logs o mensajes.

#### Scenario: Validar al iniciar
- **WHEN** el operador valida mientras se está recuperando la sesión
- **THEN** espera su resultado y opera únicamente si se recuperó correctamente

#### Scenario: Reinicio sin sesión
- **WHEN** la cookie no corresponde a estado vigente del servidor
- **THEN** la UI explica cómo iniciar nuevamente, sin simular sesión lista
