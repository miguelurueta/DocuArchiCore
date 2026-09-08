# SCRUM-303 - Diagrama de casos de uso

```mermaid
flowchart LR
    Usuario[Usuario autenticado]
    UI[Frontend carga documental]
    API[API TipologiasDocumentales]
    TRD[Consultar tipologias TRD]
    Tramite[Consultar tipologias por tramite]
    Produccion[Consultar tipologias de expediente]
    Migracion[Consultar tipologias para migracion]

    Usuario --> UI
    UI --> API
    API --> TRD
    API --> Tramite
    API --> Produccion
    API --> Migracion

    TRD --> Canonico[Retornar Id_Tipo_Doc_Series]
    Tramite --> Canonico
    Produccion --> Canonico
    Migracion --> Canonico
```

## Actores

| Actor | Casos de uso |
|---|---|
| Usuario autenticado | Seleccionar tipologia documental |
| Frontend | Solicitar catalogo por contexto |
| API | Validar claims y contrato |
| Service | Validar contexto y parametros |
| Repository | Obtener tipologias desde base documental |

## Capacidades

- Cargar selector por expediente.
- Cargar selector por tramite.
- Cargar selector por serie.
- Cargar selector por subserie.
- Cargar selector por migracion.
- Responder empty sin error cuando no hay datos.
