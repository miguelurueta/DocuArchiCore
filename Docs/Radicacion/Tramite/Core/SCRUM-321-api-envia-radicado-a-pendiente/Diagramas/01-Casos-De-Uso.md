```mermaid
flowchart LR
  Usuario[Usuario autenticado] --> UI[Frontend Radicacion]
  UI --> API[Enviar radicado a pendiente]
  API --> Validar[Validar claims y pertenencia]
  API --> Transicion[Actualizar estado 0 a 1]
  API --> Error[Errores funcionales controlados]
```
