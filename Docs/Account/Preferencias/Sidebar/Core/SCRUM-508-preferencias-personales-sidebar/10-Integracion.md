# Integración final — SCRUM-508

Los cinco satélites están fusionados en el orden DTOs → Models → Repository → Services → API, con CI aprobado para cada head. El full_reconstruct de esta unidad aprobó en el run 49407526446. Core #813 quedó fusionado después de aprobar los checks del head que registra esa evidencia.

| Repositorio | SHA fijado | Procedencia |
|---|---|---|
| DocuArchiCore | f89ca0fa9aedc98b9659332465a93bb5d4426a69 | snapshot funcional; PR #813 fusionado |
| DocuArchi.Api | 20bc26338af01d62f86a56b35430f0f7b23abf2e | [276](https://github.com/miguelurueta/DocuArchi.Api/pull/276) |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | main sin cambios |
| MiApp.DTOs | 458ab02046eaf03faeda10389dcf634045275950 | [214](https://github.com/miguelurueta/MiApp.DTOs/pull/214) |
| MiApp.Models | e67109e42d421554c197775cc8c4fa557b548064 | [155](https://github.com/miguelurueta/MiApp.Models/pull/155) |
| MiApp.Repository | 6c2a018bc057efcb6397faa5e412d5367785ff40 | [239](https://github.com/miguelurueta/MiApp.Repository/pull/239) |
| MiApp.Services | 45a32a4111aaad6cb56e200549100e3d12186a4b | [349](https://github.com/miguelurueta/MiApp.Services/pull/349) |

El SHA funcional de Core incluye las dos exclusiones Compile Remove de los helpers E2E. Los commits posteriores solo cambian Docs/openspec; el SHA de fusión Core se registra por separado para evitar una autorreferencia del manifiesto.

Las cinco comparaciones head revisado → merge no tienen archivos diferentes y conservan el head revisado como merge-base. DTOs conserva adicionalmente la comparación de fuentes/pruebas de su candidata 016f8a6 a d9c06b2; los commits intermedios retiraron cachés .tmp del control de versiones.

Los hashes de 26 artefactos revisados coinciden con sus blobs Git. Se fijan finales de línea LF para esos textos; cuatro archivos que estaban en CRLF conservan además sus bytes originales en `.bin`, con [trazabilidad de la conversión](Evidencias/Integracion-Final/EOL/normalizacion.json). Cambia únicamente el formato de línea, sin alterar datos ni ejecutar otro E2E.

[Manifiesto inmutable](Evidencias/Integracion-Final/build-manifest.json) · [Fusiones, CI y comparaciones](Evidencias/Integracion-Final/fusiones-satelites.json). Las baselines del plan en Dependency Resolution permanecen como historia y no sustituyen estos SHA finales.

Las 153 pruebas focales y el E2E real histórico (9/9 pasos, 21 intercambios HTTP, filas antes/después) conservan su fecha, comandos y fuentes originales en [07-Pruebas.md](07-Pruebas.md). No se declara una nueva ejecución E2E sobre los binarios de fusión. La reconstrucción final acredita compilación/composición de los SHA integrados; no sustituye las pruebas funcionales.

La primera publicación general se retomó con el conector GitHub: el publicador heredado solo busca PR abiertos y no reconoce el DTO ya fusionado. Se verificaron explícitamente heads, bases, CI y árboles antes y después de cada merge; no se alteró el grafo congelado ni se omitieron revisiones.

Full_reconstruct final aprobado: [atestación remota](Evidencias/Integracion-Final/validation-attestation.json) y [contraste exacto de los siete SHA](Evidencias/Integracion-Final/verificacion-atestacion.json). Los perfiles backend, docs, e2e-node y opsxj aprobaron. E2E de Node es el perfil de pruebas del tooling; no representa una nueva ejecución contra las cuentas y tablas reales. Core #813 y la entrega local final están verificados: [merge](Evidencias/Integracion-Final/core-fusionado.json) y [siete destinos locales con build aprobado](Evidencias/Integracion-Final/entrega-local-final.json). El estado posterior de CI/merge del archivo y Jira se observa mediante el flujo canónico y opsxj:orchestrate:status; este registro conserva las comprobaciones previas al cierre remoto.

Los cuatro TRX de ERR conservan además sus bytes originales en [ERR-Original](Evidencias/Integracion-Final/ERR-Original/recuperacion.json): XML en CRLF, texto capturado en LF y BOM UTF-8. La recuperación coincide con los SHA256 de la revisión previa y mantiene contenido, contadores y resultados. Sus copias binarias impiden conversiones de Git; no representa otra ejecución de pruebas.
