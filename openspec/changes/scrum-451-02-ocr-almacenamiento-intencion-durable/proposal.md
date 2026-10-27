## Why

El almacenamiento confirma su transacción documental antes de copiar archivos. SCRUM-450 creó política, identidad, manifiestos e intenciones, pero todavía no los conecta a ese recorrido. Una caída entre commit, copia y confirmación puede perder el disparo o dejar que un conjunto parcial parezca procesable.

## What Changes

- Integrar admisión de intención en la conexión/transacción del documento, con política por base/gabinete.
- Confirmar duraderamente un manifiesto de todos los archivos verificados y recuperar confirmaciones pendientes por páginas.
- Cancelar o invalidar intenciones ante compensación, reemplazo y borrado, preservando la causa primaria.
- Conservar el contrato exitoso de almacenamiento y verificar ERR-01..08 en sus errores HTTP serializados, con configuración Production.
- Reutilizar la infraestructura existente; no ejecutar OCR desde HTTP ni activar procesamiento productivo.

## Capabilities

### New Capabilities
- jira-scrum-451: Intención de procesamiento atómica con almacenamiento y confirmación física recuperable.

### Modified Capabilities
- Integración interna de almacenamiento con el núcleo de SCRUM-450; compatibilidad HTTP existente obligatoria.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-451
- OpenSpec change path: openspec/changes/scrum-451-02-ocr-almacenamiento-intencion-durable/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Contexto multi-repo obligatorio: openspec/context/multi-repo-context.md.
- Antecedente: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/README.md.
- Documentación propia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-451-intencion-durable-confirmacion-fisica/README.md.
- Models/Repository/Services/Api requieren cambios funcionales. DTOs se mantienen sin cambios salvo necesidad demostrada de compatibilidad. React solo se inspecciona y prueba como consumidor; no se implementa frontend.
