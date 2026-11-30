# Diagramas — PUT /api/document-processing/storage/policy

Guardar política con CAS y auditoría atómica. Guardar política conserva la pausa anterior. La revisión se comprueba antes de validar y otra vez en SaveAsync. Conflicto no genera una auditoría ganadora. El modo base nunca inherit.

[Documento técnico de integración](../../02-PUT-Politica.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-01 y E2E-02. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
