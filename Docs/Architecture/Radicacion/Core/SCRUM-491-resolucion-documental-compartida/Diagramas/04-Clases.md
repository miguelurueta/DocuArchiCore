# Clases

Alcance de SCRUM-491. [Inventario real](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
classDiagram
class code_servicio["ResolucionDocumentoRadicacionService [code]"]
class code_interfazServicio["IResolucionDocumentoRadicacionService [code]"]
class code_repositorio["ResolucionDocumentoRadicacionRepository [code]"]
class code_interfazRepositorio["IResolucionDocumentoRadicacionRepository [code]"]
code_servicio ..|> code_interfazServicio
code_repositorio ..|> code_interfazRepositorio
code_servicio --> code_interfazRepositorio
```
