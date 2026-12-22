## Why

SCRUM-431 devuelve metadata autorizada sin preparar contexto. SCRUM-432 aporta persistencia. SCRUM-433 debe indexar asociaciones y disponibilidad en segundo plano reutilizando listado y resultados comunes, sin OCR ni lectura de originales desde la consulta online.

## What Changes

- Resolver origen y permisos; reutilizar ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync.
- Guardar asociaciones, referencias comunes, cobertura, eventos y checkpoints en ra_contex_solic_* con revision optimista.
- Reconciliar cambios y preparar documentos mediante el nucleo comun durable, sin otra cola OCR ni tareas olvidadas.
- Resolver las brechas de disponibilidad sin trabajo fisico, admision durable, tarea sola y paginacion antes de activar integracion.
- Mantener el contrato HTTP de SCRUM-431 e IdRespuestaRadicado opcional; no se propone otro endpoint administrativo.
- Ampliar regresion/aceptacion y reutilizar runners E2E existentes con evidencia nueva real.

## Capabilities

### New Capabilities
- jira-scrum-433: Indexacion y reconciliacion documental de solicitudes fuera del request HTTP.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-433
- OpenSpec change path: openspec/changes/scrum-433-agente-redactor-respuesta-indexacion/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Alcance refinado y estado

- PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/822.
- Referencia multi-repo: openspec/context/multi-repo-context.md. Regenerar antes de cambios cruzados.
- Repos con código productivo: Models, Repository, Services y Api (39 fuentes). Core contiene pruebas/runners/documentación. DTOs y Abstractions conservan su código.
- Documentacion propia: Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/10-Exploracion-Y-Plan.md.
- Aplicar AGENTS.md, DOC-01..08/radiografia-v1 y ERR-01..08 segun aplicabilidad; transportarlos explicitamente en traspasos a hermanos.
- Ampliación autorizada de alcance: tarea 9.13 completada. El productor y OcrTextChunkService.BuildChunks conservan la página acreditada hasta chunks/referencias/índice; procedencia desconocida permanece null. Pruebas de una/múltiples páginas y E2E real hasta el índice acreditadas en documentos 14, 15, 19 y 21. Los E2E anteriores mantienen el alcance de sus snapshots.
- Estado inicial (histórico): base implementada; 131 pruebas focales/regresión y dos integraciones MySQL aprobadas. No se ejecutó DDL, CI remota ni E2E completo con workers. IdSolicitud interno nullable usa la fila de respuesta acreditada según aclaración del usuario; RA/WF siguen admitidos sin esa referencia.


## Aclaración vinculante del usuario: campos válidos de respuesta

En SCRUM-433, ra_respuesta_radicado aporta exclusivamente ID_RESPUESTA_RADICADO, RADICADO, ID_REMIT_DEST_INT e ID_AREA. ID_RUTA_WF, ID_TAREA_WF, GABINETE e ID_IMAGEN de esa tabla se descartan: no sirven para resolver contexto, restringir documentos, comparar referencias o formar identidad del índice. La ruta/tarea se acredita desde el request/origen Workflow y el gabinete desde el resolutor canónico; la entrada de Gestión de respuestas sin referencias Workflow explícitas conserva resolución por Radicación autorizada. No deducir referencias ni relajar estados/asignación/ACL. No cambiar columnas físicas ni rellenar datos para forzar un E2E.

Se conserva el DTO público y las propiedades históricas del modelo de lectura por compatibilidad C#; el SELECT excluye las cuatro columnas y Services no consulta sus propiedades. Los tests deben suministrar metadata legacy contradictoria para demostrar su descarte, además de comprobar SQL, coherencia de radicado/propiedad, identidad estable y errores Production.

## Estado vigente — seguimiento en workers existentes

Se reutilizan OcrWorkerHostedService y OfficeWorkerHostedService. La admisión inicial es interna; proyección y seguimiento se confirman juntos. Los ciclos recuperan leases expirados, reconstruyen actor actual y revalidan inventario/ACL/disponibilidad. No hay host exclusivo, endpoint nuevo, otra cola OCR ni tabla nueva. Models sí cambia: tipos internos y extensión compatible de proyección.

E2E real vigente: contexto30/evento254, dos PDFs existentes, recuperación automática antes de otra llamada manual, cinco fragmentos/10.906caracteres y páginas1–4 del OCR141 verificadas. 249regresiones,53focales,7unitarias de host/Office y1aceptación MySQL controlada aprobadas; no sumar baterías solapadas. Evidencias y límites en Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/21-Admision-Y-Reconciliacion.md.

Estado histórico de esa etapa: Office/multiarchivo e invalidaciones E2E aún pendientes entonces. La aceptación se completó después en documentos 26, 27, 30, 33 y 35; consultar el estado actual de integración en 36-Integracion-Y-CI.md. Integración transversal de productores/lectores en454;434/435conservan lectura preparada.

## Corrección autorizada de perfiles por procesador

Alcance y traspaso LEG/DOC/ERR: Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/25-Implementacion-Perfiles-Por-Procesador.md. Perfil Office explícito, huella separada, bloqueo y recuperación coherentes; OCR conserva huella y JSON históricos. Sin DDL ni perfiles OCR ficticios. Validación administrativa conserva DTO/claims/códigos y se prueba en Production; E2E real8019 hasta índice. Contexto vigente: openspec/context/multi-repo-context.md.

## Estado actual de aceptación e integración

9.9 y correcciones de páginas/perfiles completadas con E2E reales (documentos 21, 26, 27, 30, 33 y 35). DOC local y LEG117 aprobados; 64/66 tareas. Models #158, Repository #242 y Services #352 integrados con CI aprobada. Api #279 integrada con CI aprobada. La unidad Core c371de1f aprobó reconstrucción de siete revisiones y perfiles backend/docs/e2e-node/opsxj; se prepara el snapshot de cierre y su revisión ligada al commit final. Los estados iniciales de las secciones anteriores conservan su contexto histórico. Ver 36-Integracion-Y-CI.md en la documentación del SCRUM.

Tarea 9.15 de transporte CI completada: el primer Core falló por outputs mayores de1MiB; gzip conserva el JSON íntegro y compatibilidad anterior, con regresión local completa y recepción remota aprobadas. Diagnóstico y datos reales en37; entrega y límites en38.
