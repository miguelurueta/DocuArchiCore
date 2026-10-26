## 1. Captura opcional

- [x] 1.1 [M] Crear helper de captura segura y reporte. Área/archivos: `Tools/jira-open/publish-measurement.ps1`. Origen: D-02..D-05, RQ-02..RQ-06. Verificación: reporte local con allowlist, límites, contención/ignore, métricas y errores aislados.
- [x] 1.2 [M] Integrar switch y hooks pasivos en publish. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-01, D-02, D-05, RQ-01, RQ-03, RQ-05. Verificación: CLI admite flag y modos existentes conservan sus decisiones/outputs sin consultas adicionales.

## 2. Regresión y documentación

- [x] 2.1 [M] Probar compatibilidad, errores y seguridad. Área/archivos: pruebas de medición y fixtures existentes de publish. Origen: D-06, RQ-01..RQ-06. Verificación: modo desactivado, modos activos, salidas, fallos, sanitización y destino inválido pasan.
- [x] 2.2 [S] Integrar prueba al runner y acceso npm. Área/archivos: `Tools/jira-open/package.json; test-opsxj-orchestrated-suite.ps1`. Origen: D-06, RQ-01..RQ-06. Verificación: ejecución focal disponible y runner incluye la suite.
- [x] 2.3 [S] Documentar uso nativo, contrato y límites. Área/archivos: `Docs/Architecture/Opsxj/Core/Observabilidad-Publish-Opcional/` e índices existentes. Origen: D-01..D-06, RQ-01..RQ-06. Verificación: ejemplos de flag y reporte, origen de métricas y exclusiones reales.
- [x] 2.4 [M] Ejecutar regresión y registrar evidencia. Área/archivos: suites afectadas y `evidence/implementation-validation.json`. Origen: D-06, RQ-01..RQ-06. Verificación: suites focales y publicación/estado/archivo pertinentes, OpenSpec estricto; no afirmar ensayo remoto no ejecutado.

## 3. Consolidación y CI — ampliación 2026-10-26

- [x] 3.1 [M] Consolidar sesiones con unión temporal y huecos sin clasificar. Área: `Tools/jira-open/publish-report.cjs`. Origen: D-07/D-10, RQ-07. Verificación: fixtures de sesiones superpuestas y ventana observada.
- [x] 3.2 [M] Recolectar historial CI en lectura con paginación, intentos, fallos sanitizados y recuperación. Área: colector y CLI. Origen: D-08/D-09, RQ-08. Verificación: fixtures con fallos previos, reintentos, ausencia de timestamps, errores remotos y límites.
- [x] 3.3 [M] Integrar flags, comando independiente y runner conservando resultados de publish. Área: wrapper, package.json y suites. Origen: D-08/D-10, RQ-03/RQ-05/RQ-08. Verificación: regresión de wrapper y publicación.
- [x] 3.4 [S] Documentar y registrar evidencia propia con referencia histórica. Área: `Docs/Architecture/Opsxj/Core/SCRUM-PENDIENTE-Consolidacion-Publish-CI/`. Origen: D-07..D-10, RQ-07/RQ-08. Verificación: suites focales, OpenSpec estricto y reporte real de SCRUM-472 con cobertura explícita. Número SCRUM pendiente de indicación del usuario.
