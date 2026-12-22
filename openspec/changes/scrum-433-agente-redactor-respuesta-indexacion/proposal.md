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
- Repos con código: Services, Repository y Api; Core contiene pruebas/runners/documentación. Models y DTOs conservan sus contratos sin cambios de producción.
- Documentacion propia: Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/10-Exploracion-Y-Plan.md.
- Aplicar AGENTS.md, DOC-01..08/radiografia-v1 y ERR-01..08 segun aplicabilidad; transportarlos explicitamente en traspasos a hermanos.
- Ampliación autorizada de alcance: tarea 9.13 para conservar procedencia de página desde el productor OCR hasta chunks/referencias/índice. La causa observada está en OcrTextChunkService.BuildChunks, que actualmente no asigna PageNumber. Implementación y pruebas de página pendientes; el E2E anterior conserva su alcance de texto/versiones/referencias.
- Estado: base implementada; 131 pruebas focales/regresión y dos integraciones MySQL aprobadas. No se ejecutó DDL, CI remota ni E2E completo con workers. IdSolicitud interno nullable usa la fila de respuesta acreditada según aclaración del usuario; RA/WF siguen admitidos sin esa referencia.


## Aclaración vinculante del usuario: campos válidos de respuesta

En SCRUM-433, ra_respuesta_radicado aporta exclusivamente ID_RESPUESTA_RADICADO, RADICADO, ID_REMIT_DEST_INT e ID_AREA. ID_RUTA_WF, ID_TAREA_WF, GABINETE e ID_IMAGEN de esa tabla se descartan: no sirven para resolver contexto, restringir documentos, comparar referencias o formar identidad del índice. La ruta/tarea se acredita desde el request/origen Workflow y el gabinete desde el resolutor canónico; la entrada de Gestión de respuestas sin referencias Workflow explícitas conserva resolución por Radicación autorizada. No deducir referencias ni relajar estados/asignación/ACL. No cambiar columnas físicas ni rellenar datos para forzar un E2E.

Se conserva el DTO público y las propiedades históricas del modelo de lectura por compatibilidad C#; el SELECT excluye las cuatro columnas y Services no consulta sus propiedades. Los tests deben suministrar metadata legacy contradictoria para demostrar su descarte, además de comprobar SQL, coherencia de radicado/propiedad, identidad estable y errores Production.

## Estado vigente — seguimiento en workers existentes

Se reutilizan OcrWorkerHostedService y OfficeWorkerHostedService. La admisión inicial es interna; proyección y seguimiento se confirman juntos. Los ciclos recuperan leases expirados, reconstruyen actor actual y revalidan inventario/ACL/disponibilidad. No hay host exclusivo, endpoint nuevo, otra cola OCR ni tabla nueva. Models sí cambia: tipos internos y extensión compatible de proyección.

E2E real vigente: contexto30/evento254, dos PDFs existentes, recuperación automática antes de otra llamada manual, cinco fragmentos/10.906caracteres y páginas1–4 del OCR141 verificadas. 249regresiones,53focales,7unitarias de host/Office y1aceptación MySQL controlada aprobadas; no sumar baterías solapadas. Evidencias y límites en Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/21-Admision-Y-Reconciliacion.md.

Pendientes: Office/multiarchivo real, invalidaciones de negocio E2E, revisión documental/arquitectónica de commits, CI remota por todos los repos con código y reconstrucción inmutable. Sin publicación, merge ni cierre. Integración transversal de productores/lectores en454;434/435conservan lectura preparada.

## Corrección autorizada de perfiles por procesador

Alcance y traspaso LEG/DOC/ERR: Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/25-Implementacion-Perfiles-Por-Procesador.md. Perfil Office explícito, huella separada, bloqueo y recuperación coherentes; OCR conserva huella y JSON históricos. Sin DDL ni perfiles OCR ficticios. Validación administrativa conserva DTO/claims/códigos y se prueba en Production; E2E real8019 hasta índice. Contexto vigente: openspec/context/multi-repo-context.md.
