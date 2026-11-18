# Pruebas de SCRUM-494

## Resultados ejecutados

| Nivel | Resultado | Evidencia |
|---|---|---|
| Consulta SQL local | 8 entrantes confirman mapeo; saliente no acreditado | [Contraste](Evidencias/contraste-referencias-base-local.json) |
| Baseline API completa | 200 sin referencias y con copiar; login real | [Baseline](Evidencias/baseline-http-real.json) |
| C# controlado/regresión | 163 PASS, 0 fallos, 0 omitidas | [Resultado](Evidencias/pruebas-controladas.json) |
| HTTP real corregido | 14 PASS, login real, Production y MySQL local | [Resultado](Evidencias/e2e-http-real.json) |
| LEG incremental | 19 miembros, cuatro excepciones de nombre por compatibilidad | [Resultado](Evidencias/validacion-legibilidad.json) |

Las 163 pruebas comprenden 29 nuevas de identidad/copia y 18 nuevas de HTTP Production, más 57 regresiones de Consulta Previa, 17 de identidad de acciones y 42 de HTTP de acciones. Los JWT de las 18 pruebas HTTP controladas son efímeros de prueba; no se confunden con el login real de los catorce casos.

## Casos reales

Los documentos 1049, 1055, 1051, 1024 y 957 son existentes. Agrega/remplaza producen diez previews: 1049 devuelve externo 7/interno 136; 1024 devuelve externo 190/interno 32 pese a colisión recíproca; 957 conserva ambas referencias no disponibles como sugerencias. Otros cuatro casos prueban ausencia de autenticación, plantilla inválida, tipo inválido y origen ausente. El hash de las filas seleccionadas e índice no cambió; el host propio se detuvo y su puerto quedó cerrado.

Las pruebas controladas cubren otra tabla, fila ausente/duplicada/contradictoria, rechazo del resolvedor, causa disponible/nula, límite int, referencia ausente/inactiva, catálogo renombrado/contradictorio, cambios entre lecturas, cancelación, causa de dependencia y fallo secundario del logger sobre éxito. HTTP Production observa cause/cadena/secondary, códigos y message compatibles, sanitización de secretos tras 3000 caracteres, requestId/logs y actor desconocido.

## Límites y pendientes

No se encontraron candidatos reales de interno inactivo ni IDs vacíos en la selección. No se ha acreditado otra tabla documental o saliente por HTTP real. Esos casos no se excluyen ni se marcan como PASS automáticamente; tienen comprobación controlada y requieren candidato/fixture propio delimitado para completar la aceptación correspondiente. No hay fixtures nuevos ni autorización heredada de otro SCRUM.

El puente del consumidor usa respuestas reales y metadata de captura del mismo assembly; el primer intento usó campos derivados del preview y falló por metadata de entrada incorrecta. Se conserva como intento del arnés, no como fallo demostrado de UI. El resultado definitivo se registra aparte. Ningún puente en memoria se presenta como E2E visual.

La validación DOC local se completa contra fuentes finales; la aceptación arquitectónica, publicación, CI, merge y cierre Jira siguen pendientes. No se ejecutó Docker ni un alta de radicación.

## Versión final vinculada

La última ejecución usa siete commits fijados y hashes de las seis DLL del host, registrados en e2e-http-real.json. Se repitieron 163 pruebas después de precisar Stage=preparation para fallos de frontera previos a claims, sin atribuirles SQL. Los 14 casos reales y los 10 puentes con metadata del mismo host pasaron nuevamente. Trece respuestas del controller tienen exactamente un evento correlacionado y actor acreditado; el 401 se resuelve en autenticación.

## Ampliación real a tabla saliente

[Evidencia adicional](Evidencias/e2e-http-real-salientes.json): login real, API completa Production y MySQL existente; tres documentos históricos 379/380/381 de plantilla 69, dos modos cada uno. Se verificaron unicidad global del índice y coincidencia PK/plantilla/consecutivo/tabla configurada. Los seis previews HTTP 200 preservaron nombres y asunto del almacenamiento, ambos roles en sugerir y sin referencia por mapeo saliente no acreditado. Snapshot SQL antes/después idéntico; cero escrituras; host detenido y puerto cerrado. Total acumulado: 20 HTTP reales. No acredita interacción visual ni los casos de inactividad/ID cero pendientes.

## Cierre de referencias no disponibles

La [aceptación agregada](Evidencias/aceptacion-e2e.json) y [07-Pruebas](07-Pruebas.md) registran los cuatro casos propios aprobados con interno inactivo e IDs cero. Se completó el faltante; las dos filas se retiraron y los snapshots globales y de cada fase coincidieron. Total acumulado: 24 verificaciones HTTP; no se presentan como 24 documentos históricos ni E2E visual.
