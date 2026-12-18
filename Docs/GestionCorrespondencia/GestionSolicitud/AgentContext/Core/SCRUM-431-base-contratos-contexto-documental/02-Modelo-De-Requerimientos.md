# Modelo de requerimientos y casos implementados

Alcance: base contractual del prompt 01; preparación/indexación/extracción/lectura de fragmentos quedan en fases siguientes. La publicación y cierre aún no se declaran terminados. Identidad pública resuelta con ID de respuesta opcional; idSolicitud genérico no está admitido.

[Authorize] se ejecuta en middleware antes de MVC. El handler propio conserva el anterior para otras rutas; el caso de uso exige claims únicos y ACL persistida, sin bypass administrativo.

DTO y Limits rechazan miembros desconocidos; frontera corta query/body inválido con 400; servicio valida combinaciones por origen, ID opcional/rangos y límites antes de negocio. CancellationToken se propaga, sin inventar HTTP de cancelación.

## UC-01

**actors**: Usuario autenticado con identidad DocuArchi y radicador acreditados.

**preconditions**: ResolutionSource RADICACION, radicado no vacío; Tipo opcional entrante/saliente y sin ruta/tarea.

**mainFlow**: Resolver radicación por radicado/radicador, validar ENLASE, listar con page 1 y size 201, aplicar ACL y componer metadata.

**alternatives**: idRespuestaRadicado omitido o null conserva este recorrido; si está presente añade responsabilidad y coherencia de respuesta.

**errors**: 400 por entrada, 403 por pertenencia/ACL, 404 por contexto ausente, 409 por ambigüedad y 500 por lectura/configuración.

**results**: 200 con partial por preparación no integrada o empty tras inventario completo sin autorizados.

Firmas participantes:

- `ConsultarContextoDocumentalSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
- `ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>`

## UC-02

**actors**: Usuario autenticado con login y alias Workflow del servidor.

**preconditions**: ResolutionSource WORKFLOW, radicado y ruta/tarea positivas representables; mode admitido.

**mainFlow**: Resolver identidad Workflow y tarea operativa, comprobar asignación/actividad/modo, acreditar gabinete y listar antes de ACL y respuesta.

**alternatives**: El ID de respuesta es opcional; si se informa se contrasta con la fila y el gabinete acreditado.

**errors**: 403 por identidad/asignación, 404 por tarea no resoluble, 409 por discordancia, 500 por fallo operativo; no se cambia de origen para esconder rechazo.

**results**: Metadata de documentos autorizados, nunca texto preparado supuesto.

Firmas participantes:

- `ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>`

## UC-03

**actors**: Usuario Gestión habilitado con permiso ra.gestion.respuesta y empresa acreditada.

**preconditions**: GESTION_RESPUESTA con radicado o PK positiva; origen omitido se infiere solo si existe PK positiva.

**mainFlow**: Acreditar identidad/empresa/área/responsable y fila única; resolver gabinete por Workflow persistido, gabinete origen o RA acreditada si falta gabinete sin Workflow.

**alternatives**: GABINETE e ID_IMAGEN null/0 no obligan a fallar; imagen positiva se verifica en inventario completo. No se usan los campos *_RESPUESTA.

**errors**: 404 sin fila; 403 fuera de responsabilidad; 409 filas múltiples, referencia discordante o Workflow incompleto; 500 campo ENLASE/configuración inválidos.

**results**: Mismo contrato de respuesta y ACL documental que RA/WF; la nueva fuente no sustituye las anteriores.

Firmas participantes:

- `ResolverRespuestaAutorizadaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, usuarioId: int, alias: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>`
- `ResolverGabineteRespuestaAsync(respuesta: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow, actor: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental.ContextoDocumentalRadicadoDto>`
- `ConsultarContextosRespuestaAsync(radicado: string?, idRespuestaRadicado: long?, alias: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>>`

## UC-04

**actors**: Usuario con gabinete y documentos visibles según permisos persistidos.

**preconditions**: Contexto acreditado y listado consistente; máximo 200 documentos evaluados y maxDocuments validado.

**mainFlow**: Filtrar por ACL antes de identidad/conteos, resolver digest común y revalidar todos los autorizados, contexto y gabinete antes de entregar.

**alternatives**: Inventario incompleto mantiene partial y warning; límite de salida conserva cobertura autorizada evaluada y activa truncated.

**errors**: 403 por revocación; 409 si cambia referencia; 500 por IDs repetidos/no positivos o relación ENLASE discordante.

**results**: Empty solo con inventario completo sin autorizados; fragments vacío, summary/sourceVersion/extractionRef null, sin bytes ni rutas.

Firmas participantes:

- `ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>`
- `PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>`

## UC-05

**actors**: Cliente de la API y operador que correlaciona respuesta con logs seguros.

**preconditions**: Error de binding, autorización, negocio o persistencia, con causa/código solo cuando la dependencia los entrega.

**mainFlow**: Conservar causa interna y código real, proyectar Code/UserMessage y diagnóstico permitido, correlacionar requestId y serializar en Production.

**alternatives**: Causa desconocida queda null; resultado sin excepción conserva código resultado; fallos secundarios se cuentan aparte. RequestAborted se propaga.

**errors**: HTTP 400/401/403/404/409/500 del catálogo; no se devuelve Exception, SQL, ruta absoluta, credencial ni contenido documental.

**results**: AppResponses seguro, no-store y X-Request-Id; message mantiene código funcional y meta.Metadata describe etapa/operación/causa disponible.

Firmas participantes:

- `CrearErrorSolicitud(codigo: string, requestId: string, etapa: string, causa: System.Exception? = null, usuarioId: int = 0, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>`
- `OnExceptionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ExceptionContext): System.Threading.Tasks.Task`

## Trazabilidad de requisitos originales

| ID | Obligación | Implementación/evidencia |
|---|---|---|
| RQ-01 | Una sola API POST y tool prevista | Acción única, contrato y secuencia principal; no registro de tool implementado. |
| RQ-02 | Autorizar contexto y documentos | Claims servidor, responsabilidad de respuesta y ACL persistida antes de datos/conteos. |
| RQ-03 | Reutilizar listado legacy | Adaptador RA/WF y listado de respuesta con referencias acreditadas. |
| RQ-04 | Envelope transversal | AgentContextEnvelope/AgentContextSourceRef comunes, sin envelope paralelo. |
| RQ-05 | Identidad/procedencia | stableSourceId común; sourceVersion/extractionRef null por preparación fuera de fase. |
| RQ-06 | Estados y colecciones | Base solo partial/empty/failed; empty exige inventario completo. No ready supuesto. |
| RQ-07 | No originales/OCR online | No invoca lector preparado, originales, jobs ni esperas de OCR. |
| RQ-08 | No texto inventado | fragments=[], summary=null; página desconocida nullable en contrato. |
| RQ-09 | Presupuestos | Validación de tres límites; truncamiento de documentos/inventario observado. |
| RQ-10 | Errores observables | ERR-01..08, pruebas HTTP Production y logs seguros correlacionados. |
| RQ-11 | Capas/DI/LEG | Cinco repos, DI modular y revisión de 42 miembros afectados. |
| RQ-12 | E2E reutilizados | Login/cliente/SQL existentes, API completa y 11 intercambios reales aprobados. |
| RQ-13 | DOC/radiografia-v1 | Inventario 463 símbolos, 17 vistas y visor con exportaciones; prueba estructural separada del contraste semántico. |
| RQ-14 | No DDL ni preparación de fases siguientes | Proyección de tabla existente; scripts SQL no aplican a esta base. |
| RQ-15 | Publicación/reconstrucción/archivo | Pendiente en el flujo, no se acredita por las pruebas locales. |
| RQ-16 | Flujo técnico TXT final | Cajas/decisiones actualizadas con origen nullable, causas y HTTP; evidencia por hashes. |
| RQ-17 | ID respuesta opcional | Omitir/null conserva RA/WF; fuente respuesta adicional y coherencia obligatoria si se informa. |
