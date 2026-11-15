# SCRUM-492 — Clases

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Diagrama del código local, sin declarar aceptación completa.

```mermaid
classDiagram
class code_seleccion["SeleccionConsultaPreviaService [code]"]
class code_iSeleccion["ISeleccionConsultaPreviaService [code]"]
class code_catalogo["CatalogoSeleccionConsultaPreviaRepository [code]"]
class code_iCatalogo["ICatalogoSeleccionConsultaPreviaRepository [code]"]
code_seleccion ..|> code_iSeleccion
code_catalogo ..|> code_iCatalogo
code_seleccion --> code_iCatalogo
```
