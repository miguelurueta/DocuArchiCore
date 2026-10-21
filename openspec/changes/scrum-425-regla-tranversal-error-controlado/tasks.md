## 1. Alcance y norma
- [x] 1.1 [S] Confirmar alcance exclusivo Core. Área: proposal/design/sync. Origen: D-01, RQ-01. Verificación: sin cambios de negocio ni instrucciones globales.
- [x] 1.2 [S] Publicar fuente única y enlaces. Área: AGENTS.md, Docs/Architecture/Core, OPSXJ_BACKEND_RULES. Origen: D-01, RQ-01. Verificación: ocho requisitos y cobertura de hermanos documentada.

## 2. Revisor
- [x] 2.1 [M] Clasificar alcance y normalizar texto. Área: opsxj.ps1. Origen: D-02, RQ-02. Verificación: nuevas/existentes, incidental, ambigüedad y contradicción cubiertas.
- [x] 2.2 [M] Evaluar requisitos y compatibilidad. Área: Test-ApiErrorPromptRequirements/Test-PromptReview. Origen: D-03/D-04, RQ-03/RQ-04. Verificación: omisiones individuales, alternativas, negaciones y detalle crudo.
- [x] 2.3 [S] Verificar reportes y exit codes. Área: test-opsxj-prompt-review.ps1. Origen: D-05, RQ-05. Verificación: 0/1/2, MAJOR sin fallo y sanitización sin duplicados.

## 3. Evidencia
- [x] 3.1 [M] Completar regresión y sintaxis. Área: tests Tools/jira-open. Origen: D-05, RQ-03/RQ-05. Verificación: tests locales aprobados sin red.
- [x] 3.2 [S] Revisar PROMPT-16 sin modificarlo. Área: reporte local. Origen: D-06, RQ-06. Verificación: PASS textual 0 BLOCKER/MAJOR, sin atribuir corrección runtime.
- [x] 3.3 [M] Documentar funciones, contratos, diagramas y límites. Área: Docs/Architecture/Opsxj/Core/SCRUM-425-regla-tranversal-error-controlado. Origen: D-06, RQ-06. Verificación: enlaces y evidencia reproducible.
- [x] 3.4 [S] Revisar diff y registrar arquitectura. Área: expediente SCRUM-425. Origen: D-01/D-05, RQ-01/RQ-05. Verificación: alcance Core y pruebas aprobadas.
- [ ] 3.5 [S] Publicar con gates vigentes. Área: PR Core #712. Origen: D-05, RQ-05. Verificación: revisión y CI ligados a commits; las pruebas no publican. <!-- opsxj:post-publish -->

## 4. Construccion de APIs y evidencia
- [x] 4.1 [M] Extender instrucciones, plantilla y generación OpenSpec a implementación y evidencia ERR-01..08. Origen: D-07/RQ-07. Verificar tareas generadas y norma.
- [x] 4.2 [M] Integrar validación de evidencia en gate arquitectónico existente. Origen: D-07/RQ-07. Verificar requisitos, hashes, pruebas y alcance no API justificado.
- [x] 4.3 [M] Ejecutar regresión local del gate, generación y revisor; documentar límites y evidencia. Origen: D-07/RQ-07.
