# Diagramas — GET /api/document-processing/storage/operations/{operationId}

Proyectar avance actual de operación pública. Es una proyección de lectura: retry usa estado de intención, backfill su estado persistido. Resume privado no es recurso público. Checkpoint opaco es informativo, no entrada de reanudación.

[Documento técnico de integración](../../08-GET-Operacion.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-02 y E2E-08. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
