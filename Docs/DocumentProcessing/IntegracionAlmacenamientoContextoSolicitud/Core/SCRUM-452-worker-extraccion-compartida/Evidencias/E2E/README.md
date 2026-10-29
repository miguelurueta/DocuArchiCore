# SCRUM-452 ? E2E HTTP real

**Resultado: 3/3 escenarios correctos; 15 peticiones HTTP exitosas.** API externa en Production, MySQL 5.1.37 y hosts OCR/Office autom?ticos. Sin mocks ni invocaci?n manual del dispatcher/worker.

Ejecuci?n: `2026-10-28T21:12:48.981Z` a `2026-10-28T21:13:22.351Z`. Base temporal propia eliminada al terminar; base de aplicaci?n sin modificaciones.

| Escenario | Documento / job | Guardado HTTP | GET job | Estado final | Chunks | Texto real |
|---|---|---|---|---|---|---|
| scanned-pdf | 700002 / 1 | 200 | 200 | completed / ready | 1 | [58 bytes](scanned-pdf.txt) |
| textual-pdf | 700003 / 2 | 200 | 200 | completed / ready | 1 | [83 bytes](textual-pdf.txt) |
| office-docx | 700004 / 3 | 200 | 200 | completed / ready | 1 | [74 bytes](office-docx.txt) |

Cada escenario realiza upload init, PUT de bytes, complete, POST de almacenamiento y GET del job. El runner espera mediante consultas de solo lectura que el host complete la intenci?n. No usa POST /document-processing/jobs ni llama servicios de procesamiento directamente.

Se verifican artefacto f?sico, SHA256 contra DB, chunks, hashes originales y un ?nico despacho despu?s de varios ticks adicionales del host. Los IDs corresponden a la base aislada, eliminada despu?s de capturar la evidencia.

Evidencia: [JSON completo](live-e2e.json), [iteraciones reales de los hosts](host-iterations.txt). Las salidas de texto enlazadas arriba son los artefactos producidos por los extractores, con contenido sint?tico.

Reproducci?n desde el coordinador:

```powershell
node Tools/e2e-agent/run-scrum452-live.cjs --live
```

Requiere MySQL local y la API compilada. Lee la conexi?n local DA existente (o SCRUM452_E2E_SOURCE_CONNECTION), sin imprimirla. Crea una base GUID propia y solo copia esquema/metadatos de configuraci?n; no copia documentos, usuarios ni jobs existentes. Las rutas, JWT, pol?ticas, cuotas, formatos permitidos y workers se configuran exclusivamente para ese proceso. Reutiliza mysqlQuery.ps1 y un helper de batch limitado a bases locales scrum452_e2e_. No crea procedimientos ni cambia appsettings.

El DOCX se habilita expresamente en StorageUpload para este fixture. EventLog de Windows se deshabilita en el proceso de prueba porque requiere acceso al registro del sistema; los eventos de hosts se capturan por consola.

Las 248 pruebas previas siguen siendo pruebas unitarias/de integraci?n y contrato HTTP aislado. Los escenarios de este reporte constituyen la evidencia adicional del recorrido HTTP y host autom?tico completo. El escenario multifichero numerado y las ca?das/reintentos se cubren en las pruebas de integraci?n; no se atribuyen a este E2E de un archivo por guardado.
