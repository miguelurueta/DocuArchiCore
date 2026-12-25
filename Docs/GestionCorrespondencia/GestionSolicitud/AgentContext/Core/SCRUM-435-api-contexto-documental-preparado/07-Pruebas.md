# Pruebas SCRUM-435

Regresión: **229 aprobadas,0 fallidas,1 omitida**. La omitida es la guarda MySQL genérica no habilitada en esta regresión; no se acredita como PASS. El subconjunto HTTP Production usa TestServer y dobles de persistencia/lector para inyectar errores: es regresión, no E2E real. [TRX](Evidencias/Pruebas-Locales/scrum435-regresion-entregada.trx), [comandos/resultados](Evidencias/Pruebas-Locales/resultados.json).

E2E real reutilizada de SCRUM-434/433 con login normal, API Production local y MySQL DocuArchi. Cinco casos aprobados por HTTP preparado con comparación de documentos/fragmentos/cobertura/límites/estado frente al frame productivo/oráculo SQL. No se producen nuevos jobs/OCR/DDL. [Cinco resultados](Evidencias/Resumen-Cinco-E2E.md), [corrida](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/resultado.json), [entradas/salidas HTTP reales](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/intercambios-http.json).

| Escenario | Resultado | Documentos | Fragmentos | Caracteres | Estado |
|---|---|---|---|---|---|
| office | passed | 1 | 1 | 2717 | ready |
| ocr-multipagina | passed | 2 | 5 | 10906 | ready |
| multiarchivo | passed | 2 | 4 | 1051 | partial |
| office-fallido | passed | 1 | 0 | 0 | failed |
| resultado-ausente-excluido | passed | 2 | 0 | 0 | partial |

Office/OCR/multiarchivo acreditan texto real común. Office fallido y resultado ausente/excluido acreditan estados sin inventar contenido. La E2E verifica flags, límites, errores400/401, procedencia y OpenAPI con defaults. Cada caso conserva http-prepared-default.json, http-oraculo-comparacion.json y http-tablas-antes/despues.json. La lectura HTTP no modifica las filas observadas; el frame del indexador existente escribe sus cinco tablas propias y conserva proyeccion-antes/despues.json. No se mutaron permisos durante esta corrida.

El frame interno conserva etiquetas históricas SCRUM-434/publicPreparedHttpEndpointIntegrated=false porque sigue siendo interno. La propiedad publicHttp y el resultado general del runner435 acreditan la integración HTTP efectivamente probada; no se cambian etiquetas históricas para simular cobertura.

Los originales íntegros con OCR/Office permanecen en .tmp/p435/14c7d6a8aaa6, por caso http-1-prepared-default.json y driver/salida-adaptador.json. Las copias versionables ocultan text explícitamente y eliminan credenciales/JWT; IDs/páginas/longitudes/SHA256 del oráculo son verificables. No se trata de ejemplos.

El caso adicional empty pasó mediante Workflow9/tarea1142, mismo radicado2600466700160, con inventario autorizado completo sin documentos. Candidato respuesta767/radicado2600466700160 devolvió403 GD_DOCUMENT_CONTEXT_FORBIDDEN por pertenencia de radicador; el intento fallido se conserva y no se convierte en200 ni se modifican datos para forzarlo. [Intento real](Evidencias/E2E-Resultados-Existentes/scrum435-http-f3d6897eeb134a11b345007f206a0131/office/http-empty-existing-context.json). La consulta posterior de radicados del actor sin documentos no encontró candidatos.

Las aserciones de regresión cubren nueve estados, cobertura exclusiva con documentos no autorizados, flags sin invocar lector, límites/Unicode/token estimado, resumen null/página null, código desconocido, causas SQL/timeout, resultados fallidos sin excepción ±55, fallos secundarios, sanitización/correlación/logs sin excepción cruda, cancelación y composición DI sin ciclo. La reconstrucción local de siete repos concluyó con exit0; CI propio y reconstrucción remota final se acreditan al publicar, no por estos resultados locales.

## E2E adicional empty acreditada

HTTP200,SOL_CTX_OK,contextStatus=empty,inventoryComplete=true,documentsFound=0,documents=[],sources=[]; nueve contadores cero. Workflow mantiene actividad y asignación directa acreditadas. La lectura HTTP conserva las filas observadas sin cambios y no crea extracción. [Entrada/salida real](Evidencias/E2E-Resultados-Existentes/scrum435-http-d0a84311b9fe4bc0a4285a65d405271e/office/http-empty-existing-context.json), [tablas antes](Evidencias/E2E-Resultados-Existentes/scrum435-http-d0a84311b9fe4bc0a4285a65d405271e/office/http-tablas-antes.json), [después](Evidencias/E2E-Resultados-Existentes/scrum435-http-d0a84311b9fe4bc0a4285a65d405271e/office/http-tablas-despues.json), [corrida](Evidencias/E2E-Resultados-Existentes/scrum435-http-d0a84311b9fe4bc0a4285a65d405271e/resultado.json).

## CI remoto del candidato previo a merge

[DTOs: CI aprobado](https://github.com/miguelurueta/MiApp.DTOs/actions/runs/51587582318), commit9b6b6266c31b386134803991c71a0bda77bc174c. [Core: CI aprobado, intento2](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51587610371): backend-build,docs-structure,node-e2e exitosos, siete SHAs coincidentes con manifiesto y atestación remota. [Detalle y límites](Evidencias/CI/resultados-premerge.json). El intento1 falló al no poder recuperar aún el SHA de Api; se publicaron las ramas revisadas y se repitió sin modificar el manifiesto. No se infiere un número adicional de pruebas C# del estado del job.

Services y Api conservan sus ramas publicadas y esperan integrar DTOs para su CI propio en el orden del plan. Ningún PR se ha fusionado. La reconstrucción final deberá usar los commits integrados; esta atestación corresponde al candidato explícito de las ramas de implementación.

## Dependencias integradas con CI propio

DTOs #216,Services #354 y Api #281 integrados. Cada merge conserva exactamente el arbol del commit aprobado por su CI (comparacion GitHub sin archivos cambiados). [Evidencias de integracion](Evidencias/CI/). El manifiesto final se actualiza con los SHA de merge reales; la atestacion previa de ramas queda historica y no sustituye esta reconstruccion final.

## Reconstruccion integrada aprobada

[CI Core 51690904362](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51690904362) aprobado con siete SHAs exactos del manifiesto, incluidos DTOsfae07ee,Servicesa505454 y Api28ac642. [Atestacion remota](Evidencias/CI/core-integrado-atestacion.json). Todas las tareas49/49 completadas. El cambio de tasks.md requiere otro snapshot y validacion segun la politica existente; no se modifica el gate ni se reutiliza una atestacion para otro SHA.
