# Convención de diagramas

- `CODE:` identifica una clase, interfaz o DTO que debe resolverse contra metadatos compilados y declararse en `diagram-contract.json`.
- `EXT:` identifica un actor o sistema externo y se excluye de resolución contra código.
- `CONCEPT:` identifica base, transacción, broker, outbox o estado conceptual y se excluye de resolución contra código.
- Cada llamada de secuencia a código muestra nombre exacto, tipos de parámetros y retorno. El comentario `CODE-REF` es la referencia estructural autoritativa usada por la prueba.

La prueba valida inventario requerido, cierre y gramática soportada de Mermaid, existencia de archivos fuente, tipos, propiedades, pertenencia de métodos, parámetros, retornos y sobrecargas. No prueba por sí sola que el dibujo cubra toda la conducta del sistema.
