# Resumen

Objetivo: SCRUM-452 implementa el worker y la extracci?n com?n de archivos de un documento almacenado. Models aporta contratos internos; Repository, leases/transacciones/checkpoints; Services, despacho/resultados/backfill; API ampl?a DI, hosts existentes y diagn?stico del GET. Core conserva pruebas, SQL y documentaci?n propia. No cambia DTOs, React ni Solicitud.

El SQL crea tres tablas ra_ compatibles con MySQL 5.1 y sin procedimientos. Pas? 23 comprobaciones aisladas; el usuario confirm? aplicado el SQL a su entorno, sin inspecci?n directa de esa base.

Verificaci?n runtime: 28 pruebas focales y regresi?n de 248 pruebas, todas correctas, ninguna omitida. Incluyen conexiones independientes MySQL 5.1.37, fuentes f?sicas, proveedores reales OCRmyPDF/OpenXML y GET HTTP serializado en Production. [Resultados sanitizados](Evidencias/runtime-validation.json).

El GET /api/document-processing/jobs/{jobId} conserva HTTP/message/Code y a?ade diagn?stico seguro; POST y modo s?ncrono hist?rico se mantienen. La integraci?n usa una entrada interna obligatoriamente as?ncrona. No se crean endpoints administrativos de fase 4.

Commits/hashes y composici?n de PR se registran en architecture-review.json y en OpenSpec. No hay activaci?n productiva ni publicaci?n autom?tica de esta implementaci?n. Las dependencias y evidencias previas de SCRUM-450/451 siguen enlazadas desde README.
