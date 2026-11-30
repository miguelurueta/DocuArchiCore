# Diagramas — GET /api/document-processing/storage/policy

Consultar política base o efectiva y sus revisiones. Lectura sin cambios de configuración ni auditoría. Ausencia de fila permite revisión0. Perfil efectivo inválido produce QUERY_CONFIGURATION_INVALID, no una política habilitada ficticia.

[Documento técnico de integración](../../01-GET-Politica.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-01 y E2E-01. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
