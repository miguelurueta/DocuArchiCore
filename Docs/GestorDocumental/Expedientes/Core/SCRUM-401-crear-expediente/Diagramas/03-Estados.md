# Estados

Convención: `[CODE]` acción real; `[EXTERNAL]` dependencia; `[CONCEPT]` estado.

```plantuml
@startuml
[*] --> Recibido
Recibido --> Rechazado400_403 : contrato/permiso inválido
Recibido --> AlcanceValidado : permiso y claims válidos
AlcanceValidado --> Rechazado404_422 : referencia inválida
AlcanceValidado --> TransaccionAbierta : clasificación válida
TransaccionAbierta --> Fallido500 : fallo DB / rollback
TransaccionAbierta --> XmlInicializado : persistencia completa
XmlInicializado --> Fallido500 : fallo commit / compensación
XmlInicializado --> Creado201 : commit
Creado201 --> [*]
@enduml
```

```text
[CONCEPT] Recibido
   | [CODE] validar request/claims/permiso
   +---- error ----------------------------> [CONCEPT] Rechazado 400/403
   v
[CONCEPT] Alcance validado
   | [CODE] resolver instrumento/retención/referencias
   +---- error ----------------------------> [CONCEPT] Rechazado 404/422
   v
[CONCEPT] Transacción abierta
   | [CODE] lock + insert + contador + log
   +---- error --> [CODE] rollback --------> [CONCEPT] Fallido 500
   v
[CONCEPT] XML inicializado
   | [CODE] commit
   +---- error --> rollback + compensation > [CONCEPT] Fallido 500
   v
[CONCEPT] Creado 201
```

## SCRUM-426 — diagnóstico seguro

Representa el procesamiento del error; no agrega estados persistidos del dominio.

```mermaid
stateDiagram-v2
  [*] --> Operacion
  Operacion --> CausaPreservada: fallo
  CausaPreservada --> LimpiezaIntentada: recursos adquiridos
  LimpiezaIntentada --> DiagnosticoSeguro: conservar secundarios
  CausaPreservada --> DiagnosticoSeguro: sin recursos
  DiagnosticoSeguro --> RespuestaYLog: mismo RequestId
  RespuestaYLog --> [*]
  Operacion --> ResultadoPorVerificar: commit incierto
  ResultadoPorVerificar --> CausaPreservada
```
