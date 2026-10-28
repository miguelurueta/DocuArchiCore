# Pruebas y evidencia

[Resultado runtime](Evidencias/runtime-validation.json): 28 focales y 248 de regresi?n, 0 fallos y 0 omitidas. Los TRX sanitizados conservan resultados individuales y tiempos; excluyen salida capturada del runtime. Comandos realmente ejecutados constan en el JSON.

| ?rea | Casos y evidencia |
|---|---|
| SQL | 23 comprobaciones en MySQL 5.1.37 aislado: tablas ra_, unicidad/FK, replay y compatibilidad sin rutinas. Evidencias/sql-validation.json. |
| Concurrencia | Conexiones independientes disputan due?o/cupo; lease expirado impide renovaci?n/publicaci?n/release y admite sucesor. |
| Atomicidad | Fallos de inserci?n del padre revierten hijo/reserva OCR y Office; replay mantiene la misma pareja. Proyecci?n concurrente conserva un artefacto por referencia. |
| Pol?tica/reintentos | Pausa/reactivaci?n sin backfill; motor inactivo conserva hijo; reloj DB para pr?xima fecha; polling y shutdown no consumen fallos consecutivos. |
| Backfill | Admisiones y checkpoint comparten commit; fallo y due?o vencido no avanzan; naming FXL real y omisi?n de extracci?n vigente. |
| Fuentes | Copia compartida de archivo numerado, hash original, cach? corrupta, conjunto cambiado y formato no soportado. |
| Proveedores reales | PDF escaneado y textual con OCRmyPDF/Tesseract/Ghostscript instalados; DOCX numerado con extractor OpenXML existente. Artefactos/chunks en DB real, referencias estables, resultado agregado, p?rdida de artefacto y versi?n sustituida. |
| HTTP Production | Causa conocida/desconocida, QueryResult fallido sin excepci?n, primaria/secundaria, status/c?digos/mensajes previos, logs correlacionados y sin secretos/rutas. Sanitizaci?n antes de truncar. |
| Regresi?n | StorageProcessing, DocumentProcessing, OCR, Office y DI: 248 casos. Incluye consumidores s?ncronos anteriores. |

Reproducci?n: definir SCRUM450_TEST_ADMIN_CONNECTION para MySQL local y ejecutar tests/DocumentProcessing/Invoke-Scrum452Tests.ps1; a?adir -Regression para la suite ampliada. Los fixtures rechazan servidores remotos y solo crean/eliminan bases GUID propias. No imprimir la variable. Las pruebas nativas requieren las herramientas descritas por StorageProcessingDispatchNativeFactAttribute y se omiten expl?citamente si faltan; en esta ejecuci?n no hubo omisiones.

Reconstrucci?n inicial del workspace: build/API PASS, cero errores y tres advertencias advisory, documentada en Evidencias/workspace-reconstruct.json. Es baseline; las compilaciones finales de proyectos afectados ocurrieron durante dotnet test. Las advertencias de paquetes y c?digo preexistentes no se modificaron en este SCRUM.

Inventario E2E previo registrado en Evidencias/e2e-inventory-summary.json. Se reutiliza el PDF escaneado de Tools/e2e-agent/fixtures/files y los servicios productivos en una prueba aislada; no se ejecutan los runners hist?ricos contra la base de aplicaci?n.

Build: la reconstrucci?n baseline ejecut? dotnet build de la soluci?n (PASS), seg?n workspace-reconstruct.json. La compilaci?n final de los proyectos afectados se ejecuta dentro de dotnet test; no se atribuye un segundo dotnet build independiente no ejecutado.

## E2E HTTP y hosts reales

Despu?s de la observaci?n del usuario se a?adi? y ejecut? `node Tools/e2e-agent/run-scrum452-live.cjs --live`: **3/3 casos correctos**, 15 respuestas HTTP exitosas. PDF escaneado, PDF textual y DOCX pasan upload/guardado HTTP, procesamiento autom?tico por los hosts y GET del job listo, con MySQL 5.1.37 real. No hay mocks ni llamadas manuales a workers. [Reporte, texto extra?do y JSON](Evidencias/E2E/README.md).

La evidencia anterior de 248 pruebas se clasifica como unitaria/integraci?n y HTTP aislado. No demuestra por s? sola el recorrido API externa + host autom?tico. El nuevo reporte es evidencia adicional separada; no se reescribe el resultado hist?rico. El caso multifichero y los fallos inyectados contin?an cubiertos por la integraci?n, no por estos tres guardados individuales.
