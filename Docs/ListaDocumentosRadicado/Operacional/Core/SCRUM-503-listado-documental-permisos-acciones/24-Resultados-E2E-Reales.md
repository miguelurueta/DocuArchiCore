# SCRUM-503 — Resultados reales del listado

El 26 de noviembre de 2026 se completaron **55 comprobaciones reales, todas correctas**, con la autorización del usuario para iniciar la corrida supervisada. [Evidencia consolidada](Evidencias/029-e2e-real-consolidada.json), [43 verificaciones del listado](Evidencias/029-listado-real-pass.json) y [12 verificaciones de descriptores](Evidencias/029-descriptores-reales-pass.json).

Se ejecutó el Program real de DocuArchi.Api sobre Kestrel HTTP, con login y bases existentes. El host temporal no sustituyó servicios por dobles; retiró exclusivamente cuatro trabajos automáticos de limpieza/procesamiento/recuperación para impedir que arrancaran durante una prueba de lectura. Se cargó la configuración privada del coordinador, con rutas temporales y una clave JWT efímera para este proceso. El propio login emitió los tokens. El host quedó detenido al finalizar. Scripts sin secretos y hashes están vinculados en la evidencia.

| Origen | Referencia real | Documento esperado/obtenido | Resultado |
|---|---|---|---|
| Producción | Registro 26393, expediente 575 | CONTABIL / 19263 | PASS |
| DocuArchi | Gabinete y documento | CONTABIL / 19263 | PASS |
| Migración | Registro 308 | MERCANTIL / 5350 | PASS |
| Workflow | Ruta 9, tarea 1116, radicado 2600466700130, bandeja | CONTABIL / 16242 | PASS |
| Radicación | Radicado 2600576700127, entrante | CONTABIL / 16217 y 16218 | PASS |

Carolina se utilizó para los primeros cuatro orígenes. Radicación se verificó con el perfil base ya configurado, cuya identidad radicadora posee el registro; Carolina no tenía registros propios en la fuente consultada. No se concedieron permisos ni cambiaron asignaciones. Identidades GD/WF/RA no se trataron como equivalentes.

Las 43 verificaciones incluyen OpenAPI, 40 consultas del listado (cinco orígenes × dos fachadas × con/sin configuración × filtro normal/manipulado), versión no admitida HTTP 400 con código y correlación, y HTTP 401 sin JWT. Los IDs y el total se contrastaron con SELECT independiente. Los filtros ID/ENLASE manipulados no sustituyeron el ámbito confiable. Se observaron las cinco entradas operacionales, solo versiones en Consulta v2, aliases Id/RowId y Values/Cells, respuesta 2.0 y ausencia de DocumentActions.

Las 12 comprobaciones adicionales verificaron contexto y referencias por fila, payload de tipología y DELETE, e independencia del menú respecto a CanDelete=false. Incluyen las dos fachadas y el alias histórico SourceModule=PRODUCCION con ResolutionSource=RADICACION. [Proyección real del contrato](Contratos/HTTP-Observado/029-operacional-produccion-real-proyeccion.json): omite contenido documental y UserClaims, conserva menú, referencias y envoltorio observados, e identifica el hash del cuerpo original. El ejemplo 02 sigue siendo ilustrativo; sus cinco identificadores/textos/orden y payloads se contrastaron con estas respuestas.

El primer caso Workflow estaba en Gestión de Respuesta: pasó operacionalmente y Consulta lo rechazó con su validación existente, pues conserva resolución de bandeja. [Intento conservado](Evidencias/029-intento-workflow-gr-en-consulta.json). Se eligió una tarea válida de bandeja de la misma identidad para la corrida completa. No se alteró el producto ni el estado de la tarea para obtener PASS.

No se ejecutaron opciones, PATCH, DELETE, firma, reemplazo, versionado, DDL, cambios de expediente ni escritores SQL/XML. El login conserva sus efectos normales de sesión. El navegador y los handlers de módulos corresponden al [traspaso frontend](22-Prompt-Integracion-Frontend.md). Los errores de proveedor y sanitización en Production tienen evidencia separada [025](Evidencias/025-resolutores-referencias-pruebas.json), con TestServer y MySQL desechable, sin inducir errores en servicios compartidos.

El checkpoint development verificado tiene Core 885a9050 y los cinco commits satélite de la evidencia 029; el cambio de Core desde 21b1db34 solo ajusta el runner/manifiesto. Las 158 pruebas y las revisiones LEG mantienen su alcance y hashes productivos. Esta corrida no acredita reconstrucción integral, publicación o merge.
