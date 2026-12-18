# Pruebas y evidencia

| Tipo | Ejecucion | Resultado |
|---|---|---|
| Esquema vivo, SELECT | Helper existente run-scrum495-contextos-real.cjs:leerSql | 5 tablas, 100 columnas, 22 indices y 2 FK coinciden; MySQL 5.1.37; sin DDL |
| Build Repository y dependencias | dotnet build con --artifacts-path .tmp/scrum432-build | 0 errores; advertencias historicas registradas en salida |
| Build proyecto pruebas/7 repos | dotnet build tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --artifacts-path .tmp/scrum432-tests | 0 errores; no sustituye CI remota |
| Unitarias/focales | Filtro SolicitudContextoPersistenciaTests | 21 aprobadas, 0 fallidas |
| Persistencia MySQL real | SolicitudContextoPersistenciaMySqlTests, SCRUM432_BASE_REAL=1 | 1 prueba con 21 pasos aprobados; documento CORRESPO existente, referencias fixture declaradas |
| Regresion SCRUM-431 | SolicitudDocumentalContextHttpTests, SolicitudDocumentalConsultaAdapterTests, SolicitudDocumentalCompositionTests | 77 aprobadas, 0 fallidas |

Evidencia: [unitarias.trx](Evidencias/Pruebas/unitarias.trx), [base-real.trx](Evidencias/Pruebas/base-real.trx), [regresion](Evidencias/Pruebas/regresion-scrum431.trx). [Comando real](Evidencias/E2E-Persistencia/20261218T204101Z/comando.json), [entradas](Evidencias/E2E-Persistencia/20261218T204101Z/entradas.json), [salidas](Evidencias/E2E-Persistencia/20261218T204101Z/salidas.json), [pasos con tablas](Evidencias/E2E-Persistencia/20261218T204101Z/entradas-salidas-tablas.json), [antes](Evidencias/E2E-Persistencia/20261218T204101Z/tablas-antes.json), [despues](Evidencias/E2E-Persistencia/20261218T204101Z/tablas-despues.json).

Se ejecuto e2e:inventory --scope SCRUM-432 --format json: no encontro runner especifico. Se reutilizan proyecto .NET, configuracion/factoria/motor existentes y pruebas de regresion 431; se agrega escenario de persistencia directo al repositorio porque no existe nueva API. No se reemplaza una llamada HTTP por mocks para afirmar E2E HTTP. En CI sin la variable expresa el escenario vivo queda omitido con motivo visible, no convertido en PASS falso. Nunca crea el esquema automaticamente.

Casos reales: alta pending; retry inocuo; evento incompatible; documento compartido; referencias v1; reemplazo v2; rollback por cursor en retroceso; fragmento inconsistente; dos escritores con revision comun; inventario parcial conserva; completo desvincula; scope ajeno; revision obsoleta; particion independiente; cobertura excluded/failed/stale/unsupported/paused/processing/partial. La evidencia del entorno declara la diferencia entre documento existente y referencias sinteticas: no acredita emision/existencia del resultado del nucleo, OCR ni lector preparado.

Al final del scope de prueba quedan 9 contextos, 9 asociaciones, 0 referencias activas, 29 eventos y 2 checkpoints. Las referencias creadas/sustituidas se observan en snapshots intermedios y auditoria; el cero final resulta de la desvinculacion, no de ausencia de escrituras. No se eliminan fixtures historicos ni se modifican tablas fuente.

Los fallos iniciales de preparacion se conservaron como intentos no aprobados: una asercion amplia confundia Context con Text y se corrigio; el runner omitio la configuracion base del motor y se corrigio antes de conectar. Solo los TRX aprobados y la ejecucion 20261218T204101Z sustentan los resultados actuales.
