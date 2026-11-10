# jira-scrum-499 Specification

## Purpose
TBD - created by archiving change scrum-499-corregir-continuidad-de-autorizacion-del. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Autoridad del responsable operativo
Preparación MUST usar al responsable actual, conservar al propietario histórico y MUST NOT sumar ambos como accesos equivalentes.

#### Scenario: Entrega válida entre actores distintos
- **WHEN** A figura como propietario del alta y B como responsable y destinatario Workflow válido, en áreas diferentes dentro de la misma empresa
- **THEN** B obtiene preparación con sus propios claims, sin cambiar propietario, responsable ni área

#### Scenario: Propietario histórico y tercero sin relación
- **WHEN** A o C solicitan preparación sin ser el responsable, incluso si comparten el área de B
- **THEN** devolver 403 seguro sin divulgar existencia o contexto de la respuesta

#### Scenario: Responsable ausente
- **WHEN** el responsable no es positivo
- **THEN** denegar sin fallback al propietario, reparación desde GET ni asignación al solicitante

### Requirement: RQ-02 Identidad y permiso efectivos
El servicio MUST revalidar ra.gestion.respuesta, identidad Gestión activa/habilitada, empresa y área con mecanismos existentes antes de componer datos.

#### Scenario: Condición de acceso incumplida
- **WHEN** falta permiso, identidad activa/habilitada o coincidencia de empresa o área, comprobados por separado
- **THEN** denegar antes de consultar correo, firmantes o catálogos y sin revelar el motivo privado en el envelope

### Requirement: RQ-03 Contexto y asignación Workflow
El servicio MUST acreditar relación Gestión/Workflow y estado activo unívocos de la tarea/ruta usando alias e identidades del servidor.

#### Scenario: Asignación efectiva al responsable
- **WHEN** la respuesta autorizada pertenece a la tarea/radicado/ruta y su estado activo corresponde al usuario Workflow relacionado con B
- **THEN** continuar la preparación sin aceptar IDs de actor o destino del cliente

#### Scenario: Asignación ausente o ajena
- **WHEN** falta alias Workflow, relación o estado activo, o el estado pertenece a otro usuario
- **THEN** devolver 403 sin autorizar por mera existencia de tarea

#### Scenario: Contexto cruzado o ambiguo
- **WHEN** después de acreditar responsable/área la tarea/ruta/radicado no corresponde o hay relaciones/estados ambiguos
- **THEN** devolver 409 controlado; un actor no autorizado conserva 403 para ese mismo contexto

### Requirement: RQ-04 Contrato y consulta sin efectos
El sistema MUST conservar GET, parámetros, AppResponses, HTTP 200/400/401/403/409/500, no-store, X-Request-Id, bloqueos funcionales y puedeConfirmar=false; MUST NOT escribir, formalizar, enviar ni autorizar mediante el GET de estructura.

#### Scenario: Caso previamente válido y consulta repetida
- **WHEN** propietario y responsable coinciden con asignación válida, o B repite preparación tras una entrega
- **THEN** obtener contexto correcto y referencia estable con snapshots persistidos idénticos y bloqueos funcionales conservados

### Requirement: RQ-05 Diagnóstico seguro y causa preservada
El cambio MUST aplicar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md reutilizando catálogo/fábrica existentes y conservando correlación observable en Production.

#### Scenario: Fallo de lectura conocido o desconocido
- **WHEN** falla identidad/contexto/asignación/composición, incluso con Success=false sin excepción
- **THEN** devolver 500 con Stage/Operation y detalle controlado, TechnicalCode cuando conocido y RequestId correlacionado; no devolver 403 ni éxito vacío

#### Scenario: Sanitización y diagnóstico interno
- **WHEN** la causa contiene SQL, secretos, rutas, stack o texto largo, o una condición de acceso falla
- **THEN** respuesta y logs no divulgan contenido sensible; la respuesta conserva Code/UserMessage estables y el log distingue una razón controlada con stage, operation, errorCode, metaStatus, durationMs, usuarioId y requestId

### Requirement: RQ-06 Regresiones de terminación intacta
El cambio MUST conservar preview, actor/destino, confirmación, locks, concurrencia, auditoría, atomicidad, idempotencia y estados de terminación gestionada y normal.

#### Scenario: Replay y conflictos
- **WHEN** se repite una intención con su clave, se reutiliza clave con payload distinto o se usa token desactualizado
- **THEN** conservar reconciliación, conflicto y ausencia de sucesor duplicado; no transferir responsabilidad desde Preparación

### Requirement: RQ-07 Puente E2E real aislado
El cambio MUST ejecutar E2E-01..05 del diseño mediante API completa Production, autenticación real A/B/C, MySQL y almacenamiento aislados, fixtures sintéticos y el POST real del producto.

El escenario MUST reutilizar el recorrido de terminación SCRUM-418/421, los lectores/aserciones de Preparación SCRUM-472, los helpers exportados auth/HTTP/MySQL/fixtures y el arranque Production existente, agregando únicamente la unión entre pasos y sus condiciones faltantes. MUST verificar primero el entorno aislado existente; Docker MUST NOT convertirse en prerrequisito de arneses que funcionan con conexiones MySQL configuradas.

#### Scenario: Reutilización antes de limpieza
- **WHEN** se enlazan la entrega gestionada y Preparación mediante los helpers existentes
- **THEN** consultar como B antes de cleanup del mismo fixture, sin importar archivos test live para obtener helpers ni modificar propietario/responsable después del POST

#### Scenario: Evidencia histórica con cobertura parcial
- **WHEN** el antecedente marca login destino not-executed o acredita solo Development
- **THEN** ejecutar y registrar por separado las sesiones A/B/C y Production requeridos para SCRUM-499, sin heredar PASS global como cumplimiento

#### Scenario: Entrega y preparación completas
- **WHEN** A obtiene política/preview y termina por Gestión mediante POST real, y B prepara con sesión propia
- **THEN** registrar HTTP, correlación, cierre/origen/sucesor, estado DA, auditoría, idempotencia y snapshots sin escrituras desde GET; rechazar A/C, preservar caso coincidente y comprobar permiso/empresa/contexto inválidos

#### Scenario: Infraestructura o ejecución pendiente
- **WHEN** una E2E obligatoria queda omitida, bloqueada o fallida
- **THEN** mantenerla pendiente con recurso faltante identificado; no aprobar/publicar/cerrar ni reemplazarla por mocks, dry-run o un GET sobre datos ya alineados

### Requirement: RQ-08 Arquitectura, legibilidad y compatibilidad
La implementación MUST seguir openspec/context/OPSXJ_BACKEND_RULES.md, DI modular y LEG-01..08; conservar interfaces consumidas o justificar por miembro cualquier excepción de nombre, con XML útil y evidencia semántica vigente.

#### Scenario: Composición y revisión
- **WHEN** se revisan los cambios Services/API
- **THEN** verificar resolución scoped, ausencia de SQL/control de objeto en controlador, consumidores compatibles y codeReadabilityReview por miembro/hash, sin registros individuales en Program.cs ni renombrado histórico general

### Requirement: RQ-09 Trazabilidad y validación documental local
El cambio MUST conservar SCRUM-499, sus antecedentes y aplicar DOC-01..08 en carpeta técnica propia con evidencia ERR-01..08, LEG y documentación vigente antes de publicar.

#### Scenario: Cierre con evidencia completa
- **WHEN** se prepara publicación
- **THEN** exigir diagramas, inventario, firmas, casos y revisión semántica con hashes/resultados reales, sin añadir CI ni atribuir fidelidad completa a un control estructural

### Requirement: RQ-10 Responsable y propietario inicial coherentes
El alta MUST utilizar el destinatario interno validado para ID_REMIT_DEST_INT y para id_usuario_gestion_propietario conforme a D-08. El actor del alta MUST conservarse en la auditoría Q07, sin sustituir al responsable. ID_REMIT_DEST_INT MUST mantener prioridad en autorización operativa.

#### Scenario: Actor del alta distinto del destinatario
- **WHEN** A registra una nueva solicitud de respuesta para B
- **THEN** Q06 persiste responsable B, propietario B y área del destinatario; Q07 conserva al autor A dentro de la transacción existente

#### Scenario: Registros anteriores y consulta
- **WHEN** un registro previo conserva un propietario distinto o se consulta Preparación
- **THEN** autorizar por responsable, identidad, permiso, empresa, área y asignación vigente sin reparar ni escribir propietario desde GET

#### Scenario: Propietario proyectado desde el responsable
- **WHEN** se consulta Contexto para una respuesta cuyo propietario físico es null, cero, A o B y el responsable es B
- **THEN** devolver IdResponsable=B e IdPropietario=B usando ID_REMIT_DEST_INT para ambos aliases, sin modificar la columna física

#### Scenario: Huella conserva propietario con contenido operativo
- **WHEN** se compone Preparación con responsable B y los otros datos/versiones constantes
- **THEN** conservar IdPropietario en el contexto serializado de referencia con valor B, independientemente del valor previo recibido; conservar la referencia v1 previa cuando los IDs ya coincidían y mantener sensibilidad a cambios operativos/documentales relevantes

