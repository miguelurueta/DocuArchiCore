# Estados persistidos y decisiones de settlement

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
flowchart TD
    concept_EN_COLA["EN_COLA - valor persistido [concept]"]
    concept_PUBLICANDO["PUBLICANDO - valor persistido [concept]"]
    concept_PUBLICADO["PUBLICADO - valor persistido [concept]"]
    concept_ENVIANDO["ENVIANDO - valor persistido [concept]"]
    concept_REINTENTO["REINTENTO - valor persistido [concept]"]
    concept_ENVIADO["ENVIADO - valor persistido [concept]"]
    concept_FALLIDO["FALLIDO - valor persistido [concept]"]
    concept_ENVIO_INCIERTO["ENVIO_INCIERTO - valor persistido [concept]"]
    concept_Ack["Complete ACK - settlement [concept]"]
    concept_Abandon["Abandon - settlement [concept]"]
    concept_Dlq["DeadLetter - settlement [concept]"]
    concept_Revision["Conciliacion externa sin endpoint de reenvio [concept]"]
    concept_EN_COLA -->|publicacion inicial y update condicional| concept_PUBLICADO
    concept_EN_COLA -->|vence y gana reserva| concept_PUBLICANDO
    concept_REINTENTO -->|vence y gana reserva| concept_PUBLICANDO
    concept_PUBLICANDO -->|vence y nueva reserva| concept_PUBLICANDO
    concept_PUBLICANDO -->|publica y persiste| concept_PUBLICADO
    concept_PUBLICANDO -->|excepcion al publicar| concept_REINTENTO
    concept_EN_COLA -->|consumidor gana reserva| concept_ENVIANDO
    concept_PUBLICADO -->|consumidor gana reserva| concept_ENVIANDO
    concept_PUBLICANDO -->|consumidor gana reserva| concept_ENVIANDO
    concept_REINTENTO -->|consumidor gana reserva| concept_ENVIANDO
    concept_ENVIANDO -->|proveedor acepta y update confirmado| concept_ENVIADO
    concept_ENVIANDO -->|rechazo no agotado| concept_REINTENTO
    concept_ENVIANDO -->|rechazo agotado y persistido| concept_FALLIDO
    concept_ENVIANDO -->|resultado incierto o reserva vencida| concept_ENVIO_INCIERTO
    concept_ENVIADO -->|incluye reentrega ya enviada| concept_Ack
    concept_FALLIDO -->|estado definitivo o agotamiento persistido| concept_Dlq
    concept_ENVIO_INCIERTO --> concept_Revision
    concept_ENVIO_INCIERTO -->|consumidor reconoce cuarentena| concept_Dlq
    concept_REINTENTO -->|rechazo temporal| concept_Abandon
    concept_ENVIANDO -->|ya en vuelo o persistencia no confirmada| concept_Abandon
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|

Todos los estados se clasifican como conceptos porque son valores VARCHAR, no clases. Su origen es `MiApp.Services/Service/Email/ServicioDespachoCorreo.cs`, `Queue/ProcesadorMensajeCorreo.cs` y `Queue/EmailOutboxRecoveryService.cs`. Las transiciones son condicionales: no implican que toda escritura tenga exito. Fallos de persistencia pueden dejar ENVIANDO; su vencimiento se concilia como ENVIO_INCIERTO. PUBLICADO queda fuera de recuperacion. La respuesta HTTP ENVIANDO no sustituye el estado persistido. No se garantiza exactly-once ni entrega final.
