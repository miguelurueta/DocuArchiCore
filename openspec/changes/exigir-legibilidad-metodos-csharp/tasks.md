## 1. Norma e instrucciones

- [x] 1.1 [S] Definir la norma central de legibilidad y enlazarla desde el contexto y revisión. Área/archivos: AGENTS.md, openspec/config.yaml, openspec/context/OPSXJ_BACKEND_RULES.md, Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md y Skills/backend-architecture-review-skill-draft.md. Origen: D-01, RQ-01, RQ-04. Verificación: referencias y excepciones coherentes con alcance incremental.
- [x] 1.2 [M] Transportar la norma en artefactos y traspasos generados sin sobrescritura. Área/archivos: Tools/jira-open/opsxj.ps1 Write-ChangeArtifacts. Origen: D-04, RQ-01. Verificación: prueba de generación y reejecución preservando refinamientos.

## 2. Validación del código

- [x] 2.1 [M] Inventariar miembros C# afectados con Roslyn y comparación Git. Área/archivos: Tools/jira-open/code-readability y DocuArchiCore.csproj (aislamiento del host). Origen: D-02, D-03, RQ-02, RQ-05. Verificación: casos de miembros intactos, sobrecargas, interfaces, constructores y exclusiones.
- [x] 2.2 [M] Validar XML, nombres genéricos, Async y aceptación semántica por hash. Área/archivos: Tools/jira-open/code-readability. Origen: D-02, D-03, RQ-03, RQ-04. Verificación: fuentes correctas e inválidas y revisión ausente/obsoleta/excepciones.
- [x] 2.3 [M] Integrar la comprobación antes de publish para cambios que adoptan la política. Área/archivos: Tools/jira-open/opsxj.ps1, code-readability-review.ps1, package.json. Origen: D-04, RQ-05. Verificación: gate bloquea código sin evidencia y conserva controles de cambios anteriores.

## 3. Pruebas y evidencia

- [x] 3.1 [M] Ejecutar regresiones del generador, validador y gate en repositorios aislados. Área/archivos: Tools/jira-open/test-code-readability.ps1 y tests OPSXJ afectados. Origen: D-05, RQ-01, RQ-02, RQ-03, RQ-04, RQ-05. Verificación: comandos reales con resultado aprobado sin llamadas a Jira/GitHub reales.
- [x] 3.2 [S] Documentar operación, compatibilidad y resultados por requisito. Área/archivos: Tools/jira-open/README.md, carpeta técnica propia SCRUM-PENDIENTE-Legibilidad-Metodos hasta asociar el identificador real y evidencia del cambio OpenSpec. Origen: D-05, RQ-01, RQ-05. Verificación: rutas, limitaciones, comandos y resultados trazables; openspec validate --strict aprobado.

## 4. Revisión textual de prompts

- [x] 4.1 [M] Incorporar aplicabilidad e instrucciones LEG a prompt-review. Área/archivos: Tools/jira-open/opsxj.ps1. Origen: D-06, RQ-06. Verificación: hallazgos accionables por omisión sin exigir reglas a referencias incidentales.
- [x] 4.2 [M] Ejecutar casos focales AST y CLI desde test-prompt-review. Área/archivos: Tools/jira-open/test-legibilidad-prompt-review.ps1, test-opsxj-prompt-review.ps1 y fixtures/prompt-review. Origen: D-06, RQ-06. Verificación: prompts conformes/incompletos, negaciones, alcance, acentos y contrato de salida sin regresiones ERR.
- [x] 4.3 [S] Actualizar documentación y evidencia del mismo cambio. Área/archivos: Docs/Architecture/Core/Opsxj/SCRUM-PENDIENTE-Legibilidad-Metodos y README del tooling. Origen: D-06, RQ-06. Verificación: pruebas ejecutadas, hashes vigentes y openspec validate --strict aprobado.
