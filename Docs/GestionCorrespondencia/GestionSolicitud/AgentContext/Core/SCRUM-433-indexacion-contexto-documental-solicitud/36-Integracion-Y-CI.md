# Integración y CI de SCRUM-433

MiApp.Models #158 integrado como `80ef130b6d8269de13663deed2429275430db209`, CI 51064610346 aprobada. MiApp.Repository #242 integrado con autorización del usuario como `79fe934c705734be372f7243f0062ae31f6600f5`, CI 51089395474 aprobada. Ambos árboles de main coinciden con los respectivos commits validados. Los pasos de pruebas de solución fueron omitidos por configuración; las pruebas funcionales y E2E locales se acreditan en documentos anteriores.

Services [#352](https://github.com/miguelurueta/MiApp.Services/pull/352), commit `0a51b529a0900ea428b94953356a6ce60b4860de`, CI [51098693994](https://github.com/miguelurueta/MiApp.Services/actions/runs/51098693994) aprobada: reconstrucción, restauración y compilación correctas. Pruebas de solución omitidas por configuración. PR listo para revisión; integración a main pendiente de autorización. Su base main conserva el mismo árbol revisado de SCRUM-431.

Core tiene commit funcional local `c4f3cf4bccebc816d08135a1278e1a0c969e437b`: 1.909 archivos del alcance revisado; 1.691 archivos archivados conservan sus bytes, 297 artefactos de contrato verificados y configuraciones privadas excluidas. DOC local y OpenSpec strict aprobados. No se publicó ese commit: quedan integración de Services, CI de Api, manifiesto y reconstrucción final inmutable. 60/65 tareas; revisión arquitectónica global bloqueada por esos controles.

Evidencias: [merge Repository](Evidencias/CI-MiApp.Repository/merge-autorizado.json), [CI Repository](Evidencias/CI-MiApp.Repository/resultado-ci.json), [estado inicial Services](Evidencias/CI-MiApp.Services/estado-inicial.json), [estado de integración](Evidencias/Publicacion/estado-integracion.json).

## Verificación local durante la integración

LEG Verify volvió a aprobar los 117 miembros con las bases originales fijadas, pese al avance de main. Las 56 referencias de código, pruebas y resultados ERR siguen vigentes. Se contrastaron las aserciones de HTTP serializado, causa conocida/desconocida/secundaria, sanitización, correlación y Production con el código. ERR-03 se precisó: el test del indexador exige una causa interna no nula; la inspección acredita el paso de la causa y no se atribuye al test una comparación de identidad que no ejecuta. Sin cambio de producción ni nuevas pruebas. [LEG](Evidencias/Publicacion/legibilidad-integracion.json), [referencias ERR](Evidencias/Publicacion/referencias-errores-api-integracion.json).

[Resultado CI de Services](Evidencias/CI-MiApp.Services/resultado-ci.json): ejecución 362 / run 51098693994 success para el SHA exacto del PR #352. No se realizó su merge.
