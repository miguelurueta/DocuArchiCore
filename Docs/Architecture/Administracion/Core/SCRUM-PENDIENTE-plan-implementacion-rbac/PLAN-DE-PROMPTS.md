# Plan de implementación RBAC — tres prompts

Estado: instrucciones propuestas, APIs pendientes de implementación/aceptación. Ejecutar los tres archivos en este orden. La exploración es una referencia; formalización, pruebas y documentación están integradas en las entregas.

| Orden | Archivo que se ejecuta | Alcance | APIs propuestas | Jira |
|---:|---|---|---:|---|
| 1 | [PROMPT-01-BASE-Y-CONSULTAS-RBAC.md](PROMPT-01-BASE-Y-CONSULTAS-RBAC.md) | Base segura, ocho consultas y auditoría | 8 | [SCRUM-504](https://contasoftcompany.atlassian.net/browse/SCRUM-504) |
| 2 | [PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md](PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md) | Crear/editar/activar/desactivar perfiles y asignar/revocar usuarios | 6 | [SCRUM-505](https://contasoftcompany.atlassian.net/browse/SCRUM-505) |
| 3 | [PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md](PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md) | Asignar/reactivar y revocar permisos del perfil | 2 | [SCRUM-506](https://contasoftcompany.atlassian.net/browse/SCRUM-506) |

Publicados en el proyecto **DocuAchiCore (`SCRUM`)**, sprint **ADMINISTRACION-RBAC-PERFILES (1962)**. El frontend complementario FE-02 del repositorio React está en [SCRUM-507](https://contasoftcompany.atlassian.net/browse/SCRUM-507) y depende de las tres entregas backend; no agrega otra entrega backend a esta tabla. La creación de tickets no acredita implementación.

Las reglas comunes completas se publicaron como anexo de SCRUM-504 y son obligatorias para las entregas siguientes. El texto React se compactó editorialmente para el límite de descripción, conservando alcance y obligaciones. La clave real de su implementación es SCRUM-507 en el espacio solicitado; no crear un segundo ticket por el prefijo histórico SCRUMCORE. [Fuentes, revisión, copias congeladas y verificación de publicación](evidencias/publicacion-jira.json).

**Cobertura:** 8 + 6 + 2 = **16 endpoints candidatos**, cada uno asignado una sola vez. El primer prompt prepara el soporte y las consultas; el segundo incorpora la gestión de perfiles/usuarios; BE-04 conserva las dos operaciones permiso–perfil.

## Diferencia frente a los cuatro documentos de la base

Los cuatro documentos se conservan en [Referencias-Base-RBAC](../Referencias-Base-RBAC/README.md); no son pasos adicionales:

| Documento anterior | Responsabilidad | Uso actual |
|---|---|---|
| [BE-01 — Persistencia](../Referencias-Base-RBAC/REFERENCIA-BE-01-PERSISTENCIA-RBAC.md) | Tablas, lectores y resolución interna RBAC. | Reutilizar la base; el nuevo 01 añade gestión y consultas HTTP. |
| [BE-02 — Claims](../Referencias-Base-RBAC/REFERENCIA-BE-02-PERMISOS-Y-CLAIMS.md) | Permisos efectivos en el login/JWT. | Preservar integración; el nuevo 02 administra perfiles y sus usuarios. |
| [BE-03 — Menú](../Referencias-Base-RBAC/REFERENCIA-BE-03-MENU-DECLARATIVO.md) | Visibilidad declarativa del menú. | Preservar comportamiento y contrato; no repetir implementación. |
| [QA-01 — Integración](../Referencias-Base-RBAC/REFERENCIA-QA-01-PRUEBAS-INTEGRALES.md) | Criterios de validación de la base. | Incorporar regresiones aplicables a las entregas; no dar pruebas por aprobadas. |

La numeración anterior pertenece a la construcción de la base. La actual pertenece
a su ampliación administrativa. Los criterios que no tengan evidencia vigente siguen
pendientes de verificación; la clasificación documental no certifica implementación.

## Referencias

- [Exploración realizada](EXPLORACION-EXHAUSTIVA-RBAC.md).
- [Contexto vigente](CONTEXTO-MULTIREPO-RBAC.md).
- [Inventario de rutas y alcance](README.md).
- [Trazabilidad de la consolidación](evidencias/consolidacion-prompts.json).
- [Revisión textual vigente](evidencias/prompt-review.json): suite `opsxj:test-prompt-review` y revisión de cada prompt junto con sus reglas comunes obligatorias. El CLI no resuelve enlaces; el reporte identifica los textos ensamblados y sus hashes. No acredita implementación ni ejecución de APIs.

Solo los tres archivos de la tabla son prompts de ejecución. Las reglas transversales están en [REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md). Las versiones anteriores se retiraron como Markdown y quedaron en un [único ZIP histórico](evidencias/HISTORICO-RBAC.zip), con [índice de rutas/hashes](evidencias/depuracion-solapamientos.json). La cobertura y las pruebas se conservan; BE-04 consume la base del prompt 01 y no vuelve a construirla.
