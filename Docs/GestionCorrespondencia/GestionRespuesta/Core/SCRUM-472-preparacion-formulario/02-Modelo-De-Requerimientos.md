# Modelo de requerimientos

La especificación autoritativa y sus escenarios están en `openspec/changes/archive/2026-10-25-scrum-472-formalizar-respuesta-inicio-formulario/specs/jira-scrum-472/spec.md`.

| Requisitos | Implementación / verificación |
|---|---|
| RQ-01 | DTO explícito, ruta aditiva, OpenAPI y HTTP serializado; fuente semántica 01 del repo. |
| RQ-02 | Permiso real ra.gestion.respuesta; alias/usuario/empresa de claims, identidad activa y ámbito de área/propiedad antes de correo/firmas. |
| RQ-03 | Repositorio de lectura sin fallback de escritura; prueba de invocaciones y checksum de asociación antes/después en Development. |
| RQ-04 | Sobrecargas diagnósticas y resultados fallidos sin excepción; operación preservada hasta HTTP. |
| RQ-05 | Principal de solo lectura, ausente/inválido/configuración insuficiente diferenciados; relectura después de corrección externa. |
| RQ-06 | Solicitudes separadas de operación; pendiente, anulada, desfavorable y evidencia de versión no verificada visibles. No se acredita aprobación positiva/versionada por el esquema actual. |
| RQ-07 | Principal activo y firmas autorizadas actuales; candidato previo solo vigente; no primer elemento ni certificado default. |
| RQ-08 | Catálogo activo con vacío y fallo diferenciados; no IDs fabricados. |
| RQ-09 | Matriz 0/1/NULL/desconocido y separación canal/firma/certificado probadas. |
| RQ-10 | SHA256 de fuentes persistidas y contenido; confirmación deshabilitada y futura revalidación requerida. |
| RQ-11 | Factory controlada, correlación, causa disponible, sanitización por proyección permitida y pruebas HTTP en Production. |
| RQ-12 | DI modular, regresión, lectura real, documentos y revisión con evidencia por ERR. La lectura real usa identidad controlada y no equivale a login/JWT E2E. |

No se crearon tablas ni migraciones. Las proyecciones internas nuevas se apoyan en el esquema obtenido mediante SELECT a INFORMATION_SCHEMA en Development; esa evidencia no certifica Production.

## Casos de uso implementados y alternativas

Alcance: un único endpoint de consulta, `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf={idTareaWf}`. Los casos siguientes descomponen sus resultados observables; no representan ocho endpoints ni pantallas adicionales. Actor primario: gestor autenticado con permiso `ra.gestion.respuesta`; actores de soporte: host de autenticación y base de datos por alias. Fuentes exactas por repositorio y firmas de cada participante: [inventario técnico](07-Inventario-Tecnico.md). Secuencia: [diagrama](Diagramas/02-Secuencia.md).

### UC-01 Consultar preparación inicial

Precondiciones: sesión válida; IDs positivos; claims de usuario, empresa y alias resolubles; permiso; identidad activa con gestión habilitada. La respuesta pertenece al área y al responsable operativo del actor; se exige una identidad Workflow y un estado activo únicos para su tarea y ruta. Su tarea coincide, su ruta es positiva y su radicado no está vacío.

Flujo principal: `PreparacionRespuestaController.Get` construye `ActorPreparacion` desde claims y llama `PreparacionRespuestaService.Preparar`. Este consulta `PreparacionRespuestaRepository.Identidad` y `Contexto`, valida pertenencia y llama a su método privado `ComponerPreparacionAsync`. El agregado lee `Politica`, resuelve `PoliticaPreparacionRespuesta.Resolver`, lee solicitudes, correo cuando proceda, firmantes, último firmante, tipos y documentos. Devuelve el snapshot y su referencia; el controlador selecciona HTTP con `PreparacionRespuestaErrorResponseFactory.HttpStatus`.

Resultado: HTTP 200, `success:true`, datos y bloqueos, `meta.Status:"blocked"`, `puedeConfirmar:false`. Siempre hay al menos un bloqueo de aprobación en la implementación actual. Alternativas y errores: UC-02 a UC-08. Efectos persistentes: ninguno en este flujo.

### UC-02 Rechazar entrada inválida o sesión ausente

Precondición: intento de consulta. El host exige autenticación; con JWT ausente/inválido termina con 401 antes de ejecutar el controlador y no se garantiza el envelope de preparación.

Con sesión válida, un error de conversión de query se intercepta en `PreparacionModelStateAttribute.OnActionExecuting` y produce 400 con `PREPARACION_REQUEST_INVALID`, correlación y no-store. Si el binding es válido pero IDs/usuario/empresa no son positivos o alias está vacío, `Preparar` produce el mismo error funcional sin leer identidad. Una query omitida se enlaza como 0. Una ruta no compatible con `:long` puede producir 404 del host antes del filtro; no se documenta como un 400 garantizado de esta API.

Resultado: no se divulga preparación ni se ejecutan escrituras. La correlación focal aplica a respuestas del filtro/controlador; 401/404 siguen la infraestructura del host. Servicio participante para IDs/claims inválidos: `Preparar` y `PreparacionRespuestaErrorResponseFactory.Failure`; para binding inválido no se llama al servicio.

### UC-03 Denegar acceso al contexto

Precondiciones: entrada enlazada y actor resuelto. `Preparar` rechaza ausencia de permiso antes de leer. `Identidad` debe existir y corresponder a la empresa. `Contexto` debe existir y coincidir con el área; `IdResponsable`, proyectado desde `ID_REMIT_DEST_INT`, debe ser el usuario actual. `IdPropietario` conserva su campo con el mismo valor operativo y no concede autorización alternativa. `ValidarAsignacionWorkflowAsync` exige identidad Workflow única y estado activo único asignado al actor en su tarea y ruta.

Alternativa adicional: `Politica` detecta una plantilla de otra empresa y lanza `UnauthorizedAccessException`, que `Preparar` transforma a denegación. Los fallos técnicos envueltos por las lecturas no se confunden automáticamente con esta condición; siguen UC-07.

Resultado/error: 403 `PREPARACION_FORBIDDEN`, sin datos ni distinción pública entre respuesta inexistente y no accesible. No se leen correo/listas al rechazar identidad/contexto. Participan `Get`, `Preparar`, `Identidad`, `Contexto`, eventualmente `Politica`, `Failure` y `HttpStatus`.

### UC-04 Detectar conflicto del contexto autorizado

Precondición: identidad y pertenencia validadas. `Preparar` comprueba tarea solicitada igual a `Contexto.IdTarea`, ruta positiva y radicado no vacío. Cualquier inconsistencia produce 409 `PREPARACION_CONTEXT_CONFLICT`; no se intenta reparar Workflow ni llamar al servicio legacy con fallback escritor.

Resultado: `data:null`, error funcional correlacionado. Flujo principal y alternativo usan `Contexto`, `Preparar`, `Failure` y `HttpStatus`; si las condiciones son válidas continúan a `ComponerPreparacionAsync` de UC-01.

### UC-05 Obtener preparación con bloqueos funcionales

Precondición: acceso autorizado y lecturas técnicamente correctas. Los bloqueos pertenecen al HTTP 200 y no se presentan como excepciones técnicas.

| Condición / alternativa | Participantes y resultado implementado |
|---|---|
| Fuente ausente o canal fuera de 0/1 | `Politica` y `Resolver`; opciones deshabilitadas y `PREPARACION_CANAL_DESCONOCIDO`. |
| Canal 1 sin ejecutor integrado | `Resolver`; obligación electrónica conservada, `PREPARACION_CANAL_NO_INTEGRADO`, canal operativo falso. |
| Firma o modalidad desconocida | `Resolver`; bloqueos de configuración; no se inventa permiso de firma opcional. Matriz exacta en documento frontend. |
| Solicitud 0 sin fecha | `Solicitudes`, `EstadoSolicitud`, `ComponerPreparacionAsync`; aprobación `PENDIENTE` y bloqueo `PREPARACION_APROBACION_PENDIENTE`. |
| Cualquier otra lista de solicitudes, incluso vacía o anulada con fecha | `EstadoSolicitud` y `ComponerPreparacionAsync`; `EVIDENCIA_NO_VERIFICADA`, `requerida:null`, versiones no verificadas, bloqueo `PREPARACION_APROBACION_NO_VERIFICADA`. No hay aprobación positiva acreditada. |
| Plantilla/destinatario insuficiente o configuración de correo faltante | No se consulta correo con IDs insuficientes; en otro caso se usa la sobrecarga diagnóstica `SolicitaCorreoElectronicoRemitenteAsync`; estado `CONFIGURACION_INSUFICIENTE`. |
| Correo vacío o no aceptado por comprobación MailAddress | `EsCorreo` y `ComponerPreparacionAsync`; `AUSENTE` o `INVALIDO`. Todo estado distinto de `VALIDO` agrega `PREPARACION_CORREO_PRINCIPAL_NO_DISPONIBLE`, también para canal físico. |
| Firmantes actuales y selección previa | Sobrecarga diagnóstica `SolicitaListaFirmasAutorizadasDocumentoAsync`, identidad y `UltimoFirmante`; agrega gestor, filtra IDs/nombres, deduplica, ordena. Solo conserva selección previa aún autorizada; no elige por primer candidato ni por certificado. Cero candidatos bloquea. |
| Catálogo vacío tras lectura correcta | Sobrecarga diagnóstica `SolicitaListaTiposRespuestaAsync`; `PREPARACION_TIPOS_VACIOS`. Un fallo de lectura sigue UC-07, no esta alternativa. |
| Cero o más de un borrador | `Documentos`; `PREPARACION_DOCUMENTO_NO_UNIVOCO`. Se consultan hasta dos, sin devolver HTML. |

Resultado: snapshot de UC-01 con uno o más bloqueos. No hay operación de persistir elecciones, confirmar, firmar o enviar. Las matrices de valores y estados exactos están en [documento frontend](06-Documento-Tecnico-Frontend.md), contrastadas con `Resolver`, `EstadoSolicitud` y `ComponerPreparacionAsync`.

### UC-06 Releer después de una corrección externa

Precondición: contexto autorizado; una corrección de principal o borrador fue realizada por otro mecanismo autorizado. Este GET no realiza la corrección ni acredita una pantalla concreta para ello.

Flujo: repetir UC-01. `ComponerPreparacionAsync` relee las fuentes y calcula `v1:` más SHA-256 de contexto, fuente de política, solicitudes, correo, firmantes, selección, catálogo y referencias de documentos ordenadas por ID, con hash del HTML, fecha y metadatos de versión. Participa `Hash`; no hay cache de preparación en ese servicio.

Resultado: snapshot nuevo; la referencia cambia si cambia un dato incluido en la huella serializada. No es rowversion, autorización, idempotencia ni garantía de snapshot transaccional. Mismos datos pueden conservar referencia. Errores/alternativas: UC-02 a UC-05 y UC-07/08; confirmar continúa deshabilitado.

### UC-07 Propagar fallo técnico sin aparentar ausencia

Precondición: una dependencia falla o devuelve resultado fallido/datos nulos. `PreparacionRespuestaRepository.Read<T>` conserva operación y causa mediante `LecturaPreparacionException`; tampoco acepta 501 solicitudes como lista completa. En correo/firmas/tipos, la sobrecarga diagnóstica captura causa y `ComponerPreparacionAsync` exige `DatabaseOperationDiagnostics.ThrowIfFailed` dentro de `LeerOperacionConocidaAsync<T>` antes de aceptar el resultado.

`Preparar` captura la excepción y `Failure` reutiliza `WorkflowTerminationDiagnostics.FromException`. Solo causas reconocidas generan `TechnicalCode`; los mensajes públicos son controlados. No se copia texto SQL, stack, HTML o credenciales del proveedor a la respuesta. El registro del servicio incluye etapa, operación, código, duración, usuario y correlación, sin payload completo.

Resultado/error: HTTP 500 `PREPARACION_READ_FAILED`, `data:null`, soporte seguro y correlación. No se transforma el fallo en catálogo vacío, aprobación inexistente o política permissiva. No hay reintento de negocio automático.

### UC-08 Cancelación cooperativa

Precondición: token cancelado observado por una lectura nueva. `Get` pasa `ct` a `Preparar`; `Read<T>` comprueba antes/después de `GetAllAsync<T>`. `OperationCanceledException` con token cancelado se propaga y no se fabrica un éxito ni un estado HTTP específico de cancelación.

Límites/alternativas: `IDapperCrudEngine.GetAllAsync<T>` no recibe token; no se garantiza abortar SQL iniciado. Correo/firmas/tipos legacy no reciben token; una excepción envuelta en `LeerOperacionConocidaAsync<T>` puede seguir UC-07. Tampoco se acredita descarte de respuestas obsoletas en una UI de preparación. Resultado observable final depende del host/transporte; no se documenta 499 como contrato implementado.

## Correspondencia y límites de cobertura

Los ocho casos anteriores describen el GET y sus alternativas revisadas, no todo el sistema de correspondencia. Los DTOs, clases, interfaces, métodos y sobrecargas están en `07-Inventario-Tecnico.md`; cada diagrama enlaza sus archivos de soporte. La comprobación automática descrita en `08-Validacion-Documentacion.md` valida correspondencia estructural, no demuestra por sí sola la fidelidad completa de estos flujos ni cobertura integral de todos los repositorios. Los antecedentes de requisitos y pruebas de la primera tabla se conservan como trazabilidad histórica, no como nuevas ejecuciones de esta revisión.
