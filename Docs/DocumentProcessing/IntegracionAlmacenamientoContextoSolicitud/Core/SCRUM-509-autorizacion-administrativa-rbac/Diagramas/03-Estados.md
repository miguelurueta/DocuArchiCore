# Estados de autorizacion y continuidad durable

```mermaid
stateDiagram-v2
  state "Autenticacion por comprobar [concept]" as concept_SinJwt
  state "Capacidad por comprobar [concept]" as concept_SinCapacidad
  state "Capacidad acreditada [concept]" as concept_Acreditado
  state "Rechazo compatible [concept]" as concept_Rechazo
  state "Operacion durable existente [concept]" as concept_Durable
  state "ACL y version vigente [concept]" as concept_Lectura
  [*] --> concept_SinJwt
  concept_SinJwt --> concept_Rechazo: 401
  concept_SinJwt --> concept_SinCapacidad: JWT valido
  concept_SinCapacidad --> concept_Rechazo: 403 administrativo
  concept_SinCapacidad --> concept_Acreditado: claim exacto
  concept_Acreditado --> concept_Durable: retry / backfill / resume
  concept_SinCapacidad --> concept_Lectura: ruta documental con ACL
```

Son estados conceptuales de admision, no tablas ni estados nuevos del motor. El worker conserva actor/scope persistidos y no exige sesion HTTP.

Las flechas expresan decisiones sobre la sesion recibida; no modifican sus claims. Politica y pausa guardan su configuracion/auditoria y no crean una operacion 202 por esta flecha. La maquina durable de procesamiento permanece en SCRUM-453.
