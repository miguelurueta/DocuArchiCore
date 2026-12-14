# Preferencias personales de usuario

Área arquitectónica para preferencias vinculadas al usuario canónico de Gestión y compartidas entre sus módulos.

## Exploraciones

- [Sidebar: exploración del 12 de diciembre de 2026](Exploracion/2026-12-12-sidebar/README.md): contrato, identidad, almacenamiento, concurrencia, hallazgos locales y decisiones de la conversación.

La exploración no acredita una implementación. Cuando se asigne un SCRUM para construir esta capacidad, su documentación técnica, contratos, pruebas y evidencias deben quedar en una carpeta propia identificada por ese SCRUM y enlazar este antecedente. No se atribuye este trabajo a SCRUM-506.

Prefijo aprobado: `ra_usuario_preferencia_`. Única tabla nueva del alcance inicial: `ra_usuario_preferencia_sidebar`.

## Prompt de implementación

- [BE-01 — Preferencias personales del sidebar](Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md): un único encargo backend con persistencia, identidad entre módulos, APIs, pruebas y documentación. Preparado para implementación; su existencia no acredita ejecución ni autoriza publicación.

Revisión textual: PASS, sin bloqueantes ni hallazgos mayores. Se conservan el [reporte](Prompts/Evidencias/BE-01-prompt-review.json) y la [revisión de alcance, fuentes y hash del prompt](Prompts/Evidencias/BE-01-revision.json). Ese resultado valida instrucciones, no el comportamiento de una implementación.

Publicado íntegramente en [SCRUM-508](https://contasoftcompany.atlassian.net/browse/SCRUM-508), sprint `PREFERENCIA-SIDEBAR` (1963), mediante `opsxj:jira-batch`. La [constancia de publicación](Prompts/Evidencias/BE-01-publicacion-jira.json) conserva la identidad del plan, el hash del prompt y el resultado de verificación. El encabezado del prompt preserva el estado previo a esa publicación para conservar los bytes enviados a Jira. La implementación del backend sigue pendiente.

La [suite del revisor de prompts](Prompts/Evidencias/BE-01-test-prompt-review.json) pasó en esta sesión. Los archivos Markdown y JSON de esta área usan finales LF para conservar hashes reproducibles en Git; el contrato de entrada y el prompt publicado ya tenían ese formato y mantienen sus bytes. Esta configuración local de atributos no altera el resto del repositorio.

La [unidad histórica de publicación del PR #812](Publicaciones/2026-12-12-prompt-sidebar/README.md) conserva su manifiesto y revisión fuera de los cambios OpenSpec activos. El refinamiento y la futura implementación de SCRUM-508 mantienen su propia unidad de validación y documentación técnica.
