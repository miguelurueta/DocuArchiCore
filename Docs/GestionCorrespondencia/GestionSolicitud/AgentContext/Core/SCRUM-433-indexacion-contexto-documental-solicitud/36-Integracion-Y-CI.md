# Integración y CI de SCRUM-433

## Estado actual

Models #158, Repository #242 y Services #352 integrados con CI aprobada. Api #279 integrada como `2e342162fc6406c8a630c6b6ffba43cb0fc2c7a2`, con [CI 51111746952](https://github.com/miguelurueta/DocuArchi.Api/actions/runs/51111746952) aprobada para `cf0723382b66f83c90ea4f21bb1437bb6c119af7`. Los pasos de pruebas de solución de las cuatro CI fueron omitidos por configuración; las pruebas funcionales y E2E locales conservan su evidencia propia. Core sigue pendiente de manifiesto y reconstrucción final inmutable.

## Historial de integración

MiApp.Models #158 integrado como `80ef130b6d8269de13663deed2429275430db209`, CI 51064610346 aprobada. MiApp.Repository #242 integrado con autorización del usuario como `79fe934c705734be372f7243f0062ae31f6600f5`, CI 51089395474 aprobada. Ambos árboles de main coinciden con los respectivos commits validados. Los pasos de pruebas de solución fueron omitidos por configuración; las pruebas funcionales y E2E locales se acreditan en documentos anteriores.

Services [#352](https://github.com/miguelurueta/MiApp.Services/pull/352), commit `0a51b529a0900ea428b94953356a6ce60b4860de`, CI [51098693994](https://github.com/miguelurueta/MiApp.Services/actions/runs/51098693994) aprobada: reconstrucción, restauración y compilación correctas. Pruebas de solución omitidas por configuración. PR listo para revisión; integración a main pendiente de autorización. Su base main conserva el mismo árbol revisado de SCRUM-431.

Core tiene commit funcional local `c4f3cf4bccebc816d08135a1278e1a0c969e437b`: 1.909 archivos del alcance revisado; 1.691 archivos archivados conservan sus bytes, 297 artefactos de contrato verificados y configuraciones privadas excluidas. DOC local y OpenSpec strict aprobados. No se publicó ese commit: quedan integración de Services, CI de Api, manifiesto y reconstrucción final inmutable. 60/65 tareas; revisión arquitectónica global bloqueada por esos controles.

Evidencias: [merge Repository](Evidencias/CI-MiApp.Repository/merge-autorizado.json), [CI Repository](Evidencias/CI-MiApp.Repository/resultado-ci.json), [estado inicial Services](Evidencias/CI-MiApp.Services/estado-inicial.json), [estado de integración](Evidencias/Publicacion/estado-integracion.json).

## Verificación local durante la integración

LEG Verify volvió a aprobar los 117 miembros con las bases originales fijadas, pese al avance de main. Las 56 referencias de código, pruebas y resultados ERR siguen vigentes. Se contrastaron las aserciones de HTTP serializado, causa conocida/desconocida/secundaria, sanitización, correlación y Production con el código. ERR-03 se precisó: el test del indexador exige una causa interna no nula; la inspección acredita el paso de la causa y no se atribuye al test una comparación de identidad que no ejecuta. Sin cambio de producción ni nuevas pruebas. [LEG](Evidencias/Publicacion/legibilidad-integracion.json), [referencias ERR](Evidencias/Publicacion/referencias-errores-api-integracion.json).

[Resultado CI de Services](Evidencias/CI-MiApp.Services/resultado-ci.json): ejecución 362 / run 51098693994 success para el SHA exacto del PR #352. No se realizó su merge.

## Services integrado y CI de Api

Autorización del usuario aplicada a Services #352: merge `808c7436df022b53a98a90225b54a0f148a397a8`, CI 51098693994 aprobada para `0a51b529a0900ea428b94953356a6ce60b4860de`. Fetch local, ancestry y comparación de árboles aprobados: main conserva el código de las pruebas acreditadas. [Evidencia del merge](Evidencias/CI-MiApp.Services/merge-autorizado.json).

Api [#279](https://github.com/miguelurueta/DocuArchi.Api/pull/279), commit `cf0723382b66f83c90ea4f21bb1437bb6c119af7`: CI [51111746952](https://github.com/miguelurueta/DocuArchi.Api/actions/runs/51111746952) en ejecución. Tres archivos de DI/workers; configuración privada excluida. Su main conserva el mismo árbol base revisado; el PR incluye los enlaces de las normas y evidencias exigidas. [Estado inicial de CI](Evidencias/CI-DocuArchi.Api/estado-inicial.json). No se declara CI aprobada ni merge de Api; manifiesto y reconstrucción final de Core pendientes.

## Resultado CI de Api

Ejecución 282 / run 51111746952 success para el SHA exacto del PR #279: reconstrucción, restauración y compilación aprobadas; pruebas de solución omitidas por configuración. [Resultado y pasos reales](Evidencias/CI-DocuArchi.Api/resultado-ci.json). No se realizó el merge de Api. Los resúmenes 01/07/README y la propuesta se actualizaron para reflejar la aceptación real y diferenciar resultados históricos; no cambió producción ni se repitieron mutaciones E2E.

## Api integrada; candidato de reconstrucción Core

Autorización del usuario aplicada a Api #279: merge `2e342162fc6406c8a630c6b6ffba43cb0fc2c7a2`. Fetch, ancestry y árbol equivalentes al commit de CI acreditados. [Evidencia del merge](Evidencias/CI-DocuArchi.Api/merge-autorizado.json). Los cuatro satélites productivos están integrados; Core conserva sus cambios y la evidencia local en la rama de SCRUM-433.

Se prepara un candidato de validación en el PR existente Core #822: fuente coordinadora fijada a su commit funcional en esa rama y seis dependencias fijadas a revisiones integradas de main. El CI consumirá esa unidad, no los checkouts con configuración privada ni el manifiesto histórico de SCRUM-432. La aprobación arquitectónica global, orchestrate:publish y el merge/cierre siguen pendientes hasta el resultado real de reconstrucción.

CI de Core: primer intento bloqueado por tamaño de outputs antes de reconstruir; tarea 9.15 y corrección local documentadas en [transporte del plan](37-Correccion-Transporte-Plan-CI.md). Estado actual: 60/66 tareas; reconstrucción/atestación final pendiente.
