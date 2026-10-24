## 1. Captura opcional

- [x] 1.1 [M] Crear helper de captura segura y reporte. Área/archivos: `Tools/jira-open/publish-measurement.ps1`. Origen: D-02..D-05, RQ-02..RQ-06. Verificación: reporte local con allowlist, límites, contención/ignore, métricas y errores aislados.
- [x] 1.2 [M] Integrar switch y hooks pasivos en publish. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-01, D-02, D-05, RQ-01, RQ-03, RQ-05. Verificación: CLI admite flag y modos existentes conservan sus decisiones/outputs sin consultas adicionales.

## 2. Regresión y documentación

- [x] 2.1 [M] Probar compatibilidad, errores y seguridad. Área/archivos: pruebas de medición y fixtures existentes de publish. Origen: D-06, RQ-01..RQ-06. Verificación: modo desactivado, modos activos, salidas, fallos, sanitización y destino inválido pasan.
- [x] 2.2 [S] Integrar prueba al runner y acceso npm. Área/archivos: `Tools/jira-open/package.json; test-opsxj-orchestrated-suite.ps1`. Origen: D-06, RQ-01..RQ-06. Verificación: ejecución focal disponible y runner incluye la suite.
- [x] 2.3 [S] Documentar uso nativo, contrato y límites. Área/archivos: `Docs/Architecture/Opsxj/Core/Observabilidad-Publish-Opcional/` e índices existentes. Origen: D-01..D-06, RQ-01..RQ-06. Verificación: ejemplos de flag y reporte, origen de métricas y exclusiones reales.
- [x] 2.4 [M] Ejecutar regresión y registrar evidencia. Área/archivos: suites afectadas y `evidence/implementation-validation.json`. Origen: D-06, RQ-01..RQ-06. Verificación: suites focales y publicación/estado/archivo pertinentes, OpenSpec estricto; no afirmar ensayo remoto no ejecutado.
