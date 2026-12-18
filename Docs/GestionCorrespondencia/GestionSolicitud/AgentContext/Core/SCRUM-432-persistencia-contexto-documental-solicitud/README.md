# SCRUM-432 — Persistencia del contexto documental de solicitud

Implementacion interna en Models y Repository: cinco tablas, proyeccion atomica de asociaciones y referencias, auditoria, revision optimista, idempotencia y checkpoint. Antecedente: [SCRUM-431](../SCRUM-431-base-contratos-contexto-documental/README.md). Su API conserva contrato y proveedor parcial; indexador, lector y OCR son fases dependientes.

- [Resumen](01-Resumen.md), [cambios tecnicos](03-Cambios-Tecnicos.md) y [funciones con rutas](04-Funciones-Resumen.md).
- [Flujo tecnico TXT](Diagramas/Flujo-Tecnico-Operacion.txt) y [visor de 17 diagramas](Diagramas/Visor.html), con atributos/operaciones, SVG/PNG y zoom.
- [Contrato interno y errores](05-Contratos-Api.md), [frontend](06-Documento-Tecnico-Frontend.md), [pruebas](07-Pruebas.md), [riesgos](09-Riesgos-Y-Compatibilidad.md).

El usuario aplico el SQL. Se verificaron con SELECT cinco InnoDB, 100 columnas, 22 indices y dos FK en docuarchi/MySQL 5.1.37-community. Las tablas estaban vacias en esa comprobacion inicial: [entradas](Evidencias/Sql/Verificacion-Aplicacion/entradas-consultas.json), [salidas](Evidencias/Sql/Verificacion-Aplicacion/salidas-esquema.json), [comparacion](Evidencias/Sql/Verificacion-Aplicacion/resultado.json). Esa comprobacion no demuestra el estado previo a la aplicacion ni ejecuta DDL.

Despues se ejecutaron escrituras reales de repositorio sobre un scope propio con un documento existente de CORRESPO y referencias fixture expresas. [21 pasos aprobados con entradas, salidas y tablas](Evidencias/E2E-Persistencia/20261218T204101Z/entradas-salidas-tablas.json): idempotencia, versionado, auditoria, rollback, cursor, concurrencia y desvinculacion. No acredita emision de resultados OCR ni lector preparado. El [runner versionado](../../../../../../Tools/e2e-agent/run-scrum432-persistencia-real.ps1) se comprobo tambien en una segunda ejecucion independiente: [resultado](Evidencias/E2E-Persistencia/20261218T211010Z/resultado.json). Se conservan ambos scopes, sin modificar tablas fuente.

Pruebas locales: 21 focales y 77 regresiones de SCRUM-431 aprobadas, builds sin errores. El resultado remoto y la publicacion se registran por separado; no se deducen del PASS local.

## SQL y orden manual

| Orden | Archivo | Uso |
|---|---|---|
| 1 | [001-inventario-esquema-contexto-solicitud.sql](Sql/001-inventario-esquema-contexto-solicitud.sql) | SELECT de estructura y conteos; no ejecuta DDL |
| 2 | [002-crear-tablas-contexto-solicitud.sql](Sql/002-crear-tablas-contexto-solicitud.sql) | Solo instalacion nueva con las cinco tablas ausentes; lo aplica el usuario |

CREATE IF NOT EXISTS no migra ni compara estructuras. El cuerpo DDL conserva la [propuesta compartida](../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql). No existe rollback destructivo ni cambios de tablas fuente. id_solicitud nullable es referencia interna legacy y no reemplaza IdRespuestaRadicado opcional del contrato publico.

La [revision estatica inicial](Evidencias/Sql/revision-estatica.json) conserva el estado de preparacion previo; no es prueba de motor. La [revision de calidad](Evidencias/Revision-Calidad-Documental.md) explica el alcance de codigo/diagramas. Los controles locales no certifican todas las integraciones futuras ni sustituyen CI remota.
