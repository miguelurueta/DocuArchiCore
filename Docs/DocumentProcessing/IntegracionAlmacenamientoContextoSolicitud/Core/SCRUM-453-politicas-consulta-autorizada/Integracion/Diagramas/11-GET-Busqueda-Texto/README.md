# Diagramas — GET /api/document-processing/storage/search

Buscar literal antes de total y paginación. Autorizar y comprobar versión antes de total/página. %, _ y ! se escapan literalmente. Rechazar presupuesto completo sin total parcial. total cuenta fragmentos, no documentos; diagnostics puede coexistir con total0.

[Documento técnico de integración](../../11-GET-Busqueda-Texto.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-04 y E2E-11. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
