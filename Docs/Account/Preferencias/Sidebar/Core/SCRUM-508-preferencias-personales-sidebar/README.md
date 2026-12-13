# SCRUM-508 — Preferencias personales del sidebar

Estado: refinamiento de arquitectura y planificación; implementación pendiente. Esta carpeta pertenece exclusivamente a SCRUM-508 y no acumula cambios en el antecedente de Swagger ni en SCRUM-506.

## Fuentes y diseño

- [Exploración del 12 de diciembre](../../../../../Architecture/PreferenciasUsuario/Exploracion/2026-12-12-sidebar/README.md).
- [Único prompt de implementación publicado](../../../../../Architecture/PreferenciasUsuario/Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md), conservado sin modificar su hash.
- [Propuesta](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/proposal.md), [diseño](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/design.md), [especificación](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/specs/account-sidebar-preferences/spec.md) y [tareas](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/tasks.md).
- [Contexto local inicial](Evidencias/contexto-inicial-repos.json): ocho repositorios del catálogo; cambios ajenos conservados y dependencias de proyecto inspeccionadas. No contiene credenciales.

## Decisiones concretadas

Una tabla `ra_usuario_preferencia_sidebar`; dos operaciones GET/PUT `/api/account/me/preferencias/sidebar`; propietario canónico de Gestión; comparación de revisión antes de comparar contenido; bloqueo transaccional del propietario para cubrir primera creación; UTC con precisión persistida; normalización de autorización y binding limitada al componente.

El refinamiento define códigos propios 401/403 conservando la semántica de autenticación y acceso existente; 409 `SIDEBAR_PREFERENCE_CONFLICT` para cambio real en revisión máxima, sin overflow. Debe preservarse el manejador de autorización de tipologías ya registrado. Dos cambios en un mismo segundo pueden compartir fecha; la revisión resuelve el orden.

La secuencia de integración es DTOs → Models → Repository → Services → API → Core, acorde con ProjectReference. Core #813 requiere full_reconstruct final con siete SHA. El estado OpenSpec registra dependencias de desarrollo basadas en commits remotos verificados; no son prueba de que esas dependencias ya implementen sidebar.

## Evidencia y límites

Los dos puntos completados de tasks.md documentan solo contexto/contrato de este refinamiento. Los otros 40 corresponden a implementación, pruebas y cierre. No se han ejecutado aquí migraciones, escrituras de prueba, pruebas HTTP del nuevo componente ni validación de MySql.Data actual contra el servidor antiguo.

La disponibilidad de un entorno aislado y autorizado y la compatibilidad del conector son precondiciones de implementación. Los cuatro SVG ausentes del contrato original se conservan como limitación histórica en la exploración; su Mermaid está disponible. Los diagramas de implementación se elaborarán sobre símbolos reales.

La documentación completa —resumen, cambios, funciones, contratos API/frontend, pruebas, cuatro diagramas y contratos locales— se incorpora con la implementación y la evidencia correspondiente. Este README no declara cumplimiento runtime de ERR/LEG/DOC ni PASS documental semántico de una implementación inexistente.
