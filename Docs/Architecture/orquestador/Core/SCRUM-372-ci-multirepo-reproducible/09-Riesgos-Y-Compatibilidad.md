# Riesgos y compatibilidad

- Requiere que `MULTIREPO_READ_TOKEN` tenga lectura sobre los siete repositorios; es una dependencia administrativa.
- La protección de rama y checks requeridos se configura en GitHub, no se simula en scripts.
- Flujos antiguos sin manifest conservan `full_reconstruct` como modo seguro; las integraciones OPSXJ nuevas deben versionar manifest.
- `skipped` solo se admite para el build multi-repo no aplicable en `docs_only`; pending, missing y failed bloquean.
