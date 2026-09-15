# Flujo técnico: series de instrumento archivístico

Este documento conserva el contexto funcional proporcionado para el endpoint de consulta de series. Los nombres de clases y métodos se mantienen conceptuales hasta contrastarlos con la implementación del repositorio correspondiente.

```mermaid
flowchart TD
    C[Cliente<br/>GET /api/instrumentos-archivisticos/{instrumentoId}/series<br/>areaId opcional]
    A[API / Controller<br/>Autenticación<br/>instrumentoId > 0<br/>areaId > 0 si se informa]
    S[Servicio de aplicación<br/>Obtiene usuarioId, empresaId y esManager]
    M{¿Es manager?}
    MM[Flujo manager<br/>Resuelve organigrama<br/>areaId valida pertenencia y filtra<br/>sin areaId consulta todas las áreas]
    MR[Flujo restringido<br/>Resuelve empresa, organigrama y área efectiva<br/>areaId del cliente no amplía el alcance]
    AM{¿areaId coincide con área efectiva?}
    VI[Validar instrumento<br/>Existe<br/>Pertenece a empresa<br/>Asociado al organigrama<br/>Determinar TRD o TVD]
    T{Tipo de instrumento}
    TRD[TRD<br/>Restringido: instrumento + área efectiva<br/>Manager con areaId: instrumento + área solicitada<br/>Manager sin areaId: solo instrumento]
    TVD[TVD<br/>Aplicar regla aprobada en SCRUM-396<br/>Legacy: todas las series sin filtro de área]
    R[Repositorio<br/>Consulta parametrizada<br/>instrumentoId + areaId efectivo<br/>o solamente instrumentoId<br/>Sin concatenar SQL]
    OK[200 OK<br/>instrumentoId<br/>areaAplicadaId<br/>alcance<br/>series]
    E400[400 Bad Request]
    E401[401 Unauthorized]
    E403[403 Forbidden]
    E404[404 Not Found]
    E500[500 Internal Server Error]

    C --> A
    A -->|sin autenticación| E401
    A -->|datos inválidos| E400
    A --> S
    S --> M
    M -->|Sí| MM
    M -->|No| MR
    MR --> AM
    AM -->|No| E403
    AM -->|Sí| VI
    MM --> VI
    VI -->|instrumento inexistente| E404
    VI --> T
    T -->|TRD| TRD
    T -->|TVD| TVD
    TRD --> R
    TVD --> R
    R -->|error de infraestructura| E500
    R -->|sin series| OK
    R -->|con coincidencias| OK
```

## Regla de seguridad

`areaId` enviado por el cliente es únicamente una solicitud de filtro. El backend calcula y valida el alcance autorizado. Si el área está autorizada se ejecuta la consulta; si no, se responde `403 Forbidden`.

## Contrato de resultados

| Condición | Resultado |
|---|---|
| Solicitud inválida | `400 Bad Request` |
| Sin autenticación | `401 Unauthorized` |
| Área fuera del alcance | `403 Forbidden` |
| Instrumento inexistente | `404 Not Found` |
| Instrumento sin series | `200 OK` con `series: []` |
| Series encontradas | `200 OK` con datos reales |
| Error de infraestructura | `500 Internal Server Error` |

> Pendiente: asociar este flujo con las clases, interfaces, métodos y rutas reales cuando el ticket de Instrumentos Archivísticos sea implementado.
