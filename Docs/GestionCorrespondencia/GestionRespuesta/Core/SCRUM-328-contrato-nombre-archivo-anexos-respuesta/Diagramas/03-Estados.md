# Diagrama de estados

```mermaid
stateDiagram-v2
    [*] --> Validando
    Validando --> ErrorValidacion: id invalido o claim invalido
    Validando --> Consultando: parametros validos
    Consultando --> Empty: sin filas
    Consultando --> Success: filas encontradas
    Consultando --> ErrorTecnico: excepcion
    Empty --> [*]
    Success --> [*]
    ErrorValidacion --> [*]
    ErrorTecnico --> [*]
```

## Estados de contrato

- `success`: `data[]` contiene items y cada item tiene `NombreArchivo`.
- `empty`: `data=[]`.
- `invalid`: error funcional de entrada.
- `error`: falla tecnica controlada.

