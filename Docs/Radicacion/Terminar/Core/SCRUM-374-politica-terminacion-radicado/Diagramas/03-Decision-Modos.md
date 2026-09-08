# Decisión de modos

```mermaid
flowchart TD
  A[Estado autorizado y seleccionable] --> B{Configuración coherente}
  B -- no --> E[409 conflicto / 400 no configurada]
  B -- sí --> C{util_tipo_modulo_envio}
  C -- 3 --> D[Cerrar: política declarativa]
  C -- 2 y requiere respuesta --> F[Destino gestionado vía Workflow]
  C -- 2 y otra respuesta --> G[Selección de conector vía Workflow]
  C -- otro --> H[Error cerrado]
  F --> I{Adaptador real disponible}
  G --> I
  I -- no --> J[Error funcional sin comando]
  I -- sí --> K[Preview autorizado]
```
