## Context

La generación documental ya existe. Ver proposal.md. `docs-review` controla secciones y archivos; Tools/documentation-tests tiene parser Mermaid y pruebas específicas. SCRUM-472 ya contrasta inventario con símbolos semánticos. El flujo nuevo debe cerrar localmente sin alterar CI.

## Decisions

### D-01 Alcance explícito y política compatible

`orchestrate:new` añade tarea y marcador `documentation-local-policy: v1`; no sobrescribe artefactos refinados. Antes de publish, el gate arquitectónico requiere `local-documentation.json` del cambio con `scopes` (rutas relativas de documentación) o exclusión no aplicable justificada únicamente para tooling/contexto sin cambios C# productivos. Repositorios y checkouts se obtienen del impacto/ramas/worktrees existentes, sin mutarlos. Cambios anteriores optan al marcador. Modos arquitectónicos existentes se conservan. La generación inicia el trabajo; la validación fuerte ocurre al cierre.

### D-02 Contrato local e inventario independiente

Cada carpeta revisada conserva su estructura y aporta `documentation-local.json`: repositorios, directorios/archivos C# incluidos, exclusiones con motivo, referencias de compilación locales, documentos, inventario, casos de uso y diagramas requeridos. `diagram-contract.json` describe símbolos/relaciones/nodos/llamadas documentados. El inventario del código se obtiene independientemente del contrato, incluyendo interfaces, implementaciones, constructores, métodos privados, funciones locales, propiedades y campos. Si falta un archivo/miembro esperado o aparece uno sin inventariar, falla. La completitud solo corresponde al alcance explícito. No se reescribe documentación automáticamente.

### D-03 Roslyn local y contratos

Utilidad .NET 10 independiente con Roslyn del SDK, sin paquetes nuevos. Reutiliza el enfoque semántico SCRUM-472. Lee fuentes y referencias explícitas locales; no compila proyectos de aplicación, ejecuta servicios ni restaura repos hermanos. Rechaza tipos no resueltos y variantes de preprocesador deshabilitadas, sin fingir firmas. Identidad por repositorio, propietario completo y firma de tipos completos para distinguir sobrecargas; presentación con parámetros, genéricos, nullabilidad, ref/out y retorno. Atributos/propiedades/interfaz/dependencias forman parte del contrato. Endpoints con atributos HTTP incorporan verbo, ruta y autorización declarada; configuración global y validaciones de negocio necesitan revisión explícita, no se deducen de nullabilidad. Las fuentes de contexto se separan del alcance documentado.

### D-04 Mermaid e inventario documental

Reutilizar validate-diagrams.mjs para sintaxis y clasificación. El control local añade lista independiente de diagramas obligatorios (cuatro canónicos más adicionales), validación de relaciones contra símbolos y justificación de actores `external_`/conceptos `concept_`; los `code_` siempre resuelven al código. Solo Mermaid del subconjunto existente está soportado en v1; otro formato falla con diagnóstico, no se declara validado. Inventario tabular debe contener todos los símbolos/firma/parametros/retornos con descripción y dependencias; DTOs incluyen propiedades y atributos. Casos de uso definidos con actores, precondiciones, principal, alternativas, errores, resultados y símbolos reales, con vínculo al documento. Los endpoints del alcance deben estar asociados a casos de uso. No se inventan casos por inferencia.

### D-05 Evidencia local y rendimiento

Node ejecuta fuentes semánticas y Mermaid solo para el alcance solicitado. Hashes abarcan contrato, configuración, documentos, fuentes incluidas/contexto, referencias y versión de validadores. Reporte ignorado local con resultados, hashes, HEADs, comando y pendientes. Reutilizar únicamente PASS con el mismo fingerprint; cambios de código/documentos/contrato/validador invalidan. Verificar fingerprint después de validar para detectar edición concurrente. Exportar inventario es generación de candidato, no PASS. No agregar jobs ni nuevos validadores a scripts predeterminados usados por CI.

### D-06 Pruebas y documentación propia

Pruebas locales aisladas con código C# y Mermaid reales, casos negativos y caché. Probar gate y CLI sin mutaciones remotas. Carpeta propia SCRUM-PENDIENTE-Validacion-Documental-Local enlaza antecedentes y registra límites, comandos/resultados. LEG-01..08 aplica como guía del nuevo código; herramientas están fuera del inventario productivo. ERR-01..08 no aplican: sin APIs nuevas ni cambios de contrato de errores.

## Risks / Trade-offs

- Correspondencia estructural no prueba comportamiento ni totalidad de casos de uso: revisión semántica explícita con pendientes; pendientes impiden declarar PASS completo.
- Referencias locales ausentes: diagnóstico bloqueante, sin instalar ni reconstruir automáticamente.
- Exclusiones pueden reducir cobertura: motivos y alcance visibles en reporte; no afirmar cobertura del repositorio entero.
- Políticas globales de autorización y validadores externos no se infieren: documentación y revisión deben identificar su fuente y limitación.

## Migration Plan

Solo cambios nuevos adoptan automáticamente el control. Cambios históricos se validan explícitamente agregando alcance/contratos, preservando sus rutas. CI permanece intacta. Reversión de tooling/norma elimina la nueva exigencia sin cambiar aplicación ni datos.
