# Requerimientos y casos de uso — SCRUM-435

## UC-01

actors: Indexador de fondo existente.

preconditions: Actor y documento acreditados; disponibilidad observada; esquema de SCRUM-432 vigente.

mainFlow: Convertir resultado comun en referencias y confirmar mediante el CAS existente del indexador.

alternatives: No hay texto disponible: conservar estado y referencias vacias; la preparacion productora sigue gobernada por el nucleo.

errors: Validacion de proyeccion o conflicto CAS; sin commit declarado.

results: Proyeccion de version, extraccion y procedencia; sin duplicar texto.

Firmas reales participantes:

- `PrepararReferenciasDocumentoAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, resultado: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.DisponibilidadPersistidaDocumento, identidadContexto: string, eventoOrigen: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoProyeccion>`
- `IndexarContextoSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>`

## UC-02

actors: Cliente HTTP o consumidor interno con principal autenticado.

preconditions: Inventario actual autorizado y referencias preparadas de la version comun vigente.

mainFlow: Consultar inventario, asociacion, disponibilidad y fragmentos comunes; revalidar inventario, revision y Sellos antes de devolver.

alternatives: Sin asociacion devuelve pending; asociacion antigua devuelve stale; sin resultado conserva el estado comun.

errors: Referencia ajena/rota, artefacto faltante o cambio concurrente rechazan la entrega.

results: Texto limitado con IDs/version/extraccion reales, sin lectura fisica ni nuevos jobs.

Firmas reales participantes:

- `LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>`
- `LeerFragmentosPreparadosAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, versionOrigen: string, referenciaExtraccion: string, referencias: System.Collections.Generic.IReadOnlyList<string>, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>`

## UC-03

actors: Consumidor interno autorizado.

preconditions: Limites validos del contrato existente y texto comun acreditado.

mainFlow: Aplicar limite documental y por fragmentos, presupuesto global UTF-16 y 4000 tokens estimados; remover controles sin dividir runas.

alternatives: Inventario incompleto o limite alcanzado conserva partial; vacio solo tras inventario completo; texto vacio/blanco no acredita ready.

errors: Cancelar propaga OperationCanceledException; no convierte cancelacion en texto documental.

results: Summary null, pagina conocida o null, sourceRefs coherentes; un fragmentId estable puede llevar texto recortado.

Firmas reales participantes:

- `SanitizarYLimitarFragmento(texto: string, caracteresDisponibles: int, tokensDisponibles: int, out tokensEstimados: int, out truncado: bool): string`
- `LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>`

## UC-04

actors: Actor cuyo permiso, contexto o resultado cambia durante la lectura.

preconditions: Primera autorizacion superada; salida aun no entregada.

mainFlow: Revalidar ACL documental, inventario, identidad y revision; contrastar Sellos observados.

alternatives: Referencia de otro documento se rechaza aun dentro del mismo gabinete.

errors: SOL_CTX_FORBIDDEN, SOLICITUD_INDEXACION_INVENTARIO_CAMBIO, SOLICITUD_CONTEXTO_REVISION_CONFLICTO o STORAGE_PROCESSING_OBSERVATION_CONFLICT.

results: Salida completa descartada ante carrera; causa conservada sin contenido sensible en logs.

Firmas reales participantes:

- `ValidarPermisoLecturaPreparadaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task`
- `LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>`

## UC-05

actors: Dos contextos autorizados del mismo documento.

preconditions: Misma identidad documental/version/extraccion comun y pertenencia acreditada para cada contexto.

mainFlow: El indexador guarda asociaciones por contexto y actor; el lector reutiliza los IDs comunes sin preparar otro job.

alternatives: Permiso o referencias de un contexto no se transfieren al otro; cada lectura autoriza de nuevo.

errors: Falta de pertenencia rechaza aunque exista la extraccion.

results: Misma extraccion y fragmentos, distintas asociaciones cuando la identidad de contexto difiere.

Firmas reales participantes:

- `ObtenerIdentidadContexto(usuarioDocumental: long): string`
- `LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>`

## UC-06

actors: Cliente HTTP de la API preparada existente.

preconditions: JWT valido y JSON sin parametros query; claims, contexto y permisos vigentes.

mainFlow: Autorizar, ejecutar callbacks MVC, llamar al orquestador preparado y serializar el JsonResult local tras su retorno.

alternatives: Challenge/forbid, binding invalido o excepcion cortocircuitan; el orquestador conserva rechazo y causa del adaptador preparado.

errors: HTTP 400/401/403/404/409/500 del catalogo existente; cancelacion del cliente conservada.

results: HTTP previo conservado y DTO aditivo v2; texto comun acreditado y limitado, sin OCR online.

Firmas reales participantes:

- `ConsultarContextoDocumentalSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

## Frontera HTTP previa

Authorize y middleware JWT existentes; handler propio conserva challenge/forbid. El servicio acredita usuarioid, IdUsuarioDa y aliases del principal, pertenencia RA/WF/respuesta y ACL antes y despues. El body no concede permisos.

ResourceFilter rechaza query string; ActionFilter rechaza binding/cuerpo ausente. Servicio valida origen, referencias coherentes y limites: documentos 1..100, fragmentos 1..20, caracteres 1..100000; URLs temporales true se rechazan; flags controlan fragmentos, resumen reservado null.
