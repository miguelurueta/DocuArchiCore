# Casos de uso

Convención: `[CODE]` símbolo compilado; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` decisión o transacción.

```text
[EXTERNAL] Usuario autenticado
        |
        v
[CODE] POST /api/gestion-expedientes
        |
        +--> [CONCEPT] CU-01 validar permiso y claims
        +--> [CONCEPT] CU-02 validar alcance y clasificación
        +--> [CONCEPT] CU-03 calcular retención TRD/TVD
        +--> [CONCEPT] CU-04 reservar consecutivo y persistir
        +--> [CONCEPT] CU-05 inicializar XML y compensar fallo
        +--> [CONCEPT] CU-06 devolver contrato normalizado
```

Precondiciones: JWT válido, permiso de registro, alias/empresa/usuario resolubles y catálogos existentes. Resultado exitoso: expediente, contador, log y XML coordinados. Alternativas: 400 contrato; 403 permiso/scope; 404 instrumento; 422 referencias/retención; 500 infraestructura.

```plantuml
@startuml
actor "[EXTERNAL] Usuario autenticado" as User
usecase "[CODE] Controller.Create" as Create
usecase "[CODE] UseCase.ExecuteAsync" as Execute
usecase "[CONCEPT] Validar permiso/scope/referencias" as Validate
usecase "[CODE] Repository.CreateAsync" as Persist
User --> Create
Create --> Execute
Execute --> Validate
Execute --> Persist
@enduml
```

## SCRUM-426 — diagnóstico seguro

```mermaid
flowchart LR
  Cliente --> POST[Crear expediente]
  POST --> Contexto[Capturar operación y preservar causa]
  Contexto --> Seguro[Proyectar diagnóstico seguro]
  Seguro --> HTTP[AppResponses con UserMessage y Metadata]
  Seguro --> Log[Evento correlacionado por RequestId]
```
