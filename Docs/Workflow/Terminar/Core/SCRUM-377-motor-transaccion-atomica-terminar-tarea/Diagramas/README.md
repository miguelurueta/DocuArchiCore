# Diagramas de terminación atómica

| Archivo | Describe |
|---|---|
| `01-Casos-De-Uso.md` | Actor, validaciones y gates previos a la escritura. |
| `02-Secuencia.md` | Cuatro secuencias: límite HTTP, preparación/gates, commit atómico y rollback/replay. |
| `03-Estados.md` | Confirmación, rollback, replay y conflicto de intención. |
| `04-Clases.md` | Cinco vistas: API, preparación/reglas, UoW/topología, repositorios y stores/tablas compartiendo scope. |

Todos usan Mermaid y se renderizan desde Markdown. Ninguno representa un fallback de
consistencia eventual ni una segunda conexión para DA.
