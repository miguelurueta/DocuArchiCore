# Diagrama casos de uso

```mermaid
flowchart LR
    Usuario[Frontend GestionCorrespondencia] --> Consulta[Consultar anexos de respuesta]
    Consulta --> API[GET solicita-documentos-adjuntos-respuesta-radicado]
    API --> Contrato[Recibir NombreArchivo]
    Contrato --> Render[Mostrar nombre visible]
```

## Casos

- Usuario consulta anexos de una respuesta radicada.
- Backend retorna adjuntos con `NombreArchivo`.
- Frontend muestra el nombre sin consultar rutas fisicas.

