# Convención y trazabilidad de diagramas

Los seis archivos enumerados en `diagram-contract.json` son obligatorios.

- `CODE:<Tipo>` identifica una clase, interfaz, DTO o modelo compilado. Debe existir en `codeSymbols` y resolverse por reflexión.
- `EXT:<nombre>` identifica un actor o sistema externo y se excluye de la resolución contra código.
- `CONCEPT:<nombre>` identifica un estado, decisión, tabla o transacción conceptual y se excluye de la resolución contra código.
- `CODE-REF:` declara una firma exacta. Los tipos usan nombres CLR completos; la prueba distingue sobrecargas, nulabilidad, parámetros y retorno.

La prueba admite el subconjunto Mermaid usado aquí (`flowchart`, `sequenceDiagram`, `stateDiagram-v2` y `classDiagram`), verifica cierres de bloques y relaciones básicas, y luego contrasta símbolos contra los ensamblados compilados. Esta verificación prueba existencia y correspondencia estructural; no demuestra por sí sola fidelidad conductual completa ni que todos los casos de uso del producto estén cubiertos.
