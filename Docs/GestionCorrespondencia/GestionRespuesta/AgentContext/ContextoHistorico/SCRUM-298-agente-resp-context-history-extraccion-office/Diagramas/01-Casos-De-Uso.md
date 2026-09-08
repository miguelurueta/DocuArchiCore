# Casos De Uso

```mermaid
flowchart LR
  Operador[Operador indexacion] --> API[extraer-documentos]
  API --> Extractor[Extractor documental historico]
  Extractor --> Docx[DOCX readable]
  Extractor --> Xlsx[XLSX readable]
  Extractor --> Doc[DOC legacy]
  Doc --> LibreOffice[LibreOffice opcional]
  Extractor --> Fragmentos[Fragmentos para agente]
  Fragmentos --> Agente[Agente contexto historico]
```
