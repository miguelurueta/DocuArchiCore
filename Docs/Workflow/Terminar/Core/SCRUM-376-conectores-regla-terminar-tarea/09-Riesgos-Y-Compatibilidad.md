# Riesgos y compatibilidad

- Las tablas heredadas no contienen grupo explícito; el grupo efectivo debe resolverse desde
  el contexto de tarea antes de exponer un endpoint.
- `DapperCrudEngine` no acepta `CancellationToken`; el repositorio verifica cancelación antes
  y después de cada lectura hasta que el motor soporte propagación nativa.
- No existe aún endpoint de preview en este corte; no se crea un controller alterno.
- La terminación, cambios de estado, scripts legacy, eventos y notificaciones permanecen fuera
  de SCRUM-376.
