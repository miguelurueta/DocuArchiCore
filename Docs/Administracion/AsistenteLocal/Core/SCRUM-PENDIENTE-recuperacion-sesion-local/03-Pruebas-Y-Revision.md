# Pruebas y revisión local

Ejecución de 2026-12-01 sobre checkout local con cambios sin commit. Los hashes de las fuentes revisadas y resultados están en `evidencias/revision-local.json` y en el `architecture-review.json` del cambio. Los informes anteriores son antecedentes históricos; esta revisión usa sus propios snapshots de resultados actuales, sin reemitir la aprobación anterior.

| Comando ejecutado | Resultado | Evidencia propia |
|---|---|---|
| `node Tools/administracion-local/tests/recuperacion-sesion.mjs` | 10 casos PASS | evidencias/aceptacion-recarga.json y recarga-validacion.png |
| `node Tools/administracion-local/tests/errores-portables-http.mjs` | 8 casos PASS | evidencias/compatibilidad-errores-portables.json |
| `node Tools/administracion-local/tests/errores-http.mjs` | 4 casos PASS | evidencias/compatibilidad-errores-originales.json |
| `node Tools/administracion-local/tests/componentes.mjs` | 3 suites PASS | evidencias/compatibilidad-componentes.json |

Las 10 pruebas usan dos HttpListener reales y Chromium: inicio con secreto, retiro del fragmento, F5, descarga JSON real, validación mientras recuperación está pendiente, aislamiento de cookies/CSRF, rechazo de otra instancia/replay, contrato cerrado, Origin obligatorio, CSRF de negocio, vencimiento y logs sin secretos. La expiración se provoca exclusivamente en el harness `servidor-sesion-recarga.ps1`; no existe una operación equivalente en el servidor de uso normal.

Las suites HTTP previas verifican causas conocidas/desconocidas, resultado fallido sin excepción y fallo secundario, respuesta serializada, estado, sanitización de señuelos, correlación con logs y campos seguros bajo ambiente Production. Los componentes comprueban preservación de InnerException y secundarios en memoria, causas largas sin exposición, sintaxis PS y exportación atómica existente.

ERR-01..08 aplicables porque cambia explícitamente el contrato de sesión. Se conservan envelope, mensajes/códigos/estados y consumidor; se revisan también defensas Host/Origin/cookie/CSRF. La revisión estructurada contiene ocho requisitos y referencias con SHA256 actuales. LEG-01..08 C# no aplicable: no hay métodos C# afectados. Revisión semántica manual: helper deriva nombre autorizado por puerto; resolver distingue inicio/recuperación sin crear sesiones anónimas; expiración no revive sesiones; UI espera la promesa y mantiene tokens fuera de Web Storage.

DOC-01..08: alcance incremental declarado, documentos existentes contrastados, cuatro vistas requeridas e inventario de símbolos reales, casos y contrato/autorización explícitos, evidencia con hashes y limitaciones. Se aplica revisión manual adaptada a PS/JS; no se declara un PASS de Roslyn/documentation-local-policy v1, cuyo análisis semántico es C#. La lista de hashes detecta obsolescencia; no demuestra por sí sola fidelidad de comportamiento.

Límites: no se consulta ni modifica una DB real; las causas excepcionales son controladas exclusivamente en harness de pruebas. Esto prueba el incidente de sesión, no certifica RBAC/SQL de todos los destinos. No recupera ediciones no guardadas ni sesiones perdidas por reiniciar el proceso. No ejecuta APIs BE-04, no cambia compilación/publicación de la API principal ni CI. La versión corregida se inicia en proceso nuevo porque las instancias anteriores conservan las funciones PS cargadas.
