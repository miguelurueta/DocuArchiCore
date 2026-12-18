# 17-Clases-Envelope

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_AgentContextEnvelope["AgentContextEnvelope [code]"]
class code_AgentContextLimits["AgentContextLimits [code]"]
class code_AgentContextSourceRef["AgentContextSourceRef [code]"]
code_AgentContextEnvelope : +ContextRequestId string
code_AgentContextEnvelope : +ContextStatus string
code_AgentContextEnvelope : +Limits AgentContextLimits
code_AgentContextEnvelope : +MissingData List~string~
code_AgentContextEnvelope : +RequestId string
code_AgentContextEnvelope : +SchemaVersion string
code_AgentContextEnvelope : +Sources List~AgentContextSourceRef~
code_AgentContextEnvelope : +Warnings List~string~
code_AgentContextLimits : +Truncated bool
code_AgentContextSourceRef : +Confidence string
code_AgentContextSourceRef : +ContextRequestId string
code_AgentContextSourceRef : +ExtractionRef stringNullable
code_AgentContextSourceRef : +FragmentId stringNullable
code_AgentContextSourceRef : +SourceType string
code_AgentContextSourceRef : +SourceVersion stringNullable
code_AgentContextSourceRef : +StableSourceId string
code_AgentContextSourceRef : +Usage string
```
