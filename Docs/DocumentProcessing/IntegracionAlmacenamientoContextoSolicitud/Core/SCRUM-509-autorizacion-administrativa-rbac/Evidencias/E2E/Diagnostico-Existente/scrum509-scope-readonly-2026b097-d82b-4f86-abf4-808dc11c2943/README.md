# Login real y consultas con scope de host propio

Resultado: 14 intercambios HTTP; dos logins normales; sin escrituras de procesamiento; host propio detenido.

| Cuenta | GET policy | GET intents | GET intent/1 | GET operation |
| --- | ---: | ---: | ---: | ---: |
| 141, tres capacidades emitidas | 200 | 200, lista vac?a | 404 | 500, STORAGE_PROCESSING_DATABASE_FAILED |
| 136, sin capacidades nuevas | 403 | 403 | 403 | 403 |

Adem?s se observaron cuatro 401 sin JWT. No se consultaron documentos ni se ejecutaron PUT/POST de procesamiento. La pol?tica consultada fue la predeterminada disabled, revisi?n 0. Los resultados no demuestran asignaci?n/revocaci?n por API ni estados durables de documentos existentes.

Scope configurado exclusivamente en el entorno del proceso de prueba: `scrum509-scope-readonly-2026b097-d82b-4f86-abf4-808dc11c2943`. No se edit? appsettings ni se configur? el proceso de Visual Studio. Las filas comparadas de procesamiento conservaron sus valores.

[Resultado y comandos SQL de lectura](resultado.json), [entradas/salidas HTTP](intercambios-http.json), [tablas anteriores](tablas-antes.json), [tablas posteriores](tablas-despues.json) y [ejecutor efectivamente utilizado](runner.cjs).

Comando ejecutado: `node .tmp/run-scrum509-existing-probe.cjs --live --read-only-probe --post-sql-login-probe --scope-readonly`.
