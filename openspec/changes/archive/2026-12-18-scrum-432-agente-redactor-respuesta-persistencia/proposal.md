## Why

SCRUM-431 establece el contrato de contexto documental pero no dispone de una proyeccion persistida de asociaciones y referencias. SCRUM-432 habilita esa persistencia interna sin leer originales ni integrar anticipadamente OCR o el lector comun.

## What Changes

- Cinco modelos de fila y comandos internos en MiApp.Models.
- Repositorios de contexto, auditoria y checkpoint mediante IDapperCrudEngine + QueryOptions; sustitucion atomica de referencias, revision optimista e idempotencia por asociacion.
- Extension acotada del motor existente para borrar referencias con cancelacion y causa privada, que su borrado historico no conserva.
- SQL manual aplicado por el usuario, contrastado con MySQL 5.1.37. Pruebas sobre ese esquema sin DDL del agente, entradas/salidas y tablas reales.
- Documentacion propia en Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-432-persistencia-contexto-documental-solicitud; referencia a SCRUM-431 conservada.

## Capabilities

### New Capabilities
- jira-scrum-432: Proyeccion transaccional de contexto documental con referencias comunes.
- sql-contexto-solicitud: Instalacion manual y verificacion real del esquema.

### Modified Capabilities
- None. El endpoint de SCRUM-431 conserva contrato y proveedor parcial.

## Impact

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-432

Repos y dependencias: openspec/context/multi-repo-context.md. Normas: openspec/context/OPSXJ_BACKEND_RULES.md; Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md; Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. CI remoto obligatorio en Models/Repository/Core con reconstruccion final. No Controller, DTO HTTP ni proceso de OCR nuevo. La autorizacion de pertenencia y existencia de los resultados compartidos corresponde al indexador/nucleo dependiente y no se certifica con una prueba de almacenamiento de referencias.
