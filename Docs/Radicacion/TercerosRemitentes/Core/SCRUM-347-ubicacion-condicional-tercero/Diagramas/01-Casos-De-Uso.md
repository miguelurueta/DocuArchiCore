# Casos de Uso

```mermaid
flowchart TD
    A[Usuario abre formulario tercero] --> B{Habilita_Ubicacion}
    B -->|0/null| C[Formulario sin ubicacion]
    B -->|1| D[Backend retorna metadata ubicacion]
    D --> E[Frontend renderiza selects]
    E --> F[Usuario selecciona pais]
    F --> G[Consulta departamentos]
    G --> H[Usuario selecciona departamento]
    H --> I[Consulta municipios]
```
