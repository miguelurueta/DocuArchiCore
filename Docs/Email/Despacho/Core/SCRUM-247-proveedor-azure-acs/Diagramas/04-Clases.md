# Clases

```mermaid
classDiagram
class code_provider["AzureCommunicationServicesEmailProvider [code]"]
class code_mapper["AzureCommunicationEmailMapper [code]"]
class code_mapper_interface["IAzureCommunicationEmailMapper [code]"]
class code_health["AzureCommunicationHealthCheck [code]"]
code_mapper ..|> code_mapper_interface
code_provider --> code_mapper_interface
```

Trazabilidad: nodos y firmas en `../diagram-contract.json`; rutas en el inventario.
