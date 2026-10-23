# Revisión documental: administración histórica y OCR compartido

Fecha: 2026-10-23. Alcance: 16 prompts backend actualizados, 9 React actualizados, nuevo FE-10, contrato común, guía y referencias frontend/prototipo. Sin modificaciones runtime, Jira, migraciones ni despliegues.

## Resultado

- Fuente obligatoria: [contrato común](../ContextoHistorico/Contrato-Administracion-Historica-Nucleo-OCR.md).
- Rutas React FE-02/03/04 contrastadas automáticamente contra los endpoints documentados BE; enlaces relativos y cercas Markdown verificados.
- Los 16 prompts BE pasan revisión textual mediante `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/opsxj.ps1 prompt-review <ruta>`. Resultados individuales en `.tmp/admin-ocr-prompt-review-20261023/`.
- Se intentó el mismo comando sobre React: el revisor usa la plantilla backend y exige elementos .NET que no corresponden al consumidor. Los resultados iniciales FAIL se conservan como diagnóstico de herramienta, no como certificación actual React. Se revisaron manualmente las responsabilidades frontend y se verificaron rutas/enlaces; no se añadieron controllers .NET a prompts React para obtener PASS.
- `git diff --check` del área administrativa sin errores. No se ejecutaron pruebas de aplicación por tratarse de documentación; pruebas HTTP/Production/React quedan exigidas a las implementaciones.

## Dependencias que aún no equivalen a implementación

SCRUM-450 debe publicar rutas/DTOs/permisos de política; 453 los implementa. SCRUM-443 debe publicar aceptación/seguimiento y transición compatible de consumidores. FE-09/10 no pueden cerrar integración con contratos inventados. BE-16 debe actualizar/verificar el SQL RBAC propuesto con DIAGNOSTICO/PREVIEW; no se ejecutó ni certificó ese DDL. Mantener permisos operativos existentes gcor.ctxhist.index.* y no convertir ADM_CTX_HIST_OPERAR en alias automático.

ERR-01..08 aplican según superficie backend; se incluyen instrucciones y evidencia exigida por requisito. Esta revisión documental no acredita apiErrorReview runtime passed. El prototipo está identificado como simulación y no demuestra API ni política dinámica.

## Preparación de publicación Jira

Corregidas las advertencias de alcance de BE-03 y BE-08; revisión repetida sin bloqueadores ni mayores. BE-16 actualizado y revisado para reutilizar SCRUM-361/362/363/364 y código RBAC/menú encontrado. Se prepararon 16 payloads con texto completo, contrato común, norma ERR, hashes y dependencias en `.tmp/jira-admin-historico-create/manifest.json`. Búsqueda por nombres de archivo en las descripciones accesibles sin coincidencias; antecedentes RBAC se conservan. No se crearon tickets: no se encontró sprint activo/futuro con nombre ADMINISTRACION-CONTEXTO-HISTORICO-BACKEND; destino pendiente de elección.

## Publicación completada

La preparación pendiente indicada arriba quedó resuelta con autorización posterior: sprint 1888 ADMIN-CONTEXTO-HISTORICO-BE creado sin iniciar, 16 tareas SCRUM-456–471 y 28 vínculos internos verificados. Ver [inventario final](Inventario-Jira-Administracion-Historica-Backend-20261023.md).
