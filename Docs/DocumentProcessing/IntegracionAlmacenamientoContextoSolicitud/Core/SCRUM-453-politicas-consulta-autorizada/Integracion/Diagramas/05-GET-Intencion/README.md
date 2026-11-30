# Diagramas — GET /api/document-processing/storage/intents/{intentId}

Consultar intención administrativa sin snapshot privado. La lectura no cambia el estado durable y no concede acceso al texto. Ausencia o scope ajeno produce404. Un failed no garantiza recuperabilidad.

[Documento técnico de integración](../../05-GET-Intencion.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-02 y E2E-05. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
