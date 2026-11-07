# Contexto documental de Radicación — prompts coordinados

Fecha: 2026-11-05. Estado: prompt backend publicado en [SCRUM-490](https://contasoftcompany.atlassian.net/browse/SCRUM-490), proyecto DocuAchiCore, sprint CORRECION-RADICACION (1892). El prompt React todavía no se ha publicado. Estos documentos son prompts; no acreditan implementación ni ejecución de sus pruebas futuras.

Se separa por responsabilidad de implementación, manteniendo un solo contrato para las tres entradas al workbench:

1. [BE-01 — Contexto canónico en alta, toma y estado activo](01-BE-contexto-canonico-tres-entradas.md).
2. [FE-01 — Consumo del contexto y separación de identificadores](02-FE-consumo-contexto-canonico.md).

El backend debe entregar primero una muestra HTTP serializada y el contrato final; React coordina su integración con esa entrega. No se crean tres soluciones independientes para endpoints que comparten el contexto. Puede organizarse como un SCRUM nuevo con tareas backend/frontend; no se amplía SCRUM-487 automáticamente.

Publicación backend mediante opsxj:jira-batch, plan 38814d26-c760-4234-b0a3-d715b5c21ae8. apply confirmó SCRUM-490 y verify devolvió ok=true sin diferencias. El cuerpo del prompt conserva su texto revisado previo a la asignación; este índice registra el ticket definitivo. La implementación futura debe documentarse en su carpeta propia SCRUM-490 y enlazar estos antecedentes.

La [revisión textual local](Revision/README.md) registra PASS para backend y las limitaciones del control sobre el prompt React. No acredita pruebas de implementación.

## Hechos comprobados durante la exploración

- Radicado 2600466700130: estado 302 activo, tarea 1116 y trámite 298 FACTURA CONTRATACION SERVICIO en DA. Son referencias de lectura, no fixtures autorizados para mutar.
- GET estado-activo respondió HTTP 200, nombre de factura y ContextoDocumental.IdTipoTramite=1, dirección RADICACION ENTRANTE.
- Tipologías V2 respondió HTTP 200 con 15 opciones para 298, dos para 1 y ocho de TUTELAS para 3. No se capturó la petición del navegador que mostró TUTELAS: no se atribuye ese síntoma exacto a un valor observado en Network.
- Estado activo obtiene su ID documental desde tde.tipo_tramite; tomar pendiente repite ese mapeo y no asigna TipoPlantillaTramite.
- El alta devuelve identificadores y metadata, sin un contexto documental tipado completo; React puede completar mediante estado-activo.
- React interpreta idTipoTramite como ID positivo del trámite, pero mezcla algunos respaldos con tipoPlantillaId y prioriza raíz/metadata/contexto. La carga guarda la tipología elegida, no el ID del trámite como tipo de documento.

La clasificación tipo_doc_entrante.tipo_tramite=1 debe conservarse para sus reglas propias. El ID 298 es la clave concreta del trámite. Plantilla 67, dirección 1 y tipología 44 son dominios distintos.

## Normas y entrega futura

Aplicar [AGENTS](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) según el alcance de cada prompt. Las instrucciones del coordinador no se heredan automáticamente en los repositorios hermanos.

Al asignar el SCRUM real, crear su carpeta técnica propia dentro de Docs/Radicacion/Tramite/Core y enlazar esta exploración y los antecedentes SCRUM-319,409,485,487. No inventar un número de ticket, publicar, mergear ni modificar Jira durante la preparación de estos prompts.
