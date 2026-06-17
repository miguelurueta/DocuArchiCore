# Prompts RADICACION

Esta carpeta agrupa los prompts de referencia que guiaron la implementacion y refinamiento del provider `RADICACION`.

No son prompts para ejecutar automaticamente. Son memoria tecnica del alcance, decisiones y criterios de aceptacion que deben conservarse para soporte y evoluciones futuras.

| Archivo | Contenido |
|---|---|
| `PROMPT-01-alcance-y-boundaries.md` | Alcance, restricciones y frontera con almacenamiento base. |
| `PROMPT-02-legacy-y-estrategias.md` | Lectura del legado y estrategias de ubicacion de expediente. |
| `PROMPT-03-e2e-y-rastro-bd.md` | Criterios E2E, semillas y evidencia esperada en tablas. |

Regla de uso: si una nueva integracion cambia la manera de resolver expediente, se debe actualizar primero el prompt correspondiente y despues los contratos/diagramas.
