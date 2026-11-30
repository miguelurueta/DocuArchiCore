# Diagramas — POST /api/document-processing/storage/operations/{operationId}/resume

Reanudar sin cambiar identidad ni checkpoint. Replay conserva identidad original. Resume nuevo acredita revisión/lease/estado; retry además versión física. Se registra comando privado junto a transición; puede seguir paused por gates/política.

[Documento técnico de integración](../../09-POST-Reanudar-Operacion.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-02 y E2E-09. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
