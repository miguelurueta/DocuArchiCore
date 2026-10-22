# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario con JWT] --> Consultar[Consultar detalle por ID]
  Consultar --> Autenticar[Middleware JWT existente]
  Consultar --> Leer[Leer datos persistidos completos]
  Leer --> Informar[Mostrar resultado o error funcional con referencia]
```

La consulta no produce transición de estado de negocio ni modifica versión/auditoría/XML. Firmas y responsabilidades: [Funciones](../04-Funciones.md). Las clases privadas son internas a Repository; no hay referencia Repository → Services. Los casos de uso existentes permanecen iguales.
