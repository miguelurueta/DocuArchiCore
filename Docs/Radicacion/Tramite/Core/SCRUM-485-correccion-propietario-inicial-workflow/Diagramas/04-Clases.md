# 04-Clases — SCRUM-485

Convención: símbolos del código [code], actores externos [external], estados/casos funcionales [concept]. Alcance: preparación inicial del servicio; frontera HTTP y otras dependencias se documentan como contexto, sin inventar participantes de código.

```mermaid
classDiagram
  class code_servicio["RegistrarRadicacionEntranteService [code]"]
  class code_grupo["GruposWorkflowR [code]"]
  class code_errores["PropietarioInicialRadicacionErrors [code]"]
  class code_contratoServicio["IRegistrarRadicacionEntranteService [code]"]
  class code_contratoGrupo["IGruposWorkflowR [code]"]
  code_servicio ..|> code_contratoServicio
  code_grupo ..|> code_contratoGrupo
```

La dependencia del servicio de IGruposWorkflowR y del repositorio canónico de identidad se declara en su constructor y se inventaría con tipos y nulabilidad. La factory se invoca estáticamente, no se añade como servicio DI.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, `MiApp.Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs`, `MiApp.Services/Service/Radicacion/Tramite/Errors/PropietarioInicialRadicacionErrors.cs`. Las firmas/propietarios y relaciones se contrastan con diagram-contract.json y 04-Funciones.md.
