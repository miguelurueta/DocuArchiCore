# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario Radicacion] --> API[Eliminar tercero]
    API --> Permiso[Validar permiso eliminar]
    API --> Registro[Resolver y validar registro]
    API --> Guias[Verificar guias de envio]
    API --> Plantillas[Verificar referencias en plantillas de radicacion]
    API --> Relacion[Verificar relacion validacion-radicacion]
    Guias --> Bloqueo[Retornar error funcional sin eliminar]
    Plantillas --> Bloqueo
    Relacion --> Bloqueo
    API --> Delete[Eliminar por primary key]
    API --> Selector[Retornar rowTom para limpiar selector]
```
