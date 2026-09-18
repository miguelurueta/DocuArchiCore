# jira-scrum-401 Specification

## Purpose
TBD - created by archiving change scrum-401-crear-expediente. Update Purpose after archive.
## Requirements
### Requirement: Crear un expediente bajo seguridad y alcance calculado por backend
El sistema MUST exponer `POST /api/gestion-expedientes` bajo `[Authorize]`, resolver `usuarioid` y `defaulalias` exclusivamente desde claims y exigir el permiso moderno equivalente a `GA_REGISTRA_EXPEDIENTES`. El cliente MUST NOT enviar alias de base de datos, alcance global, consecutivo ni código único.

#### Scenario: Usuario autorizado crea un expediente
- **WHEN** un usuario autenticado y autorizado envía un contrato válido
- **THEN** el sistema crea el expediente y responde `201 Created` con `AppResponses<CrearExpedienteResponseDto>`

#### Scenario: Usuario sin permiso
- **WHEN** el usuario autenticado no posee el permiso requerido
- **THEN** responde `403 Forbidden` y no realiza escrituras

#### Scenario: Contexto autenticado incompleto
- **WHEN** falta o es inválido `usuarioid` o `defaulalias`
- **THEN** responde un error controlado y no usa valores aportados por el cliente como sustituto

### Requirement: Validar el contrato y las reglas archivísticas antes de escribir
El caso de uso MUST validar nombre, tipo de expediente, tipo de unidad documental, folios, unidad de conservación, instrumento activo y visible en el alcance efectivo, fondo, organigrama/área, responsable, serie/subserie, ciclo y fechas extremas conforme a la evidencia legacy verificada. Las referencias MUST resolverse desde repositorios parametrizados.

#### Scenario: Contrato inválido
- **WHEN** faltan datos obligatorios, las fechas son incoherentes o los valores numéricos incumplen su regla
- **THEN** responde `400 Bad Request` con códigos funcionales estables y no crea el expediente

#### Scenario: Referencia inexistente o inactiva
- **WHEN** una referencia de catálogo requerida no existe o no está activa
- **THEN** responde `404 Not Found` o `422 Unprocessable Entity`, según el catálogo exista pero sea incompatible, y no escribe

#### Scenario: Alcance no autorizado
- **WHEN** el instrumento o área solicitado queda fuera del alcance calculado para el usuario
- **THEN** responde `403 Forbidden` y no crea el expediente

#### Scenario: Serie, subserie o ciclo incompatible
- **WHEN** la combinación no pertenece al instrumento/tipo aplicable
- **THEN** responde `422 Unprocessable Entity` y no crea el expediente

### Requirement: Calcular retención TRD y TVD con la regla existente
El caso de uso MUST reutilizar `InstrumentoArchivisticoRetencionRules` o una dependencia de dominio equivalente sin duplicar algoritmos. Para TRD, gestión se calcula desde la fecha base y central desde gestión; para TVD, central se calcula desde la fecha base. La subserie, cuando existe, prevalece sobre la serie.

#### Scenario: Retención TRD válida
- **WHEN** el instrumento es TRD y tiene tiempo de gestión válido
- **THEN** calcula fechas de gestión y central conforme a la configuración efectiva

#### Scenario: Retención TVD válida
- **WHEN** el instrumento es TVD y tiene tiempo central válido
- **THEN** calcula la fecha central y no inventa fecha de gestión

#### Scenario: Retención obligatoria no configurada
- **WHEN** falta el tiempo obligatorio según TRD/TVD
- **THEN** rechaza la creación con error funcional; no persiste una creación degradada

### Requirement: Generar identidad y persistir atómicamente
El backend MUST generar consecutivo y código único sin aceptar esos valores del request. Las lecturas de asignación y las escrituras de expediente y log MUST compartir una conexión y transacción. El repositorio MUST usar `DapperCrudEngine`, `QueryOptions` y parámetros; no se permite SQL concatenado o interpolado con entrada del usuario.

#### Scenario: Creación exitosa
- **WHEN** todas las validaciones pasan y las escrituras terminan
- **THEN** confirma expediente, consecutivo/código generado y log funcional en una sola transacción de base de datos

#### Scenario: Falla una escritura de base de datos
- **WHEN** falla la reserva, el expediente o el log
- **THEN** revierte la transacción y no deja creación parcial

#### Scenario: Concurrencia
- **WHEN** dos solicitudes válidas crean expedientes concurrentemente
- **THEN** evita códigos/consecutivos duplicados o reporta conflicto controlado sin corrupción

### Requirement: Inicializar el índice XML sin afirmar atomicidad distribuida
La implementación MUST verificar el contrato físico legacy antes de crear el índice XML. Si se escribe un archivo dentro del flujo, MUST existir compensación explícita cuando la transacción DB no se confirma, y una falla de XML MUST provocar rollback DB. La documentación MUST distinguir transacción DB de compensación del sistema de archivos.

#### Scenario: Falla la inicialización XML
- **WHEN** el inicializador XML falla antes del commit
- **THEN** revierte la transacción DB, ejecuta compensación física y retorna error sanitizado

#### Scenario: Falla el commit después de crear XML
- **WHEN** el archivo fue creado pero la transacción DB no confirma
- **THEN** elimina el artefacto creado o registra explícitamente una reconciliación verificable

### Requirement: Respuesta y errores normalizados
El endpoint MUST retornar `AppResponses<T>` con `requestId`, `Code`, `UserMessage` y `meta.Status`; MUST documentar y probar `201`, `400`, `401`, `403`, `404`, `409`, `422` y `500` según los caminos realmente implementados. No MUST exponer SQL, stack trace, rutas físicas, credenciales, tokens, cadenas de conexión ni `Exception.Message` crudo.

#### Scenario: Error técnico
- **WHEN** ocurre una excepción no funcional
- **THEN** responde `500 Internal Server Error` con mensaje sanitizado y conserva el detalle sólo en logging seguro

### Requirement: Pruebas y documentación AS-BUILT
La entrega MUST incluir pruebas unitarias, focales de integración/contrato y una E2E real reutilizando `Tools/e2e-agent`. La E2E MUST autenticarse contra la API y base de pruebas, crear un expediente con datos reales identificados dinámicamente, imprimir request/response sanitizados y verificar persistencia/log/resultado. La documentación MUST reflejar exclusivamente las firmas y decisiones finales del código.

#### Scenario: E2E real exitosa
- **WHEN** existen credenciales y semilla compatibles en el ambiente de pruebas
- **THEN** la prueba muestra el contrato real, obtiene `201`, verifica el identificador/código generado y limpia o identifica de forma inequívoca su dato de prueba

#### Scenario: Ambiente E2E no disponible
- **WHEN** faltan credenciales, API o datos compatibles
- **THEN** la prueba falla o se reporta bloqueada; no se declara aprobada ni se sustituye por mocks

### Requirement: Trazabilidad y reglas backend
Los artefactos MUST mantener trazabilidad con Jira SCRUM-401 y cumplir `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

#### Scenario: Revisión arquitectónica
- **WHEN** se prepara la publicación
- **THEN** inventario, diagramas, contratos, código y pruebas son consistentes y la evidencia queda ligada al commit revisado

