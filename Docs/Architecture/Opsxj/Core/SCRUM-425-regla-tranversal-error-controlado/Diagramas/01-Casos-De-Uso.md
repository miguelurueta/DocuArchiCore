# Casos de uso
```mermaid
flowchart LR
  Agente --> Norma[Consultar norma única]
  Agente --> Prompt[Redactar alcance e instrucciones]
  Prompt --> Revisor[prompt-review local]
  Revisor --> Hallazgos[Corregir hallazgos]
  Revisor --> Manual[Revisión manual de semántica]
```
