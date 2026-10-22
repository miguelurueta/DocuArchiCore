# Resumen técnico

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada con CI aprobado; archivo verificado y Jira Finalizado. Sin certificación de despliegue.

El DTO declaraba 31 propiedades, pero doce no tenían lectura completa. El GET también obtenía el tipo de la columna histórica TIPO_EXPEDIENTE en lugar de la FK RA_TIP_EXPE_ID_TIPO_EXPEDIENTE. Ahora consulta las fuentes persistidas de las 31 propiedades, conserva los nulos y el estado público cero, resuelve el organigrama por cardinalidad y calcula la versión desde fecha_registro.

Repository contiene la consulta y dos utilidades puras compartidas con edit-model. Services conserva la fachada del codec y agrega diagnóstico seguro del fallo de lectura. API documenta respuestas existentes. Core contiene pruebas, runners y este dossier. DTOs, Models, Abstractions y React no cambian.

No hay migración SQL, nueva política de autorización ni escritura desde el GET. El HTTP técnico existente sigue siendo 400; message y errors conservan significado. Metadata es aditiva.

La integración se rastrea en [orchestration-state.json](../../../../../openspec/changes/archive/2026-10-22-scrum-429-expediente-actualizar-detalle/orchestration-state.json) y PR coordinador [#723](https://github.com/miguelurueta/DocuArchiCore/pull/723). Los commits y merges verificados se registran a continuación; un resultado local no acredita despliegue.

Commits funcionales locales revisados: Repository `9c20d6f`, Services `166c255`, API `265d288`. Los SHA de merge y workflows finales constan en la evidencia de cierre.


## Dependencias integradas y reconstrucción final

| Repositorio | PR | SHA de merge |
|---|---|---|
| DocuArchi.Api | [248](https://github.com/miguelurueta/DocuArchi.Api/pull/248) | `25fb1258ef3355e1433a7bf73b927cb5c36ef521` |
| MiApp.Services | [321](https://github.com/miguelurueta/MiApp.Services/pull/321) | `2b2cfe2cbb9b3f79b31f994b40b9dce63c7e08ae` |
| MiApp.Repository | [210](https://github.com/miguelurueta/MiApp.Repository/pull/210) | `a24c1dfa99239f59d5100b501cfe3ae189fa7ebd` |

Manifiesto final verificado remotamente con siete fuentes; los satélites se fijan a SHA de merge y Core al snapshot funcional `5c010d3f`. [Evidencia](evidencias/implementacion/immutable-integration.json). Reconstrucción nativa en workspace dedicado: PASS, run `f302228ae71f43cf8385ca59e8b6d671`; [reporte completo](evidencias/implementacion/final-reconstruction.json). El CI y merge final de Core se verificaron posteriormente; véase la evidencia de cierre.

## Integración remota verificada

Repository #210, Services #321, API #248 y Core #723 están mergeados con CI aprobado. Core merge: fccf12a4bd7616b70a24b25a90c4c16053702727; workflow: 39807898872, success para HEAD 2f8e5d90ec984110c19e16a80a1c915c91ea638b. Evidencia: [ci-final.json](evidencias/implementacion/ci-final.json).

207 pruebas .NET, 12 escenarios E2E de lectura y regresión real SCRUM-427 (11 escenarios, 84 requests, nueve registros Docker) más SCRUM-394 aprobados. No se certifica navegador ni despliegue. Origen de negocio conservado.

Traspaso al archivo nativo preparado y verificado. Estado Jira del traspaso previo al archivo (registro histórico): En revisión. El cierre posterior requiere confirmación del PR de archivo y de Jira; este párrafo no anticipa su resultado.


## Cierre comprobado

Estado verificado: **Jira Finalizado**, archivo nativo **completed**, verificación remota **true** y **56/56 tareas** terminadas. PRs Repository #210, Services #321, API #248, Core #723 y [archivo #724](https://github.com/miguelurueta/DocuArchiCore/pull/724) mergeados.

CI final Core [39807898872](https://github.com/miguelurueta/DocuArchiCore/actions/runs/39807898872), archivo [39809855927](https://github.com/miguelurueta/DocuArchiCore/actions/runs/39809855927) y main [39811374234](https://github.com/miguelurueta/DocuArchiCore/actions/runs/39811374234) terminaron en success. El archivo reutilizó la validación inmutable del código ya aprobado; sus dos jobs no aplicables figuran SKIPPED, y detección/gate/resumen PASS. No se omitió el CI requerido de implementación.

[Evidencia de cierre](evidencias/implementacion/closure-verified.json) y [sincronización local](evidencias/implementacion/local-reconciliation.json): siete repositorios en main; 23 documentos ajenos y .csproj.user preservados. Los repositorios afectados volvieron a PRIVATE. Esta actualización es documental: no añade código, despliegue ni pruebas de navegador.
