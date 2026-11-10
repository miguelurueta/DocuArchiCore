# Estados conceptuales y elegibilidad

Estos nodos representan existencia, valores y decisiones. EstadoRespuesta/EstadoAprobacion son int nullable; no se inventan nombres de negocio para valores negativos. StoragePhase es un enum técnico distinto. La formalización no es una transición ni una condición ejecutada por el validador.

```mermaid
flowchart TD
    concept_entrada["Padre recibido [concept]"]
    concept_ausente["Padre inexistente: NOT_FOUND [concept]"]
    concept_restriccion["ID invalido o estados negativos: INACTIVE [concept]"]
    concept_preparacion["Estado 0: preparacion [concept]"]
    concept_compatible["Estado null o positivo: compatibilidad [concept]"]
    concept_elegible["Sin otra restriccion: puede continuar [concept]"]
    concept_formalizacion["Formalizacion no requerida por ValidateParent [concept]"]
    concept_entrada -->|Sin padre| concept_ausente
    concept_entrada -->|Restriccion independiente| concept_restriccion
    concept_entrada -->|ID positivo y estado 0| concept_preparacion
    concept_entrada -->|ID positivo y estado null o positivo| concept_compatible
    concept_preparacion -->|Aprobacion null cero o positiva| concept_elegible
    concept_compatible -->|Aprobacion null cero o positiva| concept_elegible
    concept_preparacion -->|Aprobacion negativa| concept_restriccion
    concept_compatible -->|Aprobacion negativa| concept_restriccion
    concept_elegible -.-> concept_formalizacion
```

La elegibilidad permite continuar con otros controles del almacenamiento; no certifica que el POST final haya confirmado ni que el archivo exista.
