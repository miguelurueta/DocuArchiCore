# Diagramas — GET /api/document-processing/storage/documents/{documentId}/text

Leer texto vigente con permiso actual. GET no crea jobs/copias/enlaces ni marca obsolete. Revalida permiso y versión antes de entrega. availability describe extracción, no éxito del almacenamiento; failed puede ser respuesta200.

[Documento técnico de integración](../../10-GET-Texto-Documento.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-03 y E2E-10. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
