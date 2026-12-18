## Why

La tool de contexto de solicitud necesita un contrato propio de lectura, autorización y procedencia que reutilice el listado documental y el envelope transversal existentes. El prompt de Jira define una base por etapas, no un agente que redacte ni un OCR nuevo. La identidad de esta base quedó definida con idRespuestaRadicado opcional. La implementación local y el E2E positivo existen con claves persistidas reutilizadas; falta completar el cierre documental/arquitectónico y la publicación coordinada.

## What Changes

- Preparar la base del único POST api/GestionCorrespondencia/solicitudes/contexto-documental y la tool get_solicitud_document_context, en las rutas ya indicadas por el prompt.
- Mapear AgentContextEnvelope/SourceRef existentes y acreditar gabinete, relación documental y contexto antes del listado.
- Delimitar disponibilidad parcial cuando falte preparación; impedir el acceso a originales durante la lectura online. El lector común inspeccionado aún verifica originales: esta dependencia no se declara satisfecha.
- Concretar pruebas de contrato, autorización, errores Production y E2E reutilizados con evidencia real; conservar la diferencia entre inspección, pruebas con dobles y HTTP real.
- Mantener documentación propia SCRUM-431, DOC/radiografia-v1, LEG y ERR en cada traspaso.

## Capabilities

### New Capabilities

- jira-scrum-431: seguimiento del cambio y refinamiento de los requisitos de esta entrega. La especificación incluye los tres orígenes y el contrato parcial; el cierre global y publicación permanecen pendientes.

### Modified Capabilities

- None. No se ordena una migración de APIs, persistencia ni extractores existentes.

## Impact

Core conserva planificación, documentación y futuras pruebas. Los candidatos funcionales son API, DTOs, Services y un adaptador Repository si lo exige el diseño. Models y Abstractions se mantienen como dependencias a verificar; no se abren PR vacíos ni se atribuyen cambios productivos a este refinamiento. SQL de instalación de fases posteriores no se aplica.

## Context Reference

Contexto regenerado: openspec/context/multi-repo-context.md. Reglas: openspec/context/OPSXJ_BACKEND_RULES.md, Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md, REGLA-LEGIBILIDAD-METODOS.md y REGLA-DIAGNOSTICO-ERRORES-API.md. Las normas del coordinador se enlazarán explícitamente en los repos hermanos.

[Refinamiento y decisión pendiente](refinement.md), [documentación propia](../../../../Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/README.md).
