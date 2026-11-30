# Diagramas — POST /api/document-processing/storage/backfills

Registrar backfill durable del gabinete. Comando y backfill comparten sesión/commit. El checkpoint pertenece al backfill previo. HTTP no recorre documentos ni crea jobs; gates/política pueden conservar paused.

[Documento técnico de integración](../../07-POST-Backfill.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-02 y E2E-07. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
