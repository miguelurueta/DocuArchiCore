# Casos de uso

```mermaid
flowchart LR
  Usuario[Usuario autenticado] --> UI[Frontend AppTable]
  UI --> GET[GET pendientes compatible]
  UI --> POST[POST pendientes AppTable]
  POST --> Buscar[Buscar radicado/remitente/tramite]
  POST --> Paginar[Paginar server-side]
  POST --> Ordenar[Ordenar por allowlist]
  GET --> Tabla[DynamicUiTableDto]
  POST --> Tabla
  Tabla --> Accion[asignacion-tarea]
  Accion --> Modal[Modal o evento cliente]
```

