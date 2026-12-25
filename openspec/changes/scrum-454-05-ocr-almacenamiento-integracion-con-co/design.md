## Context

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-454. Motivación en proposal.md. Fuente inicial preservada en Source-Jira-Context.md. La guía consolidada ordena 431 → 432 → 433 → 434 → 435 → 454 → 436; las instrucciones históricas para reconstruir bases/tool quedan sustituidas por este alcance de integración.

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
<!-- documentation-radiography-policy: v1 -->

## Context Reference

openspec/context/multi-repo-context.md se regeneró contra siete repos del catálogo. Aplican openspec/context/OPSXJ_BACKEND_RULES.md, AGENTS.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Las rutas del prompt y de este diseño concretan el área autorizada; se conserva la DI modular existente.

Baselines: Models 80ef130b6d8269de13663deed2429275430db209; Repository 79fe934c705734be372f7243f0062ae31f6600f5; Services a505454240cd2442294dc3695ac5fcfd94969c0f; Api 28ac64260d3fe21f9a35ad24f7630452c9ce3bfe; DTOs fae07eef39f63f5e6c7f1b2bf9c5e638c0d80030; Abstractions d3208150e16bdebeeddbbb50b018fedd77f0fd65. Core parte del cierre SCRUM-435 ed37daa35a7c38ffa256f306da5c0eb0362431e5.

## Goals / Non-Goals

Goals: conectar admisión inicial recuperable, preparación común y lectura autorizada; conservar reintentos/CAS/ACL y demostrar el recorrido real. La preparación se ejecuta en segundo plano y la petición de contexto permanece de lectura.

Non-Goals: reconstruir 431..435, crear otro índice OCR, otro motor/worker o endpoint de consulta, generación de borradores, frontend React, backfill masivo, activación automática de políticas ni cierre general de observabilidad/operación reservado a 436/455.

## Decisions

1. **Productor y frontera del núcleo.** Ampliar la integración mediante un adaptador del dominio Solicitud alrededor del contrato IStorageProcessingAdmissionService, compuesto en SolicitudDocumentalContextServiceCollectionExtensions. El núcleo DocumentProcessing no recibe dependencias hacia Solicitud. Reutilizar PrepareAsync/EnlistAsync/ConfirmAsync/CancelAsync y el StorageContext existente; registrar el servicio base por separado para evitar recursión en DI. No invocar el indexador desde el POST de consulta ni agregar Task.Run. Alternativa descartada: admisión desde la consulta, porque cambiaría su contrato de lectura y sus garantías.

2. **Referencias y actor.** Obtener referencias de StorageWorkflow, StorageAnexoRespuesta o la resolución/campos de Radicación ya validados. Si hay referencias contradictorias, rechazar la admisión con causa controlada; no elegir arbitrariamente un origen. Un IdRespuestaRadicado recibido es una referencia opcional, no una autorización ni una fuente de ruta/tarea/gabinete/imagen. Resolver actor Gestión/DocuArchi y empresa/módulo mediante relaciones bidireccionales actuales del servidor; no asumir que usuarioid del módulo de almacenamiento es siempre UsuarioGestion. Reutilizar IActorIndexacionSolicitudRepository y resolutores canónicos; ausencia/ambigüedad de relación impide admitir. En background volver a consultar cuenta y permisos; nunca conservar JWT, contraseña, login como autoridad ni claims serializados completos.

3. **Outbox y persistencia.** Usar ra_contex_solic_document_event, cuyo script432 permite context_id/document_context_id nulos, scope_key, event_key único, payload_json, estados, lease y reintentos. Nuevo tipo cerrado de evento para admisión inicial; no mezclarlo con solicitud-reconcile ni con auditorías. Payload interno versionado con actor/referencias mínimos, documento y snapshot físico relativo. Clave canónica incluye ámbito, operación y candidato/actor efectivo; replay equivalente se conserva y divergente produce conflicto. Registro en la conexión/transacción de almacenamiento mediante IDapperCrudTransactionalEngine/QueryOptions, sin commit/dispose propios. No insertar contexto ni copiar texto OCR en HTTP. No se planifica tabla/columna nueva: verificar SHOW CREATE TABLE/índices reales antes de programar persistencia. Si falta esquema, entregar solo SQL mínimo al usuario para su aplicación.

4. **Finalización física recuperable.** El evento no autoriza indexar por el mero commit de metadata. Conservar el manifiesto del conjunto completo usando el plan y descriptores/hash existentes; reutilizar el snapshot común cuando exista. La confirmación tras StorageDocumentState.Completed agiliza la admisión. Si el proceso cae antes/después de esa confirmación, el consumidor verifica XML, conjunto, hashes y raíz actual con StorageProcessingPhysicalManifest.VerifyAsync; archivos incompletos siguen pendientes, cambiados/cancelados quedan obsoletos. No fabricar política habilitada para construir el snapshot ni depender de memoria para recuperarse. La política del gabinete deshabilitada admite una proyección excluida sin lanzar extracción; una integración/worker global deshabilitados no se activan por esta entrega.

5. **Consumo y replays.** Consumir lotes acotados del ámbito con lease/UTC del servidor desde los hosted services existentes, con servicios scoped. Revalidar actor, referencia y estado físico antes de IndexarContextoSolicitudAsync; reutilizar eventoOrigen estable. Solo confirmar la admisión procesada tras el commit autorizado del índice y con la reserva vigente. Si se pierde el proceso entre ambos commits, replay del mismo evento reutiliza el resultado idempotente. El seguimiento de SCRUM-433 continúa reconciliando resultados OCR/Office y cambios de vínculo/ACL/versiones. Entrega al menos una vez; no prometer exactamente una vez. Eventos antiguos nunca restauran versiones retiradas: consultar inventario/resultado actuales y mantener CAS.

6. **Contrato público.** Mantener POST /api/GestionCorrespondencia/solicitudes/contexto-documental, DTOs y sobre solicitud-document-context-v2/agent-context-v1. Sin escrituras, jobs, OCR, polling o acceso al original desde esa lectura. Mantener flags, límites, nueve contadores de cobertura, páginas acreditadas y sourceFileRef/fragmentId comunes. La ausencia de asociación preparada mantiene pending/stale, no un ready inventado. De ra_respuesta_radicado se usan solo ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_AREA. Incluir HTTP401/403/400/409/errores actuales y estados parciales sin reinterpretarlos.

7. **Errores y legibilidad.** Aplicar Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md, ERR-01..08, a los caminos afectados de almacenamiento/contexto. Revisar consumidores y serialización; conservar message, Code, UserMessage y HTTP existentes. Propagar causa primaria y secundaria disponible, sanitizar antes de truncar, correlacionar requestId/stage/operation/errorCode/metaStatus/durationMs/usuarioId con logs seguros y diagnóstico útil en Production. Reutilizar fábricas/catálogos, no exponer ex.Message/SQL/secretos/rutas/texto. Ejecutar pruebas HTTP serializadas de causa conocida/desconocida, fallo sin excepción, compensación y correlación. Registro apiErrorReview con ocho requisitos solo tras ejecutar. Métodos, interfaces y constructores nuevos/modificados cumplen LEG-01..08: español descriptivo, Async y XML útil con parámetros/retornos reales; justificar por miembro nombres impuestos por la interfaz existente. Revisar semántica y hashes, sin renombrado histórico general.

8. **E2E y documentación.** Reutilizar inventario y runners433/434/453/435; extender lo mínimo para entrar por productor/worker reales. Un driver que invoque el indexador directamente acredita pruebas de componente, no la nueva conexión productiva. Conservar login normal, entradas/salidas y consultas/tablas antes/después; protección de originales y restitución de mutaciones autorizadas. Carpeta propia Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-454-integracion-contexto-solicitud: estructura01..09, resumen de funciones con rutas, flujo técnico textual fiel al código final, clases con miembros, secuencia por API con filtros/helpers, SVG/PNG/Visor y revisión semántica/visual radiografia-v1. DOC-01..08 solo local, sin trabajos CI nuevos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Modelo interno aditivo y CI |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Models integrado y CI |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | Persistencia/contratos integrados y CI |
| 4 | DocuArchi.Api | consumer | repo_build | MiApp.Models, MiApp.Repository, MiApp.Services | Dependencias integradas y CI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | CI de cada repo y reconstrucción inmutable |

## Risks / Trade-offs

- Una admisión durable agrega escritura mínima al almacenamiento relevante; rollback debe retirar el evento y una falla posterior no se presenta como error retrospectivo de un guardado ya confirmado. Probar caída y recuperación, no solo el camino normal.
- La identidad del usuario cambia entre módulos; resolver relaciones del servidor y probar actor ambiguo/revocado antes de habilitar admisiones.
- Contextos sin una nueva operación productora no reciben backfill implícito. Reconciliar lo ya admitido y documentar el límite; cualquier backfill histórico requiere operación administrativa explícita separada.
- Reconciliación eventual y workers deshabilitados pueden mantener pending. No hay SLA numérico ni activación automática.
- Hashes/manifiestos se preparan con primitivas existentes; medir impacto en almacenamiento sin introducir OCR en HTTP.

## Migration Plan

Inventariar esquema/configuración reales; usar tablas e índices existentes. Desplegar Models → Repository → Services → Api de forma compatible, con los flags actuales conservados; verificar DI y comportamiento en disabled antes del E2E. Rollback de código: retirar el adaptador/consumidor nuevo, conservar los eventos nuevos y su historial sin que el consumidor anterior los reserve; la lectura y seguimiento previos siguen funcionando. No borrar evidencia ni originales. SQL faltante se entrega al usuario y se espera su aplicación.

## Estado de revisión

Diseño de integración preparado; sin aprobación runtime. Pruebas funcionales, E2E, revisión LEG/ERR/DOC por hashes y CI se realizan durante implementación y antes de publicación. La validación OpenSpec y prompt-review solo comprueban estructura/instrucciones.
