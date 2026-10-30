# Código, alcance e integración

| Repo | Ruta | Responsabilidad |
|---|---|---|
| DocuArchiCore | Tools/documentation-tests/source-contract | Utilidad .NET 10 con Roslyn del SDK; exporta símbolos semánticos sin ejecutar aplicación. |
| DocuArchiCore | Tools/documentation-tests/validate-local.mjs | Descubre fuentes, contrasta contrato/tablas/casos, reutiliza Mermaid y registra caché por contenido. |
| DocuArchiCore | Tools/jira-open/documentation-local.ps1 | Resuelve repos/worktrees del cambio; exige política/alcance y cobertura de cambios productivos antes de publicar. |
| DocuArchiCore | Tools/jira-open/documentation-local-command.ps1 | CLI local con rutas relativas al coordinador y mapa opcional de checkouts. |
| DocuArchiCore | Tools/jira-open/opsxj.ps1 | Genera tarea/marcador, integra revisión local en docs-review y gate arquitectónico. |
| DocuArchiCore | DocuArchiCore.csproj | Excluye utilidad anidada del host: Compile/Content/None/EmbeddedResource. |

El scope contractual de ejemplo incluye un único archivo C# completo: Program.cs de source-contract. No se excluyen miembros de ese archivo. Las fuentes de contexto y referencias del ejemplo están vacías; los tipos de Roslyn y BCL se resuelven con dependencias de la propia utilidad. El reporte enumera rutas y hashes revisados.

La compilación semántica es independiente de los proyectos de aplicación. Solo se comprueba sintaxis de fuentes y resolución de tipos relevantes; no demuestra compilación funcional completa de proyectos ni validez de cada cuerpo. Inventaría tipos/interfaces, constructores, métodos públicos/privados, funciones locales, propiedades y campos declarados; no miembros sintetizados por el compilador. Identidades completas distinguen sobrecargas y tipos homónimos.

La tabla de propiedades distingue obligatoriedad declarada de validaciones funcionales. Endpoints de controladores con atributos compatibles se contrastan estáticamente; autorización global, validaciones y DTOs ocultos tras IActionResult requieren revisión explícita documentada. Minimal APIs y selectores no soportados generan error para evitar firmas/rutas inventadas. No hay endpoints en el alcance de este ejemplo.

La revisión de comportamiento se liga a sourceDigest (fuentes/contexto/referencias). Un cambio de cuerpo invalida esa revisión aunque conserve firma. La caché además cubre documentos, configuración, contrato, SDK y validadores. Las modificaciones concurrentes durante una ejecución impiden aprobar. El reporte se guarda fuera de la documentación y no se incorpora al fingerprint de sí mismo.

Los diagramas del ejemplo usan code_ para los tipos del inspector, external_ para el invocador CLI y concept_ para etapas/resultados agregados. Toda excepción de resolución tiene motivo en el contrato.

Publish exige la política solo cuando el diseño adopta documentation-local-policy: v1, conservando los modos required/advisory/off existentes. NotApplicable solo admite tooling/context sin cambios productivos ni documentación funcional de módulo. Una exclusión de fuentes tiene motivo y aparece en evidencia. No se agregan scripts nuevos a los comandos predeterminados de CI ni se cambian workflows.
