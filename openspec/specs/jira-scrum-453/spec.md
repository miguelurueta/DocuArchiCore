# jira-scrum-453 Specification

## Purpose
Administrar la política OCR del almacenamiento y recuperar operaciones durables mediante once rutas autenticadas, y consultar texto únicamente con permisos y versión física vigentes. Preservar los contratos anteriores, la causa segura de errores, la idempotencia y los checkpoints, con evidencia E2E por endpoint antes del cierre del núcleo.

## Requirements
### Requirement: RQ-01 Política efectiva con concurrencia y auditoría
El sistema MUST administrar base y override por gabinete con gd.manager.configuracion, perfil/límites válidos, expectedRevision y auditoría atómica.

#### Scenario: Dos escrituras con la misma revisión
- **WHEN** dos escrituras con la misma revisión
- **THEN** solo una modifica política/auditoría; la otra devuelve409.

#### Scenario: Pausa o desactivación
- **WHEN** pausa o desactivación
- **THEN** no borra texto, no reescribe snapshots ni revoca permisos de lectura.

### Requirement: RQ-02 Operaciones asíncronas e idempotentes
El sistema MUST aceptar retry/backfill/resume durables con202/Location, sin jobs dentro de HTTP, usando dispatcher/checkpoint existentes.

#### Scenario: Replay equivalente después de avanzar revisión
- **WHEN** replay equivalente después de avanzar revisión
- **THEN** devuelve la misma operación; payload distinto con misma clave da409.

#### Scenario: Retry no recuperable o versión obsoleta
- **WHEN** retry no recuperable o versión obsoleta
- **THEN** se rechaza sin duplicar jobs ni alterar trabajo ajeno.

### Requirement: RQ-03 Ámbito y autorización vigente
El sistema MUST resolver base en servidor, usar IdUsuarioDa para lectura y comprobar permisos persistidos y documento antes de revelar contenido o metadatos.

#### Scenario: Mismo documentId en dos bases/gabinetes o permiso revocado
- **WHEN** mismo documentid en dos bases/gabinetes o permiso revocado
- **THEN** la petición no devuelve contenido, conteos ni versión de un recurso invisible.

#### Scenario: Grupo y usuario tienen decisiones distintas o filas ambiguas
- **WHEN** grupo y usuario tienen decisiones distintas o filas ambiguas
- **THEN** se conserva precedencia vigente y se deniega ambigüedad; no se fabrica una concesión.

### Requirement: RQ-04 Búsqueda literal acotada antes de paginar
El sistema MUST aplicar autorización y versión antes de ordenar, contar y paginar; búsqueda de gabinete con límites D-05 y SQL parametrizado MySQL5.1.

#### Scenario: Coincidencias autorizadas y denegadas mezcladas
- **WHEN** coincidencias autorizadas y denegadas mezcladas
- **THEN** items y total corresponden exclusivamente a las autorizadas vigentes antes de página.

#### Scenario: Comodines, inyección o presupuesto excedido
- **WHEN** comodines, inyección o presupuesto excedido
- **THEN** semántica literal sin SQL del cliente; exceso devuelve400 sin total parcial ni texto.

### Requirement: RQ-05 Versiones, disponibilidad y lectura pura
El sistema MUST consultar conjunto/manifiesto/enlaces vigentes aunque OCR esté apagado, sin iniciar extracción ni escribir estados desde GET.

#### Scenario: El original cambia después de extraerse
- **WHEN** el original cambia después de extraerse
- **THEN** no retorna fragmentos anteriores como vigentes; disponibilidad obsolete.

#### Scenario: Documento visible sin extracción, parcial o no soportado
- **WHEN** documento visible sin extracción, parcial o no soportado
- **THEN** comunica estado real distinto de cero coincidencias procesadas.

### Requirement: RQ-06 Referencias públicas y límites de exposición
El sistema MUST retornar identidad pública, gabinete, versión, referencia de fragmento y extracto limitado sin path, SQL o URL interna.

#### Scenario: Leer resultados OCR y Office
- **WHEN** leer resultados ocr y office
- **THEN** archivo lógico/página conocida y fragmento se relacionan con extracción exacta; snippet<=320.

#### Scenario: Abrir el original
- **WHEN** abrir el original
- **THEN** se reutiliza visualización autorizada; el índice no concede permiso de descarga.

### Requirement: RQ-07 Diagnóstico seguro observable en Production
El sistema MUST aplicar ERR-01..08 con AppResponses/Code/UserMessage/requestId, diagnóstico seguro, causa preservada y logs correlacionados.

#### Scenario: Causa conocida/desconocida o fallo sin excepción y rollback secundario
- **WHEN** causa conocida/desconocida o fallo sin excepción y rollback secundario
- **THEN** HTTP serializado conserva causa conocida sanitizada o desconocida honesta; fallo secundario no reemplaza principal.

#### Scenario: Mensaje con secretos/rutas o truncado
- **WHEN** mensaje con secretos/rutas o truncado
- **THEN** se sanitiza antes de truncar; respuesta y logs no exponen datos sensibles.

### Requirement: RQ-08 Compatibilidad y estructura de capas
El sistema MUST respetar D-01 y OPSXJ_BACKEND_RULES, registrar DI modular y mantener contratos existentes de almacenamiento/jobs y consumidores.

#### Scenario: Se agregan las rutas SCRUM-453
- **WHEN** se agregan las rutas scrum-453
- **THEN** no se cambian rutas/message/Code/HTTP anteriores ni se incorpora frontend.

#### Scenario: Resolver servicios desde el contenedor real
- **WHEN** resolver servicios desde el contenedor real
- **THEN** se crean scopes válidos sin capturar dependencias scoped en singleton.

### Requirement: RQ-09 Salida real del núcleo
El sistema MUST demostrar almacenamiento → worker OCR/Office → consulta HTTP autorizada en Production antes de integrar Solicitud.

El cierre MUST cubrir los 11 endpoints nuevos con E2E-01..11 de la matriz Pruebas/Matriz-E2E.md, agrupados en política/pausa, operaciones durables y extracción/consulta. Cada caso tendrá aserciones, resultado y evidencia propios sobre API/DB/almacenamiento/proveedores reales; compartir preparación no sustituye la comprobación por endpoint.

#### Scenario: PDF escaneado, PDF textual y DOCX se almacenan en base aislada
- **WHEN** pdf escaneado, pdf textual y docx se almacenan en base aislada
- **THEN** consulta devuelve texto/referencias reales; conserva originales y no duplica jobs.

#### Scenario: Revocación, cambio de versión, worker detenido y OCR apagado
- **WHEN** revocación, cambio de versión, worker detenido y ocr apagado
- **THEN** se observan denegaciones/estados reales sin procesar desde GET; base temporal se elimina.

#### Scenario: Cobertura incompleta de un endpoint o flujo
- **WHEN** cualquiera de E2E-01..11 está pendiente, fallido, omitido o sin evidencia verificable, o uno de los tres flujos no termina
- **THEN** no se declara cobertura E2E completa ni se cierra SCRUM-453 aunque otras pruebas o el baseline SCRUM-452 pasen.

### Requirement: RQ-10 Revisión, documentación y entrega
La entrega MUST aplicar LEG-01..08 y DOC-01..08 locales y registrar evidencia ERR por requisito/hash/commit, comandos y resultados realmente ejecutados.

#### Scenario: Faltan revisión semántica, diagramas, inventario o evidencia vigente
- **WHEN** faltan revisión semántica, diagramas, inventario o evidencia vigente
- **THEN** publicación permanece pendiente; compilación/prompt-review no certifican comportamiento.

#### Scenario: Llega merge final autorizado
- **WHEN** llega merge final autorizado
- **THEN** usar ventana pública solo entonces, restaurar privacidad, validar entrega local y no activar OCR productivo automáticamente.

