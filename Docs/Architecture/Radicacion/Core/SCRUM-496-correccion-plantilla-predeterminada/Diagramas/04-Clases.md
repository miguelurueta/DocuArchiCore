# Clases SCRUM-496

Relaciones contrastadas con interfaces y parámetros de constructor reales. El enum expresa la dirección interna.

```mermaid
classDiagram
  class code_0["PlantillaRadicacionDefaultService [code]"]
  class code_1["IPlantillaRadicacionDefaultService [code]"]
  class code_2["SystemPlantillaRadicadoR [code]"]
  class code_3["ISystemPlantillaRadicadoR [code]"]
  class code_4["RegistrarRadicacionEntranteService [code]"]
  class code_5["IRegistrarRadicacionEntranteService [code]"]
  class code_6["RegistrarRadicacionEntranteRepository [code]"]
  class code_7["IRegistrarRadicacionEntranteRepository [code]"]
  class code_8["DireccionPlantillaRadicacion [code]"]
  code_0 ..|> code_1
  code_0 --> code_3
  code_2 ..|> code_3
  code_4 --> code_3
  code_4 --> code_4
  code_4 ..|> code_5
  code_4 --> code_7
```
