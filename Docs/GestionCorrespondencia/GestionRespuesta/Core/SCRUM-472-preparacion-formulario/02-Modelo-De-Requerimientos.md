# Modelo de requerimientos

La especificación autoritativa y sus escenarios están en `openspec/changes/archive/2026-10-25-scrum-472-formalizar-respuesta-inicio-formulario/specs/jira-scrum-472/spec.md`.

| Requisitos | Implementación / verificación |
|---|---|
| RQ-01 | DTO explícito, ruta aditiva, OpenAPI y HTTP serializado; fuente semántica 01 del repo. |
| RQ-02 | Permiso real ra.gestion.respuesta; alias/usuario/empresa de claims, identidad activa y ámbito de área/propiedad antes de correo/firmas. |
| RQ-03 | Repositorio de lectura sin fallback de escritura; prueba de invocaciones y checksum de asociación antes/después en Development. |
| RQ-04 | Sobrecargas diagnósticas y resultados fallidos sin excepción; operación preservada hasta HTTP. |
| RQ-05 | Principal de solo lectura, ausente/inválido/configuración insuficiente diferenciados; relectura después de corrección externa. |
| RQ-06 | Solicitudes separadas de operación; pendiente, anulada, desfavorable y evidencia de versión no verificada visibles. No se acredita aprobación positiva/versionada por el esquema actual. |
| RQ-07 | Principal activo y firmas autorizadas actuales; candidato previo solo vigente; no primer elemento ni certificado default. |
| RQ-08 | Catálogo activo con vacío y fallo diferenciados; no IDs fabricados. |
| RQ-09 | Matriz 0/1/NULL/desconocido y separación canal/firma/certificado probadas. |
| RQ-10 | SHA256 de fuentes persistidas y contenido; confirmación deshabilitada y futura revalidación requerida. |
| RQ-11 | Factory controlada, correlación, causa disponible, sanitización por proyección permitida y pruebas HTTP en Production. |
| RQ-12 | DI modular, regresión, lectura real, documentos y revisión con evidencia por ERR. La lectura real usa identidad controlada y no equivale a login/JWT E2E. |

No se crearon tablas ni migraciones. Las proyecciones internas nuevas se apoyan en el esquema obtenido mediante SELECT a INFORMATION_SCHEMA en Development; esa evidencia no certifica Production.
