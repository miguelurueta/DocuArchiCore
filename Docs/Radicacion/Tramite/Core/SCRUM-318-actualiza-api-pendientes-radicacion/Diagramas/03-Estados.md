# Estados

```mermaid
stateDiagram-v2
  [*] --> Pendiente: estado = 1
  Pendiente --> Listado: consulta GET/POST
  Listado --> TablaConFilas: filas > 0
  Listado --> TablaVacia: POST total = 0
  TablaConFilas --> AccionDisponible: asignacion-tarea
  TablaVacia --> SinAccionDeFila: no hay rows
  Pendiente --> [*]

  state "Fuera de alcance SCRUM-318" as F {
    Activo: estado = 0
    CambioEstado: tomar/asignar
  }
```

