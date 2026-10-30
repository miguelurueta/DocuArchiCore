## 1. Contrato y símbolos

- [x] 1.1 [M] Implementar inventario semántico local reutilizando el enfoque Roslyn existente. Área/archivos: Tools/documentation-tests/source-contract y aislamiento en DocuArchiCore.csproj. Origen: D-02, D-03, RQ-01, RQ-02. Verificación: tipos, interfaces, constructores, privados, funciones locales, DTOs y sobrecargas correctos; tipos no resueltos fallan.
- [x] 1.2 [M] Implementar validación de contratos, tablas, casos de uso y diagramas. Área/archivos: Tools/documentation-tests/validate-local.mjs, reutilización de validate-diagrams.mjs sin cambiar CI. Origen: D-02, D-04, RQ-01, RQ-02, RQ-03, RQ-06. Verificación: omisiones y discrepancias indican archivo/símbolo/motivo.

## 2. Evidencia y cierre

- [x] 2.1 [M] Registrar reporte local y caché ligada a todas las entradas. Área/archivos: validate-local.mjs y script local. Origen: D-05, RQ-04. Verificación: PASS vigente se reutiliza; editar fuentes, documentos o contrato invalida; pendientes no pasan.
- [x] 2.2 [M] Integrar comando, docs-review y control previo a publicación. Área/archivos: Tools/jira-open/opsxj.ps1, package.json y documentación de operación. Origen: D-01, RQ-05. Verificación: contrato faltante/incorrecto bloquea en required y cambios anteriores conservan comportamiento.
- [x] 2.3 [S] Añadir tarea/marcador de cierre a generación sin sobrescribir refinamientos. Área/archivos: Write-ChangeArtifacts y prueba de generación. Origen: D-01, RQ-05. Verificación: artefactos nuevos incluyen tarea local sin ordenar cambios a CI.

## 3. Pruebas y documentación

- [x] 3.1 [M] Ejecutar pruebas locales focales con casos correctos y negativos. Área/archivos: Tools/documentation-tests/test-local.mjs y pruebas de gate. Origen: D-06, RQ-01, RQ-02, RQ-03, RQ-04, RQ-05, RQ-06. Verificación: Mermaid/Roslyn reales y prueba de caché, sin servicios externos ni cambios en workflows.
- [x] 3.2 [S] Documentar alcance, operación, límites y evidencia propia. Área/archivos: Docs/Architecture/Core/Opsxj/SCRUM-PENDIENTE-Validacion-Documental-Local y README. Origen: D-06, RQ-06. Verificación: comandos/resultados, hashes, pendientes y openspec validate --strict aprobado.
