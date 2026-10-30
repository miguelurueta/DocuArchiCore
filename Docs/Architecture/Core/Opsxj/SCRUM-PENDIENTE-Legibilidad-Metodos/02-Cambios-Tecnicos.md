# Implementación y operación

`Write-ChangeArtifacts` incluye norma, tareas, escenarios y traspasos. El diseño nuevo declara `code-readability-policy: v1`. La escritura sigue siendo únicamente para artefactos ausentes, preservando refinamientos de reejecuciones.

`Tools/jira-open/code-readability` es una utilidad .NET 10 con Roslyn del SDK, sin NuGet adicional. Obtiene archivos desde merge-base de baseRef con HEAD hasta el árbol de trabajo, incluidos sin seguimiento. Compara miembros completos por firma y texto normalizado LF. Informa id, hash, línea, exclusiones y diagnósticos sin imprimir cuerpos del código. Constructor primario se compara por cabecera, sin incorporar métodos hijos.

`DocuArchiCore.csproj` excluye la utilidad de Compile, Content, None y EmbeddedResource. La evaluación MSBuild verifica que el host no compile ni publique el Program.cs y las dependencias de la herramienta anidada.

`code-readability-review.ps1` compila la utilidad y emite JSON. Inventario no requiere aceptación semántica, aunque informa incumplimientos estructurales. `-Verify` exige aprobación única por id/hash, explicación y revisor/fecha válidos. El idioma y correspondencia con comportamiento son responsabilidad de quien revisa. Una excepción vigente permite nombre impuesto por framework/dependencia/contrato compatible y conserva exigencias XML.

`Test-LegibilidadCodigoImplementado` se integra en el gate arquitectónico antes de publicar. Obtiene repositorios de implementación del impacto y usa el checkout de la rama o su worktree administrado, sin crear worktrees ni cambiar ramas. Determina baseRef desde la rama configurada y referencias locales; no hace fetch. No acepta un listado de repositorios elegido por la evidencia para omitir alguno. Si no hay archivos productivos C# afectados, no requiere SDK ni revisión vacía. El gate mantiene required/advisory/off.

La norma incluye límites del inventario v1 y exclusiones explícitas. No analiza semánticamente interfaces externas ni certifica significado español. Archivos afectados con texto deshabilitado por preprocesador generan hallazgo para evitar omisiones. Las pruebas funcionales y de contratos siguen siendo controles separados.

Despliegue: entregar juntos norma, generador, utilidad, script y pruebas. Reversión: revertir únicamente esos cambios. Para adoptar en cambios previos, agregar marcador y tareas/evidencia después de revisar alcance. La documentación del antecedente SCRUM-275 permanece como referencia histórica.

## Extensión del control textual RQ-06

`Obtener-AlcanceLegibilidadPrompt` reutiliza la normalización existente y decide aplicabilidad por objetivo/alcance. Elimina bloques de código antes de normalizar Markdown y descarta secciones de referencias/ejemplos con sus subsecciones. Reconoce acciones sobre funciones, métodos, constructores y componentes backend con contexto C#/.NET; documentación, frontend y tooling sin producción quedan fuera. Alcance insuficiente o contradictorio exige revisión manual con MAJOR.

`Test-RequisitosLegibilidadPrompt` emite seis códigos BLOCKER: norma, nombres, alcance incremental/Async, XML, excepciones de nombre y evidencia semántica. Solo considera instrucciones obligatorias; palabras clave, enlace aislado, negaciones y obligatoriedad opcional no acreditan cumplimiento. Conserva estructura JSON y contrato de salida de prompt-review: BLOCKER exit 1, MAJOR exit 0.

La suite `opsxj:test-prompt-review` incorpora `test-legibilidad-prompt-review.ps1` y el bloque de ejemplo `fixtures/prompt-review/legibilidad-compliant.md`. No altera el contrato de errores API, las pruebas ERR ni el análisis Roslyn. Las reglas textuales detectan omisiones conocidas; no sustituyen revisión semántica del prompt o del código.
