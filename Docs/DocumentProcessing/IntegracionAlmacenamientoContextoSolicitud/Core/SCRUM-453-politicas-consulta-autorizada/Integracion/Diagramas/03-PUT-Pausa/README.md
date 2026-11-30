# Diagramas — PUT /api/document-processing/storage/pause

Cambiar pausa sin perder modo/perfil/límites. No valida motor/perfil para permitir detener nuevas ejecuciones. Pausa base prevalece. Despausar no inicia backfill ni interrumpe por fuerza un proveedor en curso.

[Documento técnico de integración](../../03-PUT-Pausa.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-01 y E2E-03. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
