## Context

Ver motivación en proposal.md. `Write-ChangeArtifacts` construye sus propios textos y preserva archivos existentes. El control arquitectónico comprueba evidencia y HEAD, pero no nombres ni XML de métodos. La implementación permanece en el coordinador.

## Context Reference

- `openspec/context/OPSXJ_BACKEND_RULES.md`: reglas heredadas del backend; solo se amplía legibilidad.
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`: revisión previa, se complementa sin migrar componentes históricos.
- `Tools/jira-open/README.md`: operación existente del flujo.

## Goals / Non-Goals

Exigir nombres descriptivos en español y XML útil sobre miembros afectados. No renombrar APIs, contratos ni métodos de aplicación existentes durante este cambio. No certificar calidad semántica mediante expresiones regulares. No cambiar el contrato de errores HTTP.

## Decisions

### D-01 — Norma central y alcance incremental

Crear `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` y enlazarla en AGENTS, contexto, estándar de revisión y artefactos. Métodos de producción C# públicos/privados, interfaces y constructores explícitos/primarios nuevos o modificados. Los miembros intactos del mismo archivo no generan deuda obligatoria. Excluir pruebas, tooling y archivos generados por rutas documentadas; mostrar exclusiones en el reporte. Los constructores conservan el nombre del tipo.

### D-02 — Análisis sintáctico y revisión semántica separada

Una utilidad .NET usa Roslyn suministrado por el SDK, sin paquetes nuevos de terceros. Recibe repositorios/base Git y compara miembros completos por identidad sintáctica y texto, incluyendo comentarios. Valida XML bien formado, summary no vacío, parámetros exactos/no vacíos, returns según firma y Async. Detecta nombres genéricos conocidos. El idioma, intención, errores/efectos reales y calidad de las explicaciones se revisan por miembro. Las excepciones de nombres impuestos requieren tipo y justificación; no dispensan XML. No se resuelven semánticamente interfaces externas con el parser sintáctico.

El proyecto coordinador excluye explícitamente la utilidad anidada de Compile, Content, None y EmbeddedResource; los glob del SDK Web no deben incorporar su Program.cs ni sus artefactos. Se verifica por evaluación MSBuild sin compilar repos hermanos.

### D-03 — Evidencia ligada al código actual

Inventario JSON con identificador estable por ruta/tipo/firma y SHA256 del miembro. La revisión registra reviewedBy, reviewedAtUtc y miembros aprobados con el mismo hash y explicación. Cada repositorio se analiza desde merge-base con la rama base configurada hasta el árbol de trabajo, incluyendo archivos sin seguimiento. Reanalizar antes de publish evita aceptar reportes antiguos u omisiones. Fallar si faltan repositorios, base, SDK, XML o aceptación semántica; no emitir PASS por compilación.

### D-04 — Adopción compatible en OPSXJ

Los artefactos nuevos llevan `code-readability-policy: v1`. La generación sigue sin sobrescribir artefactos existentes. El gate activa la comprobación para cambios con ese marcador; mantiene los modos required/advisory/off del control arquitectónico. Los cambios anteriores pueden adoptarla explícitamente. Los repositorios se obtienen del impacto y se leen en el checkout de la rama del cambio o su worktree administrado, sin preparar ni mutar checkouts. No se modifica la sintaxis de `orchestrate:new`.

### D-05 — Pruebas y trazabilidad

Pruebas aisladas con Git real y fuentes C# de ejemplo: selección por miembro, XML inválido/vacío, sobrecargas, constructores, interfaces, Async, exclusiones y evidencia ausente/obsoleta/excepción. Prueba del generador e idempotencia y regresión del gate. Evidencia de comandos reales en la carpeta del cambio hasta recibir SCRUM para la carpeta técnica exigida.

### D-06 — Revisión textual de prompts

Clasificar aplicabilidad por objetivo/alcance e indicios C#/.NET o componentes backend, excluyendo referencias, ejemplos y bloques de código. No exigir LEG a documentación, frontend o tooling sin funciones C# productivas; señalar alcance ambiguo o contradictorio con MAJOR. Para alcance aplicable exigir instrucciones positivas: norma, nombres en español con verbo/objeto, cobertura nuevas/modificadas sin migración histórica y Async, XML útil con summary/param/returns e interfaces/constructores, excepciones justificadas de nombre y revisión semántica por miembro/hash. Omisiones producen BLOCKER. Una referencia aislada, palabras clave, negación u obligatoriedad opcional no equivalen a instrucciones. Reutilizar normalización existente y formato de hallazgos, sin modificar esquema JSON ni contrato de salida (MAJOR conserva exit 0; BLOCKER exit 1). Pruebas focales AST y CLI ejecutadas desde opsxj:test-prompt-review. No cambia ERR-01..08 ni el validador Roslyn.

## Risks / Trade-offs

- El parser no prueba significado español → revisión semántica explícita por miembro, nunca aprobación automática del idioma.
- SDK o base no disponibles → diagnóstico accionable, sin descargar dependencias automáticamente ni hacer fetch.
- Código bajo directivas condicionales → bloquear archivos afectados con texto deshabilitado hasta revisión/configuración explícita, sin omitir código silenciosamente.
- Coste del SDK al publicar → ejecutar solo para cambios que adoptan la política; pruebas aisladas verifican comportamiento previo.

## Migration Plan

Desplegar norma, generador y validador juntos. Cambios activos conservan artefactos. Para adoptar en uno existente, agregar marcador y tareas conscientemente. Reversión: revertir los archivos de esta implementación; no modificar métodos de aplicación ni datos.

## Open Questions

Identificador SCRUM pendiente de respuesta del usuario; afecta ubicación final de documentación, no comportamiento del validador.
