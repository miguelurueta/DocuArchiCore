# Casos de uso y revisión HTTP — SCRUM-500

Alcance documental local: 61 archivos productivos completos de cinco repositorios, con 1.263 símbolos. El inventario incluye miembros históricos de archivos compartidos; no declara una modificación funcional de cada miembro. [Configuración](documentation-local.json), [inventario](27-Inventario-Tecnico.md), [contrato HTTP](06-Contrato-HTTP.md) y [matriz de verificación](08-Matriz-Requisitos-Verificacion.md).

Las pruebas de 251 son automatizadas; los recorridos reales y su restauración están en 15..24 y checkpoint 247. Las matrices 6.14/6.15, cierre administrativo 4.28 e integración final siguen sus tareas propias. Las revisiones vigentes LEG/ERR están en 31/32, con reportes independientes por fuente y requisito. Gestión Respuesta se conserva en [26](26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md) como propuesta para ticket dependiente; no amplía el PATCH actual.

## UC-01

**Actores:** Cliente WF o RA y usuario autenticado con capacidad del módulo.

**Precondiciones:** Documento e inventario existentes, contexto único y autorizado, regla del trámite/dirección válida, firma y expedientes comprobados.

**Principal:** Convertir el comando, acreditar actor/contexto/documento, resolver la regla positiva, preparar clasificación de destino, revalidar bajo transacción y coordinar SQL/XML con auditoría.

**Alternativas:** La regla puede pertenecer a otra serie/subserie; no se bloquea por esa diferencia. Sin expediente relacionado legítimo se omite XML.

**Errores:** 403 por acceso; 404 por documento; 409 por inventario, regla, firma, expediente, unicidad o concurrencia; 500 si no se acredita una comprobación.

**Resultados y límites:** 200 con clasificación persistida y CambioAplicado=true. Reales: RA sin expediente y RA/WF con expediente; el WF real ejecutado no cubre cambio entre series.

Firmas participantes:

- `ActualizarTipologiaWorkflowRadicacionAsync(idDocumento: string, solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ActualizarTipologiaWorkflowRadicacionAsync(solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto, idDocumento: long, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion.ResultadoHttpActualizacionTipologia>`
- `CoordinarActualizacionTipologiaAsync(solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto, idDocumento: long, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ResultadoCoordinacionTipologia>`
- `AcreditarPlanTransaccionalAsync(solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto, idDocumento: long, idOperacion: System.Guid, conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, conexionWorkflow: System.Data.IDbConnection?, transaccionWorkflow: System.Data.IDbTransaction?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.PreparacionTransaccionalTipologia>`

## UC-02

**Actores:** Cliente autorizado que retira la selección o repite el estado vigente.

**Precondiciones:** IdTipologiaDocumental aparece explícitamente; null requiere política de retirada acreditada. Todos los controles siguen aplicando incluso en la misma asignación.

**Principal:** Para null, consultar obligatoriedad y quitar solo tipología cuando se permite. Para igualdad, contrastar gabinete, inventario e índice/XML y devolver la misma asignación acreditada.

**Alternativas:** Mismo ID con clasificación diferente puede exigir cambio real. La ausencia del campo no equivale a null.

**Errores:** 400 por omisión; 409 TIPDOC-UPD-TYPOLOGY-REQUIRED si la política obliga; 500 ante política ausente, ambigua o ilegible.

**Resultados y límites:** Las mismas asignaciones WF y RA reales devolvieron 200/false sin auditoría funcional nueva. La retirada real ensayada devolvió 409; la retirada real permitida sigue pendiente.

Firmas participantes:

- `ActualizarTipologiaWorkflowRadicacionAsync(idDocumento: string, solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `PrepararRetiradaTipologia(anterior: MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.EstadoDocumentoActualizacionTipologia, exigeTipologia: bool): MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.PlanMutacionTipologiaDocumental`
- `CoordinarActualizacionTipologiaAsync(solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto, idDocumento: long, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ResultadoCoordinacionTipologia>`

## UC-03

**Actores:** Cliente inválido, usuario sin capacidad o documento restringido.

**Precondiciones:** La solicitud alcanza el pipeline de esta ruta; no se presume que errores de transporte anteriores sean respuestas de la aplicación.

**Principal:** Normalizar binding y challenge/forbid a AppResponses; después acreditar acceso antes de revelar existencia y comprobar firma/estado de las asociaciones existentes.

**Alternativas:** La ausencia legítima de expediente permite continuar; una referencia positiva rota produce rechazo. No se crean documento ni inventario.

**Errores:** 400/401/403/404/406/409/415 y 500 según causa controlada; la factoría conserva causa privada y limita datos públicos.

**Resultados y límites:** Reales observados: 403 sin permiso WF, 404 documento ausente, 409 expediente cerrado y 409 indicador de firma. Los estados temporales se restauraron; el indicador de firma no fue una firma criptográfica real.

Firmas participantes:

- `ActualizarTipologiaWorkflowRadicacionAsync(idDocumento: string, solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ResolverActorAutorizado(contexto: string): MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ActorActualizacionTipologia`
- `CrearRespuestaError(codigo: string, requestId: string?, etapa: string, operacion: string, duracionMs: long, usuarioId: int? = null, causa: System.Exception? = null, campo: string? = null): MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion.ErrorHttpActualizacionTipologia`

## UC-04

**Actores:** Coordinador del comando, MySQL y sistema de archivos configurado.

**Precondiciones:** Estado anterior/destino acreditado y recursos identificados; solo los XML requeridos participan.

**Principal:** Leer sin retener la transacción preliminar, recuperar pendientes relevantes, bloquear recursos físicos, reabrir y revalidar SQL, preparar material durable, escribir SQL/auditoría, reemplazar XML y solicitar commit.

**Alternativas:** La misma asignación finaliza sin cambio; tras excepción se acredita el resultado con otra conexión, manteniendo bloqueos hasta decidir la reconciliación.

**Errores:** 500 TIPDOC-UPD-PERSISTENCE-FAILED si se acredita reversión; 500 TIPDOC-UPD-RECOVERY-PENDING si el resultado sigue indeterminado o contradictorio.

**Resultados y límites:** La suite focalizada 251 pasó 69 pruebas con MySQL y archivos desechables; incluye dos documentos que comparten XML y escritor externo tras preparación. No certifica una E2E real.

Firmas participantes:

- `CoordinarActualizacionTipologiaAsync(solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto, idDocumento: long, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ResultadoCoordinacionTipologia>`
- `EjecutarProtocoloBajoBloqueosAsync(solicitud: MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion.ActualizarTipologiaWorkflowRadicacionRequestDto, idDocumento: long, idOperacion: System.Guid, preliminar: MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.PreparacionTransaccionalTipologia, xml: MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion.ISesionRegistroDurableTipologia?, secundarios: System.Collections.Generic.List<System.Exception>, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ResultadoCoordinacionTipologia>`
- `AcreditarResultadoSqlAsync(preparacion: MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.PreparacionTransaccionalTipologia, auditoria: MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ReferenciaAuditoriaTipologia?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion.IResultadoSqlActualizacionTipologia>`

## UC-05

**Actores:** Servicio de inicio y recuperador propio de tipología.

**Precondiciones:** Ubicaciones resueltas por servidor; manifiesto, identidad, rutas relativas, hashes y evidencia SQL se deben acreditar.

**Principal:** Explorar candidatos propios, abrir recursos con exclusión, acreditar SQL/auditoría y reconciliar únicamente los XML de la operación; cerrar material solo con concordancia.

**Alternativas:** Antes de un comando se recuperan pendientes relevantes; al iniciar se revisan ubicaciones configuradas. Material ajeno o contradictorio permanece sin restauración ciega.

**Errores:** La lectura indeterminada, material inválido, rutas no acreditadas o conflicto mantienen pendiente y conservan las causas privadas.

**Resultados y límites:** La prueba automatizada de reinicio cubre 13 ventanas, incluidas SQL sin XML y XML sin commit; no se declara reinicio real supervisado.

Firmas participantes:

- `ExecuteAsync(stoppingToken: System.Threading.CancellationToken): System.Threading.Tasks.Task`
- `RecuperarUbicacionesConfiguradasAsync(cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.ResultadoBarridoRecuperacionTipologia>`
- `RecuperarAntesDeOperacionAsync(preparacion: MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion.PreparacionTransaccionalTipologia, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task`

## UC-06

**Actores:** Inicio o renovación de sesión de Gestión Documental, Radicación o Workflow.

**Precondiciones:** Perfiles y flags persistidos leídos por servidor; no se reciben permisos efectivos desde el cuerpo PATCH.

**Principal:** Los ClaimsBuilder conceden cada capacidad únicamente si su flag vale 1; el permiso WF o RA se exige junto con identidad de módulo y autorización del recurso.

**Alternativas:** Los permisos de Producción y Migración conservan independencia. El catálogo GET conserva sus estrategias; Gestión Respuesta queda como propuesta para ticket dependiente.

**Errores:** Flag distinto de 1 no concede el permiso. Un claim de otro módulo no autoriza el comando.

**Resultados y límites:** Pruebas automatizadas de perfiles/login y compatibilidad previas documentadas; 4.28 conserva pendiente su cierre administrativo. No se declara implementado un API administrativo nuevo.

Firmas participantes:

- `Build(p: MiApp.Models.Models.Workflow.Usuario.PermisosUsuarioWorkflow): System.Collections.Generic.IEnumerable<System.Security.Claims.Claim>`
- `Build(p: MiApp.Models.Models.Radicacion.Usuario.PerfilarUsuarioRadicador): System.Collections.Generic.IEnumerable<System.Security.Claims.Claim>`
- `Build(p: MiApp.Models.Models.GestorDocumental.usuario.RemitDestInternoPerfilProduccion): System.Collections.Generic.IEnumerable<System.Security.Claims.Claim>`

## Frontera HTTP

PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento} | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

El Controller exige Authorize. Program.cs registra JWT Bearer con validación de firma, emisor y audiencia y ClockSkew cero, AddAuthorization, UseAuthentication antes de UseAuthorization; no se encontró FallbackPolicy en ese archivo. La extensión propia registra ResultadoAutorizacionActualizacionTipologia y el caso de uso usa ICurrentUserService, permiso del módulo y autorización de tarea/radicado/documento; Authorize por sí solo no acredita el recurso.

Program.cs conserva PropertyNamingPolicy=null. El convertidor específico rechaza campos desconocidos/duplicados, tipos y rangos inválidos y ausencia de selección, diferencia null explícito, y limita Contexto a WORKFLOW/RADICACION. La frontera propia valida negociación/binding y el Controller convierte idDocumento a long positivo; Required y nullabilidad del inventario no sustituyen estas comprobaciones ni las reglas del servidor. El atributo SolicitudActualizacionTipologiaDesdeJson conserva origen Body y selecciona el enlazador exclusivo; reutiliza MVC con mensajes de formatter desactivados para conservar la excepción y evita su log crudo. No modifica el formateador global ni reemplaza el convertidor estricto del DTO.

La firma retorna IActionResult; se inspeccionaron ProducesResponseType, cuerpo del Controller, FronteraHttpActualizacionTipologia, resultado del servicio y AutoMapperProfile: se serializa AppResponses<ActualizarTipologiaDocumentalResponseDto> con ClasificacionTipologiaDocumentalDto. Las causas, manifiestos y rutas privadas no son DTOs públicos. Los null de ID/descripción de tipología se fuerzan presentes mediante JsonIgnoreCondition.Never.

Program.cs se inspecciona manualmente como configuración global fuera de los 61 archivos inventariados: SHA-256 `87587c6460d034c949426bfd0beb538a82edfe862fa3cc819d741f1a7d8ab1b5`. No se exporta porque contiene registro global ajeno al alcance; no se declara cobertura de todas sus rutas. Las fuentes, contexto y DLL referenciadas forman el sourceDigest; este hash adicional permite comprobar que la revisión global no quedó obsoleta.

## Alcance de la revisión documental

Contraste vigente de 61 fuentes productivas y 1.263 símbolos, con el enlace JSON exclusivo del parámetro y conservación de la excepción antes de su proyección segura. Las 345 pruebas del módulo y 97 de compatibilidad se ejecutaron sobre estas fuentes (277/276), y el foco de binding pasó 25 casos (275). Se conservan los intentos previos fallidos. La revisión LEG se renueva por miembro y ERR por requisito; esta revisión documental no sustituye integración final ni E2E reales supervisadas.

DOC-01..08 para los archivos incluidos explícitamente, completos y sin exclusiones internas. Fuentes de contexto y referencias en documentation-local.json. Program.cs global se inspeccionó manualmente fuera de la extracción para revisar autenticación/JSON; no se inventaría su API global ni se declara cubierto todo el repositorio.

Aplican [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Un PASS local confirma correspondencia estructural y consistencia del alcance declarado; no acredita fidelidad completa, pruebas reales no ejecutadas ni publicación. No incorpora tareas de CI.


Actualización de binding y aceptación ERR: la guía 32 y las evidencias 271..282 explican la pérdida de causa en MVC, los intentos fallidos y la corrección exclusiva del parámetro. 277 pasa 345 pruebas del módulo y 276 pasa 97 de compatibilidad; no son E2E reales. Las revisiones por miembro/requisito están en architecture-review.json; la integración final y los commits de publicación conservan sus gates.
