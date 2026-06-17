# Diagramas Integracion Almacenamiento

Estos diagramas explican como el provider `RADICACION` se integra al flujo de almacenamiento existente.

No describen la logica interna del provider. Para eso ver `../Provider-RADICACION/`.

| Diagrama | Proposito |
|---|---|
| `01-Flujo-Frontend-Almacenamiento.md` | Flujo desde frontend, upload temporal, request final y persistencia. |
| `02-UseCase-Resolution-Orquestador.md` | Punto exacto donde `AlmacenarDocumentoUseCase` ejecuta `CabinetIndexResolutionPoint`. |
| `03-Rastros-BD.md` | Tablas afectadas por los E2E CORRESPO, ESAL y radicado-only. |
