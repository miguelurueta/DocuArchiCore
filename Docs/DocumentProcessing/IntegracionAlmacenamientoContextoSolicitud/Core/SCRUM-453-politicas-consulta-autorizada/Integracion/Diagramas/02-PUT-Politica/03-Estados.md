# Estados y decisiones — PUT /api/document-processing/storage/policy

Guardar política conserva la pausa anterior. La revisión se comprueba antes de validar y otra vez en SaveAsync. Conflicto no genera una auditoría ganadora. El modo base nunca inherit.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../02-PUT-Politica.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Politica solicitada [concept]"]
  concept_Validada["Actor y contrato validos [concept]"]
  concept_Comparada["Revision coincide con lectura actual [concept]"]
  concept_Perfil["Perfil motor y limites validos [concept]"]
  concept_Guardando["CAS y auditoria en transaccion [concept]"]
  concept_Confirmada["HTTP200 con nueva revision [concept]"]
  concept_Conflicto["HTTP409 sin auditoria de exito [concept]"]
  concept_Rechazada["HTTP400 o403 o404 o500 [concept]"]
  concept_Recibida -->|Permiso y binding| concept_Validada
  concept_Validada -->|Consultar politica actual| concept_Comparada
  concept_Comparada -->|ExpectedRevision coincide| concept_Perfil
  concept_Comparada -->|Revision vencida| concept_Conflicto
  concept_Perfil -->|Politica efectiva valida| concept_Guardando
  concept_Guardando -->|Commit conjunto| concept_Confirmada
  concept_Guardando -->|Otro escritor gana CAS| concept_Conflicto
  concept_Perfil -->|Perfil o limites invalidos| concept_Rechazada
  concept_Guardando -->|Fallo DB con rollback| concept_Rechazada
```

## Interpretación y límites

Las revisiones, leases y condiciones del recurso se acreditan en el caso de uso/persistencia. Flechas no autorizan saltos de estado ni reinicio de contadores.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-02 conservan alternativas/pruebas completas.
