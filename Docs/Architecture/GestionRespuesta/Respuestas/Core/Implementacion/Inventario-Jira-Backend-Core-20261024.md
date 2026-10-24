# Inventario Jira — Gestión Respuesta Core Backend

Fecha: 2026-10-24. Publicación autorizada mediante opsxj:jira-batch (plan, apply y verify).

Sprint **1889 — GESTION-RESPUESTA-CORE-BE**, estado **future**, sin iniciar. Proyecto SCRUM (DocuArchiCore). Once tareas Por hacer, asignadas a Miguel Angel Urueta Miranda, etiquetas backend, gestion-respuesta y core, además de identidad técnica del publicador.

Excluido expresamente: 06A-BE-preparacion-formulario.md / SCRUM-472. No se modificó ese ticket. No se publicaron prompts React ni se agregaron vínculos Blocks; las dependencias documentales permanecen dentro de los prompts.

| Prompt fuente | Ticket | Plan | SHA256 fuente |
|---|---|---|---|
| [01-BE-contratos-estados-permisos.md](BackEnd/01-BE-contratos-estados-permisos.md) | [SCRUM-473](https://contasoftcompany.atlassian.net/browse/SCRUM-473) | 5687854a-fd81-419d-82ea-74859c372888 | B5DE55FCFE5C69FA83ED61598032BF787EE15FBB37782BB46F5ACF8D2AD0D867 |
| [02-BE-operacion-durable-formalizacion.md](BackEnd/02-BE-operacion-durable-formalizacion.md) | [SCRUM-474](https://contasoftcompany.atlassian.net/browse/SCRUM-474) | 50f4fbba-7ac5-43fb-a4fd-81f44ca66ed2 | EADEED157BF4E6A353CE8ABB06558D7EEB234A9229FC0711960460DB6AA86CC5 |
| [03-BE-configuracion-resolucion-expediente.md](BackEnd/03-BE-configuracion-resolucion-expediente.md) | [SCRUM-475](https://contasoftcompany.atlassian.net/browse/SCRUM-475) | 1c7b09e4-b076-4dd2-8009-a060f9a884cc | 8DA75DB3A9179EA6C1CF84456CF4B5713077E456BE7F39A45FDE98668FD8122F |
| [04-BE-incorporacion-documental-expediente.md](BackEnd/04-BE-incorporacion-documental-expediente.md) | [SCRUM-476](https://contasoftcompany.atlassian.net/browse/SCRUM-476) | 49c110d6-7350-416d-aa37-043ffd1c3b5c | 6A2D1C614D60351EA832084CCAB5520735F0CFC11067655AAAC21CDE4EC0A580 |
| [05-BE-documento-definitivo-firma.md](BackEnd/05-BE-documento-definitivo-firma.md) | [SCRUM-477](https://contasoftcompany.atlassian.net/browse/SCRUM-477) | ae31a855-6a0c-4686-b0b4-ea2672706146 | A21ECB69EEC948BB786BA17EAC4C3DDB2578ED18354C94DA080CD93DDBD3FDD1 |
| [06-BE-confirmacion-formalizacion.md](BackEnd/06-BE-confirmacion-formalizacion.md) | [SCRUM-478](https://contasoftcompany.atlassian.net/browse/SCRUM-478) | 9c76cfa7-43d6-471a-8171-b756fc139273 | 8A4546D05DEF9241160E340BD00D1FC44130654D193FFC73DF727A4B91E3F12D |
| [07-BE-centro-envio-despacho-fisico.md](BackEnd/07-BE-centro-envio-despacho-fisico.md) | [SCRUM-479](https://contasoftcompany.atlassian.net/browse/SCRUM-479) | 0d7c17bd-a633-4a26-9280-17b51ea1c3f8 | 304FC0FEA3F33DD33943E56A3EBB6239FA44CA4F6DC7DCF159AA2058326D2400 |
| [08-BE-seguimiento-devoluciones-redespacho.md](BackEnd/08-BE-seguimiento-devoluciones-redespacho.md) | [SCRUM-480](https://contasoftcompany.atlassian.net/browse/SCRUM-480) | 53526c4c-1739-40d3-a899-bf6c891124c2 | 8A7CEBEB82238E39A372B2C80D9BC9F8A8441214DE3AD771088AE07A9C59CC34 |
| [09-BE-cierre-autorizado-centro.md](BackEnd/09-BE-cierre-autorizado-centro.md) | [SCRUM-481](https://contasoftcompany.atlassian.net/browse/SCRUM-481) | 3edc59d9-46e6-4b04-a917-a0b5cdc65be3 | B37DBB223EECC9C5F1E817F833E8C0EEB2237A966446E89CBBB44F8F166ACA4B |
| [10-BE-batch-terminacion.md](BackEnd/10-BE-batch-terminacion.md) | [SCRUM-482](https://contasoftcompany.atlassian.net/browse/SCRUM-482) | 8a37679d-6a44-4dba-a9a2-ea634b9e242c | 347A8190959719F10854F8D87C4ADC13BC55F8C422763D2FC75497FB8B10A864 |
| [13-BE-verificacion-integrada-entrega.md](BackEnd/13-BE-verificacion-integrada-entrega.md) | [SCRUM-483](https://contasoftcompany.atlassian.net/browse/SCRUM-483) | c83aa4e5-e854-41f8-9eab-0a2052dcaaf1 | D5280D04943D61ED0B6EE63A36479C6AFF67FEC38EBBFD1D4D9FBC09D8BC0D7D |

## Verificación

Once ejecuciones verify sin diferencias, después de apply con lectura posterior. Consulta adicional verificó estado Por hacer, responsable y sprint futuro. Texto íntegro en bloques Markdown ADF; sin recortes. Evidencia local en .tmp/jira-core-final-verification.json y .tmp/jira-core-final-destinations.json. Planes/journals/mappings conservados en .opsxj/jira-batch para actualizar sin duplicar tickets.

## Corrección focal del comando

La primera planificación falló antes de escribir: Jira HTTP 400 para MANAGE_SPRINTS. El catálogo real GET /rest/api/3/permissions publicó MANAGE_SPRINTS_PERMISSION. Corregido jira-batch-repository.cjs para consultar y comprobar esa clave, sin omitir autorización. Añadida regresión en test-jira-batch.cjs: permiso concedido/denegado y preflight de solo lectura. Ejecutado node --test Tools/jira-open/test-jira-batch.cjs: 38 pruebas aprobadas, cero fallos. No se ejecutó CI ni workflow, ni commit/push. Esta corrección de tooling no construye una API ASP.NET; ERR-01..08 permanecen requisitos de implementación de los prompts publicados.
