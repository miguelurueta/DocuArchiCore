# jira-scrum-506 Specification

## Purpose
TBD - created by archiving change scrum-506-rbac-be-04-asignar-y-revocar-permisos-de. Update Purpose after archive.
## Requirements
### Requirement: R10 asignar y reactivar permisos de perfiles
El sistema MUST exponer POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/asignar con ADM_RBAC_ASIGNAR, autorización viva y estadoEsperado.

#### Scenario: Relación ausente o inactiva
- **WHEN** actor/ámbito están acreditados y la expectativa coincide sobre un destino activo y delegable
- **THEN** crea/reactiva solo adm_perfil_permiso con actor y UTC del servidor y confirma cambio/evento juntos

#### Scenario: Relación ya activa
- **WHEN** la expectativa es activo y la concesión ya está activa
- **THEN** devuelve 200 sin renovar asignado_en/por y conserva un evento durable sin cambios

### Requirement: R11 revocar permisos de perfiles
El sistema MUST exponer POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/revocar con ADM_RBAC_REVOCAR, sin intercambiar capacidades con R10.

#### Scenario: Revocación activa
- **WHEN** la relación está activa y coincide con la expectativa
- **THEN** actualiza solo activo=0 y conserva asignado_en/por, relación e historia; no cambia perfiles/permisos globales

#### Scenario: Revocación sin cambios
- **WHEN** la relación está inactiva o ausente y la expectativa coincide
- **THEN** devuelve 200 sin insertar una relación ausente, con un resultado durable sin cambios

### Requirement: Intención cerrada y actor acreditado
El cuerpo MUST admitir solo motivo y estadoEsperado. La key MUST ser UUID D no cero. Los códigos MUST ser canónicos y el motivo Trim de 1..250 representable en latin1. Actor/ámbito MUST provenir del principal y configuración.

#### Scenario: Datos inyectados o inválidos
- **WHEN** se envía actor/alias por body/query/cabeceras personalizadas o key, motivo, código o estado inválidos
- **THEN** devuelve 400 antes de mutar y no publica los datos inyectados

### Requirement: Autoridad viva y delegación
El sistema MUST reautorizar dentro de la transacción antes de recursos o replay y bloquear ADM_RBAC_*, ADMIN_SEGURIDAD_RBAC, perfiles propios y permisos no administrativos.

#### Scenario: Token anterior a revocación de autoridad
- **WHEN** el JWT conserva un claim administrativo pero la concesión vigente fue revocada
- **THEN** devuelve 403 sin DML; fuente indisponible devuelve 503, sin interpretarla como una lista vacía

### Requirement: Registro e idempotencia compartidos
Las operaciones MUST consumir IRbacRegistroComandoRepository, su cerrojo y adm_rbac_gestion_evento con familia perfil_permiso; la vista conserva los eventos históricos de adm_rbac_evento.

#### Scenario: Replay autorizado
- **WHEN** mismo actor/key/intención normalizada se repite tras reautorizar
- **THEN** devuelve el resultado original sin escribir otra vez y con correlación del intento HTTP actual

#### Scenario: Expectativa o key divergente
- **WHEN** estadoEsperado no coincide o la key pertenece a otra intención/actor
- **THEN** devuelve 409 sin nuevo cambio ni revelar contenido previo; no promete detección ABA

#### Scenario: Auditoría fallida
- **WHEN** falla la inserción del evento después del DML de relación
- **THEN** revierte la relación y conserva causa primaria y fallos secundarios diferenciados

### Requirement: Resultado e aislamiento compatibles
El éxito MUST conservar AppResponses y siete campos: PerfilCodigo, PermisoCodigo, EstadoAnterior, EstadoActual, CambioAplicado, UsuariosAfectados y RequiereNuevoLogin, con la serialización existente.

#### Scenario: Usuarios y vías alternativas
- **WHEN** el perfil tiene membresías activas y un permiso también proviene de otro perfil
- **THEN** informa conteo completo sin afirmar invalidación de JWT ni retirar la vía alternativa

#### Scenario: Dos bases con códigos iguales
- **WHEN** los ámbitos del servidor resuelven códigos iguales con IDs diferentes
- **THEN** cada comando/evento/key opera solo en su base, sin aceptar alias del cliente

### Requirement: Diagnóstico Production verificable
Las APIs MUST aplicar ERR-01..08 reutilizando la fábrica existente, con causa preservada, sanitización antes de truncado y correlación HTTP/logs.

#### Scenario: Fallo conocido o desconocido
- **WHEN** el repositorio falla con excepción, resultado fallido o fallo secundario
- **THEN** la respuesta serializada publica código/mensaje/contexto seguros sin SQL, secretos, stack ni motivo privado

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-506.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-506

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legibilidad de metodos afectados
Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.

#### Scenario: Validacion previa a publicacion
- **WHEN** se revisa la implementacion para publicar
- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto

### Requirement: Validacion documental local al cierre
El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.

#### Scenario: Documentacion incompleta antes de publicar
- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente
- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural

