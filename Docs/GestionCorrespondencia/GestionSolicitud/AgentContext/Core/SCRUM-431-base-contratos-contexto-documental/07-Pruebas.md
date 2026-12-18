# Pruebas y resultados reales

132 aprobadas, 0 fallos, 0 omisiones. [TRX](Evidencias/Continuacion-Final/regresion.trx), [salida completa](Evidencias/Continuacion-Final/salida-regresion.txt) y [comando/hashes](Evidencias/Continuacion-Final/resultado.json). La ejecución construyó proyectos referenciados con advertencias históricas.

| Grupo | Casos | Alcance |
|---|---:|---|
| HTTP nuevo | 49 | TestServer Production, controller/service reales, persistencia doblada. Incluye repositorio de contexto real sobre motor doblado para probar propagación. |
| Composición | 6 | Preserva handler anterior por instancia/factory/tipo en éxitos propios y rutas ajenas. |
| Adaptador y regresión previa | 65 | Resolución/listado, contratos transversales y repositorio legacy. |
| Identidad Workflow existente | 12 | Regresión de identidad y message raíz. |

Se observaron HTTP 400/401/403/404/409/500, origen sin ID y con ID opcional, gabinetes/imágenes null, responsabilidad/empresa/área, inventario/ACL/límites, revocación, timeout conocido y causa desconocida, resultado fallido sin excepción con código motor real, fallo secundario, sanitización/canarios y correlación con logs. Estas suites con dobles no se presentan como E2E.

E2E real final: [resultado](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/resultado.json), [comando](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/comando.json), [entradas](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/entradas-http.json), [salidas](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/salidas-http.json), [antes](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/tablas-antes.json), [después](Evidencias/E2E-Datos-Existentes/2026-12-18T05-25-17.847Z-9149f3/tablas-despues.json). Un login real, 11 intercambios, API completa Production, sin mocks ni base clonada; runner reutiliza autenticación/cliente HTTP/lectura SQL existentes. SQL del runner solo SELECT.

Radicación usa 2500466700035, CORRESPO y scope existente scrum451-e2e-1793142425288-d895ef. Respuesta positiva usa fila 671; la exploración de fila 765 devolvió 404 por contexto no resoluble y se conserva separada como descubrimiento de fixture, sin forzar un estado válido. Workflow usa una tarea activa realmente asignada, registrada en las entradas. Comparación de snapshots seleccionados del caso principal; no se afirma auditoría global ni ausencia de cambios de sesión derivados del login.

Los intentos anteriores permanecen en Evidencias/E2E-Datos-Existentes. El último resultado sustituye sus bloqueos como estado vigente; no se reescriben resultados históricos. No se ejecutó OCR ni se valida lectura preparada fuera del alcance de esta fase.

CI remoto independiente: los seis repositorios con código terminaron en success, con reconstrucción coordinada de siete SHA. [Ejecuciones y alcance](10-Integracion-Continua.md), [resultados](Evidencias/CI/resultado.json) y [atestación remota](Evidencias/CI/validation-attestation.json). Los satélites ejecutaron build; Core ejecutó los checks del plan inmutable. Las 132 pruebas y los 11 intercambios anteriores se realizaron localmente y no se atribuyen a GitHub Actions.
