# Diagramas — POST /api/document-processing/storage/intents/{intentId}/retry

Aceptar retry vigente sin ejecutar OCR en HTTP. Replay equivalente precede nueva comprobación física. Para comando nuevo se exige última intención fallida recuperable, versión actual y lease/revisión compatibles. Conserva jobIDs/snapshots; el worker consume retry_requested.

[Documento técnico de integración](../../06-POST-Reintento.md) · [Todos los endpoints](../README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](03-Estados.md) |
| Clases y contratos | [Clases y contratos](04-Clases.md) |

Alcance: esta ruta, UC-02 y E2E-06. Cada fichero tiene un Mermaid verificable. code referencia tipo real del inventario, external explica contexto fuera de alcance y concept representa capacidad/estado funcional. La correspondencia estructural no vuelve a ejecutar las pruebas históricas ni certifica comportamiento de todas las ramas.
